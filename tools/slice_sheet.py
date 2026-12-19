"""Slice a portrait expression sheet into one transparent PNG per pose.

The sheets come from the portrait prompts: poses side by side on a flat light-grey
background with clear gaps. Each pose is written as <tag>.png, and every pose from one
sheet shares the same canvas size and baseline, so swapping poses in a scene doesn't
jump or rescale the character.

    python3 tools/slice_sheet.py Images/Characters/Kasia.png \
        kasia_asks kasia_stern kasia_joke kasia_neutral \
        --out game/Assets/Resources/Poses

Tags are listed left to right as the poses appear on the sheet (not in prompt order).
A sheet with loose dark hair against the grey (Kasia's) leaves a pale haze between the
strands; add --wisp 20 for it. Leave it off for pale grey hair (Dot's), which it thins.
A sheet whose grey is uneven, with narrow gaps between panels (Raffy's), leaves grey
between the legs and a sliver of the next pose; add --tolerance 54 --pad 4 for it.
Grey left in shaded gaps (behind the neck, between the knees: the alt maid of honor's
sheet) is background a little darker than the rest; add --pocket-match 0.75 for it.
Pale specks left between curls of dark hair (hers, and the alt Kasia's) are cleared with
--grey-pockets 400 --pocket-min 10.
A white towel or other pale cloth (Chris's and Sam's bar towels) has shading of the same
grey, which a low --pocket-min or --grey-pockets eats into; add --keep-pale to protect it.
Frame lines drawn round each pose (the alt style's sheets) are found and dropped.
A sheet whose panels sit on a white page, with white gaps between them (the alt Rosa's
table sheet), joins every pose that touches a panel's edge into one; add --white-border
to paint the white page the panels' grey first.
Needs Pillow, NumPy and SciPy.
"""

import argparse
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage


def background_colour(rgb):
    h, w, _ = rgb.shape
    corners = [rgb[4:40, 4:40], rgb[4:40, w - 40:w - 4], rgb[h - 40:h - 4, 4:40], rgb[h - 40:h - 4, w - 40:w - 4]]
    return np.median(np.concatenate([c.reshape(-1, 3) for c in corners]), axis=0)


def frame_lines(ink):
    """Panel frames some sheets draw round each pose: thin lines that box a pose in. Each is
    an ink shape at least half the sheet tall or wide but almost hollow (a figure fills a
    good part of its own box; a rectangle of lines fills almost none of it)."""
    h, w = ink.shape
    labels, count = ndimage.label(ink)
    lines = np.zeros_like(ink)
    for i, box in enumerate(ndimage.find_objects(labels), start=1):
        rows, cols = box
        bh, bw = rows.stop - rows.start, cols.stop - cols.start
        if bh < h / 2 and bw < w / 2:
            continue
        shape = labels[box] == i
        if shape.sum() / (bh * bw) < 0.08:
            lines[box] |= shape
    # The pixels either side of a line are line blended with the background.
    return ndimage.binary_dilation(lines, iterations=2)


def pose_columns(ink, min_width):
    """Runs of columns that hold any ink, widest first trimmed to the poses."""
    used = ink.mean(axis=0) > 0.01
    runs, start = [], None
    for x, on in enumerate(used):
        if on and start is None:
            start = x
        elif not on and start is not None:
            runs.append((start, x))
            start = None
    if start is not None:
        runs.append((start, len(used)))
    return [r for r in runs if r[1] - r[0] >= min_width]


def pale_cloth(rgb, background):
    """Large pale patches a little warmer than the grey background, with their shading and
    stripes: a cream bar towel. It can be no brighter than the background, so warmth tells them
    apart; skin is warmer still. Returns the cloth as an area."""
    lum, warmth = rgb.mean(axis=2), rgb[..., 0] - rgb[..., 2]
    pale = ndimage.binary_opening((lum > 0.85 * background.mean()) & (warmth > 5) & (warmth < 45))
    pale = ndimage.binary_closing(np.pad(pale, 12), iterations=5)[12:-12, 12:-12]  # across its stripes
    labels, count = ndimage.label(pale)
    sizes = ndimage.sum(pale, labels, range(1, count + 1))
    cloth = np.isin(labels, [i for i, size in enumerate(sizes, start=1) if size >= 300])
    return ndimage.binary_closing(np.pad(cloth, 12), iterations=8)[12:-12, 12:-12]


