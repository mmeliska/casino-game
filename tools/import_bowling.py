"""Bring the bowling art into the game: the lane's textures, the deck and the sprite sheet.

Everything is drawn in ChatGPT and saved in Images/Bowling/ (docs: Bowling, "Art"), and
written to game/Assets/Resources/Bowling/:

- The lane textures (lane_boards and so on, TEXTURES), made to tile; see below.
- Each ball's surface (ball_house_surface and so on), unwrapped like a globe, made to wrap
  round and given its finger holes (HOLES), for the rolling ball.
- The deck from above (DECK), copied in as deck_top. Its spots are measured and printed, as
  shares of the picture: those numbers go in DeckView (HeadX, HeadY, InchAcross, InchDown) so
  the pins stand on the painted spots.
- The sprite sheets (SHEETS): the pictures on flat magenta, cut out in reading order with the
  magenta keyed clear (the scratchers' cutter, tools/import_tickets.py), each as its tags.

The lane is built as geometry and drawn with the four textures, which repeat down it. ChatGPT's "seamless" textures rarely meet exactly at their edges, so this blends
each one into itself across the edges it repeats over: it shifts the picture half its width
(or height), and fades from the shifted copy at the edges to the original in the middle, so
the left edge runs on into the right and the top into the bottom. Then it scales it down and
writes game/Assets/Resources/Bowling/<tag>.png, which the game imports as a repeating
texture (ArtImporter).

    python3 tools/import_bowling.py               # Images/Bowling/    -> Resources/Bowling
    python3 tools/import_bowling.py --style alt   # ImagesAlt/Bowling/ -> Resources/Styles/alt/Bowling
    python3 tools/import_bowling.py --dry-run     # say what would be written, and measure the deck

The masking panel is drawn as a band across a black picture; this cuts the band out and
keeps its shape.

Grain blended across itself can show a faint double line in the middle; if one does,
regenerate the picture rather than live with it.

Needs Pillow, NumPy and SciPy (for the deck's spots).
"""

import argparse
from pathlib import Path

import numpy as np
from PIL import Image

from import_tickets import cut_picture, pictures

ROOT = Path(__file__).resolve().parent.parent

# Tag -> (repeats across, repeats down, size written: width, height).
# The gutter only repeats down the lane: across, it runs from the lane's edge to the kickback.
# The masking panel is the mural from the Lanes' plate (skyline, bridge, stars), drawn as a
# band on black: the band is cut out first (BANDS) and written this wide, as tall as its own
# shape makes it (height None). It's a picture, not a pattern, so it isn't blended across:
# blending shifts it half its width into itself and doubles the skyline (Claude, 2026-12-06).
TEXTURES = {
    "lane_boards": (True, True, (512, 512)),
    "lane_approach": (True, True, (512, 512)),
    "lane_gutter": (False, True, (256, 256)),
    "lane_masking": (False, False, (2048, None)),
    # The brick wall above the mural: drawn plain brick edge to edge. Brick doesn't meet itself
    # at the edges and blending would ghost the courses, so it isn't blended; the game repeats
    # it mirrored instead (ArtImporter), which always meets.
    "lane_wall": (False, False, (1024, None)),
    # Each ball's surface, unwrapped like a globe: it wraps round left to right, and the
    # finger holes are stamped on (HOLES) after.
    "ball_house_surface": (True, False, (1024, 512)),
    "ball_urethane_surface": (True, False, (1024, 512)),
    "ball_reactive_surface": (True, False, (1024, 512)),
}

# The finger holes on a ball's surface, as (latitude, longitude) in radians, the thumb below and
# two fingers above, each this many radians across from its centre: the same as BallSpin.HolePlaces
# and BallSpin.HoleRadius in the game. Keep the two in step.
HOLES = [(-0.3, 0.0), (0.15, -0.16), (0.15, 0.16)]
HOLE_RADIUS = 0.11

BANDS = {"lane_masking"}

# A row darker than this on average (0 to 255) is the black round a band.
BLACK = 24

# The deck from straight above, as drawn -> its tag.
DECK = ("lanes_pin_deck.png", "deck_top")

# The sprite sheets, and each one's pictures in reading order (left to right, top row first).
SHEETS = {
    "bowling_sprites.png": ["ball_house", "ball_urethane", "ball_reactive", "pin_up", "pin_down", "pin_top", "shoes"],
    # The room (phase 3 of the look pass): the lamp over each lane, the ball return by yours.
    "bowling_room_sprites.png": ["lamp_pendant", "ball_return"],
    # The ball return redrawn as the lane's camera sees it (phase 7a, Mike, 2026-12-07); cut
    # after the room's sheet, so once it's drawn it replaces the first one.
    "bowling_ball_return.png": ["ball_return"],
}