def cut_out(rgb, distance, background, tolerance, pocket_min, pocket_match, grey_pockets, halo, wisp, keep_pale=False):
    """RGBA for one pose: the background reached from the border, plus enclosed pockets
    of background (between an arm and the body) that match it closely, cleared; then the
    light halo the generator leaves outside the ink line; then a soft edge against the ink,
    reaching into loose hair."""
    bg_like = distance < tolerance
    labels, count = ndimage.label(bg_like)
    border = set(np.unique(np.concatenate([labels[0], labels[-1], labels[:, 0], labels[:, -1]])))
    border.discard(0)
    remove = np.isin(labels, list(border))
    cloth = pale_cloth(rgb, background) if keep_pale else np.zeros_like(remove)
    near_cloth = ndimage.binary_dilation(cloth, iterations=4)

    sizes = ndimage.sum(bg_like, labels, range(1, count + 1))
    tight = distance < tolerance / 2
    for i, size in enumerate(sizes, start=1):
        if i in border or size < pocket_min:
            continue
        pocket = labels == i
        if near_cloth[pocket].mean() > 0.5:
            continue
        if tight[pocket].mean() > pocket_match:
            remove |= pocket

    # Gaps between curls of dark hair can be too small and too noisy (a little lighter, a
    # little bluer) to pass for background: colourless patches at the background's brightness,
    # up to `grey_pockets` pixels, lying just inside the outline and ringed by dark hair or
    # ink. Hair, skin and cloth all have colour; a grey eye white or a shadow on a shoe is the
    # same grey but deep inside the figure, and the shading on a white towel is ringed by
    # white, so neither is cleared.
    if grey_pockets:
        lum0 = rgb.mean(axis=2)
        chroma0 = rgb.max(axis=2) - rgb.min(axis=2)
        bg_lum0 = background.mean()
        grey = (chroma0 < 30) & (np.abs(lum0 - bg_lum0) < 40) & ~remove
        inside = ndimage.distance_transform_edt(~remove)
        dark = lum0 < bg_lum0 - 40
        glabels, gcount = ndimage.label(grey)
        for i, box in enumerate(ndimage.find_objects(glabels), start=1):
            rows, cols = box
            near = (slice(max(rows.start - 3, 0), rows.stop + 3), slice(max(cols.start - 3, 0), cols.stop + 3))
            pocket = glabels[near] == i
            size = pocket.sum()
            if near_cloth[near][pocket].mean() > 0.5:
                continue
            if size > grey_pockets or inside[near][pocket].min() > 12:
                continue
            ring = ndimage.binary_dilation(pocket, iterations=2) & ~pocket & ~remove[near]
            if ring.any() and dark[near][ring].mean() >= 0.5:
                remove[near] |= pocket

    # The generator sharpens its ink lines, which leaves a ring a pixel or two wide that is
    # lighter than the background just outside them. It reads as a white border on a dark
    # plate, so eat into anything no darker than the background, up to `halo` pixels in.
    lum = rgb.mean(axis=2)
    bg_lum = background.mean()
    for _ in range(halo):
        ring = ndimage.binary_dilation(remove) & ~remove & ~cloth & (lum > bg_lum - tolerance / 3)
        if not ring.any():
            break
        remove |= ring

    # Loose strands of hair are thin grey lines, ink blended with the background, with
    # background caught between them; kept whole they read as a pale haze on a dark plate.
    # Reach in through faint, colourless pixels like these, up to `wisp` pixels; a solid ink
    # line (or any colour) stops it, so it never gets inside the figure.
    chroma = rgb.max(axis=2) - rgb.min(axis=2)
    faint = (lum > 0.4 * bg_lum) & (chroma < 30)
    reach = remove.copy()
    for _ in range(wisp):
        grown = ndimage.binary_dilation(reach) & faint
        if not (grown & ~reach).any():
            break
        reach |= grown

    # The pixels left along the edge are ink blended with the background: take their alpha
    # from how dark they are, and unmix the background out of their colour.
    alpha = np.where(remove, 0.0, 1.0)
    band = ndimage.binary_dilation(reach) & ~remove
    alpha[band] = np.clip((bg_lum - lum[band]) / (0.5 * bg_lum), 0, 1)
    colour = rgb.copy()
    a = np.maximum(alpha[band], 1e-3)[:, None]
    colour[band] = np.clip((rgb[band] - (1 - a) * background) / a, 0, 255)
    colour[remove] = 0
    return np.dstack([colour, alpha * 255]).astype(np.uint8)


def paint_white_border(rgb):
    """The near-white page reaching the sheet's edge becomes the panels' grey, in place."""
    white = rgb.min(axis=2) >= 240
    labels, _ = ndimage.label(white)
    edge = np.unique(np.concatenate([labels[0], labels[-1], labels[:, 0], labels[:, -1]]))
    page = np.isin(labels, edge[edge > 0])
    # The panels' own grey, from just inside their edges, where the poses rarely reach.
    rim = ndimage.binary_dilation(page, iterations=8) & ~white
    if page.any() and rim.any():
        rgb[page] = np.median(rgb[rim], axis=0)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("sheet", type=Path)
    parser.add_argument("tags", nargs="+", help="pose tags, left to right")
    parser.add_argument("--out", type=Path, required=True)
    parser.add_argument("--tolerance", type=float, default=36, help="colour distance still counted as background")
    parser.add_argument("--pocket-min", type=int, default=400, help="smallest enclosed background pocket to clear, in pixels")
    parser.add_argument("--pocket-match", type=float, default=0.9, help="share of an enclosed pocket that must be close to the background for it to be cleared; lower it for pockets in shadow")
    parser.add_argument("--grey-pockets", type=int, default=0, help="clear colourless background-grey patches up to this many pixels, the gaps between curls of dark hair; 0 leaves them")
    parser.add_argument("--halo", type=int, default=3, help="how far in, in pixels, to clear the light ring outside the ink line")
    parser.add_argument("--wisp", type=int, default=0, help="how far, in pixels, to soften loose dark hair; it also thins pale grey hair, so only for sheets that need it")
    parser.add_argument("--keep-pale", action="store_true", help="never clear pockets in large pale cloth, such as a white towel's shading")
    parser.add_argument("--pad", type=int, default=16)
    parser.add_argument("--white-border", action="store_true", help="paint a white page round the panels (and the gaps between them) the panels' grey first")
    args = parser.parse_args()

    rgb = np.asarray(Image.open(args.sheet).convert("RGB")).astype(np.float32)
    if args.white_border:
        paint_white_border(rgb)
    background = background_colour(rgb)
    distance = np.abs(rgb - background).sum(axis=2)
    ink = distance > args.tolerance

    # Panel frames become background, so they neither count as poses nor stay in the cut-outs.
    frames = frame_lines(ink)
    if frames.any():
        rgb[frames] = background
        distance[frames] = 0
        ink &= ~frames

    columns = pose_columns(ink, min_width=rgb.shape[1] // 40)
    if len(columns) != len(args.tags):
        raise SystemExit(f"Found {len(columns)} poses on the sheet but got {len(args.tags)} tags.")

    rows = np.where(ink[:, columns[0][0]:columns[-1][1]].any(axis=1))[0]
    top, bottom = max(rows[0] - args.pad, 0), min(rows[-1] + args.pad + 1, rgb.shape[0])
    width = max(b - a for a, b in columns) + 2 * args.pad

    args.out.mkdir(parents=True, exist_ok=True)
    for tag, (left, right) in zip(args.tags, columns):
        x0, x1 = max(left - args.pad, 0), min(right + args.pad, rgb.shape[1])
        crop = rgb[top:bottom, x0:x1]
        pose = cut_out(crop, distance[top:bottom, x0:x1], background, args.tolerance, args.pocket_min, args.pocket_match, args.grey_pockets, args.halo, args.wisp, args.keep_pale)

        canvas = np.zeros((bottom - top, width, 4), dtype=np.uint8)
        offset = (width - (x1 - x0)) // 2
        canvas[:, offset:offset + x1 - x0] = pose
        path = args.out / f"{tag}.png"
        Image.fromarray(canvas, "RGBA").save(path)
        print(f"{path}  {width}x{bottom - top}")


if __name__ == "__main__":
    main()