# Pin spots on a deck: 12 in apart across, rows 10.39 in apart down (PinDeck).
SPOT_INCHES_ACROSS = 12.0


def blend(pixels, axis):
    """Blend a picture into itself shifted by half along an axis, so it repeats along it."""
    n = pixels.shape[axis]
    shifted = np.roll(pixels, n // 2, axis=axis)
    # Weight of the original: 0 at the edges, 1 in the middle.
    weight = np.sin(np.linspace(0, np.pi, n)) ** 2
    shape = [1] * pixels.ndim
    shape[axis] = n
    weight = weight.reshape(shape)
    return pixels * weight + shifted * (1 - weight)


def stamp_holes(image):
    """
    The three finger holes on an unwrapped ball surface: dark, with a darker rim round each; on
    a dark ball (the black urethane) a light worn rim instead, or the holes wouldn't show.
    """
    pixels = np.asarray(image, dtype=np.float64).copy()
    dark_ball = pixels.mean() < 60
    h, w, _ = pixels.shape
    lon = ((np.arange(w) + 0.5) / w - 0.5) * 2 * np.pi
    lat = ((np.arange(h) + 0.5) / h - 0.5) * np.pi
    lon, lat = np.meshgrid(lon, lat)
    # Image rows run top down; latitude runs bottom up, as the game reads the texture.
    lat = lat[::-1]
    at = np.stack([np.cos(lat) * np.cos(lon), np.cos(lat) * np.sin(lon), np.sin(lat)], -1)
    for hole_lat, hole_lon in HOLES:
        hole = np.array([np.cos(hole_lat) * np.cos(hole_lon), np.cos(hole_lat) * np.sin(hole_lon), np.sin(hole_lat)])
        apart = np.arccos(np.clip(at @ hole, -1, 1))
        rim = (apart < HOLE_RADIUS) & (apart >= HOLE_RADIUS * 0.75)
        core = apart < HOLE_RADIUS * 0.75
        if dark_ball:
            pixels[rim] = pixels[rim] * 0.3 + np.array([150, 148, 142]) * 0.7
        else:
            pixels[rim] *= 0.4
        pixels[core] = (8, 5, 5)
    return Image.fromarray(np.clip(pixels, 0, 255).astype(np.uint8))


def cut_band(image):
    """The rows between the black above and below: the band a picture was drawn as."""
    rows = np.asarray(image.convert("L"), dtype=np.float64).mean(axis=1)
    lit = np.nonzero(rows > BLACK)[0]
    if len(lit) == 0:
        raise SystemExit("found no band: the picture is all black")
    return image.crop((0, int(lit[0]), image.width, int(lit[-1]) + 1))


def tile(source, across, down, size, band=False):
    image = Image.open(source).convert("RGB")
    if band:
        image = cut_band(image)
    if size[1] is None:
        size = (size[0], max(1, round(size[0] * image.height / image.width)))
    target_aspect = size[0] / size[1]
    w, h = image.size
    # Crop the middle to the shape it's written at, so nothing's stretched.
    if w / h > target_aspect:
        cw = round(h * target_aspect)
        image = image.crop(((w - cw) // 2, 0, (w - cw) // 2 + cw, h))
    elif w / h < target_aspect:
        ch = round(w / target_aspect)
        image = image.crop((0, (h - ch) // 2, w, (h - ch) // 2 + ch))
    pixels = np.asarray(image, dtype=np.float64)
    if across:
        pixels = blend(pixels, 1)
    if down:
        pixels = blend(pixels, 0)
    out = Image.fromarray(np.clip(pixels, 0, 255).astype(np.uint8))
    return out.resize(size, Image.LANCZOS)


def measure_deck(path):
    """
    The deck picture's head-pin spot, as shares of its width from the left and its height from
    the top, and an inch across and an inch down the lane as shares of its width: the dark
    round spots on the wood, the head pin the nearest, the back row four 12 in apart.

    A spot counts only if the ring just outside it is mostly wood, so dark round things
    beside the deck (the rivets on the redrawn deck's brackets over the pit) aren't taken
    for spots.
    """
    from scipy import ndimage

    rgb = np.asarray(Image.open(path).convert("RGB")).astype(int)
    h, w, _ = rgb.shape
    lum = rgb.mean(2)
    wood = (rgb[..., 0] > 150) & (rgb[..., 0] - rgb[..., 2] > 60)
    labels, _ = ndimage.label((lum < 60) & ndimage.binary_closing(wood, iterations=25))
    spots = []
    for i, box in enumerate(ndimage.find_objects(labels), 1):
        size = (labels[box] == i).sum()
        y0, y1 = box[0].start, box[0].stop
        x0, x1 = box[1].start, box[1].stop
        round_ = 0.6 < (y1 - y0) / max(1, x1 - x0) < 1.6
        if round_ and w * h * 0.0001 < size < w * h * 0.002 and on_wood(labels == i, wood, box, ndimage):
            cy, cx = ndimage.center_of_mass(labels == i)
            spots.append((cx, cy))
    if len(spots) != 10:
        print(f"  {path.name}: found {len(spots)} spots, expected 10; measure it by hand")
        return
    spots.sort(key=lambda p: p[1])
    back, head = spots[:4], spots[-1]
    rows = sorted({round(y) for _, y in spots})
    across = (max(x for x, _ in back) - min(x for x, _ in back)) / (3 * SPOT_INCHES_ACROSS)
    down = (head[1] - np.mean([y for _, y in back])) / (3 * 10.39)
    print(f"  {path.name}: HeadX = {head[0] / w:.4f}f, HeadY = {head[1] / h:.4f}f, "
          f"InchAcross = {across / w:.6f}f, InchDown = {down / w:.6f}f  (DeckView)")


def on_wood(blob, wood, box, ndimage):
    """Whether most of a ring round this blob, a third of its width out, is wood."""
    pad = max(3, (box[1].stop - box[1].start) // 3)
    y0, y1 = max(0, box[0].start - 2 * pad), min(blob.shape[0], box[0].stop + 2 * pad)
    x0, x1 = max(0, box[1].start - 2 * pad), min(blob.shape[1], box[1].stop + 2 * pad)
    piece = blob[y0:y1, x0:x1]
    ring = ndimage.binary_dilation(piece, iterations=pad) & ~piece
    return ring.any() and wood[y0:y1, x0:x1][ring].mean() > 0.6


def folders(style):
    resources = ROOT / "game/Assets/Resources"
    if style == "base":
        return ROOT / "Images/Bowling", resources / "Bowling"
    return ROOT / f"Images{style.capitalize()}/Bowling", resources / f"Styles/{style}/Bowling"


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--style", default="base", help="art style: base (Images/) or e.g. alt (ImagesAlt/)")
    parser.add_argument("--dry-run", action="store_true", help="say what would be written without writing")
    args = parser.parse_args()

    source, target = folders(args.style)
    found = 0
    for tag, (across, down, size) in TEXTURES.items():
        path = source / f"{tag}.png"
        if not path.exists():
            print(f"not drawn yet  {path.relative_to(ROOT)}")
            continue
        found += 1
        dest = target / f"{tag}.png"
        print(f"{'would write' if args.dry_run else 'wrote'}  {path.relative_to(ROOT)}  ->  {dest.relative_to(ROOT)}")
        if not args.dry_run:
            dest.parent.mkdir(parents=True, exist_ok=True)
            out = tile(path, across, down, size, tag in BANDS)
            if tag.endswith("_surface"):
                out = stamp_holes(out)
            out.save(dest)
    print(f"{found} of {len(TEXTURES)} textures {'to write' if args.dry_run else 'written'}.")

    deck_name, deck_tag = DECK
    deck = source / deck_name
    if deck.exists():
        dest = target / f"{deck_tag}.png"
        print(f"{'would copy' if args.dry_run else 'copied'}  {deck.relative_to(ROOT)}  ->  {dest.relative_to(ROOT)}")
        measure_deck(deck)
        if not args.dry_run:
            dest.parent.mkdir(parents=True, exist_ok=True)
            Image.open(deck).convert("RGB").save(dest)
    else:
        print(f"not drawn yet  {deck.relative_to(ROOT)}")

    for name, tags in SHEETS.items():
        cut_sheet(source / name, tags, target, args.dry_run)


def cut_sheet(sheet, tags, target, dry_run):
    """Cuts a sheet's pictures out, in reading order, as these tags."""
    if not sheet.exists():
        print(f"not drawn yet  {sheet.relative_to(ROOT)}")
        return
    rgb = np.asarray(Image.open(sheet).convert("RGB")).astype(int)
    boxes = pictures(rgb)
    if len(boxes) != len(tags):
        raise SystemExit(f"{sheet.name}: found {len(boxes)} pictures, expected {len(tags)}. "
                         "Check every picture stands clear of the others on plain magenta.")
    print(f"{sheet.name}: {', '.join(tags)}")
    if not dry_run:
        target.mkdir(parents=True, exist_ok=True)
        for box, tag in zip(boxes, tags):
            cut_picture(rgb, box).save(target / f"{tag}.png")


if __name__ == "__main__":
    main()
