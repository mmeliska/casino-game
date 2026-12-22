#!/usr/bin/env python3
"""Turns Kasia's painted poses into the skin and the depth of her 3D model (an experiment, Mike, 2026-12-22).

For each pose under Resources/Poses it writes, to Resources/Figures/:
  kasia_<pose>_body.png    the painting without its forearms, and what they covered filled in
  kasia_<pose>_arms.png    the forearms and hands alone
  kasia_<pose>_shape.bytes the meshes: how far each point stands out, and how much it goes with each sleeve

The outlines below are read off the paintings, in their own pixels (413 by 887). A redrawn pose
needs its outlines read again. KasiaSkin.cs reads the files; the format is in make() and write_grid().

    python3 tools/make_kasia_3d.py [--check folder]   (--check also writes pictures to look at)
"""
import struct
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
POSES = ROOT / "game/Assets/Resources/Poses"
OUT = ROOT / "game/Assets/Resources/Figures"
W, H = 413, 887


def pts(text):
    return [tuple(float(v) for v in p.split(",")) for p in text.split()]


# arms: (outline, depth at the elbow, depth at the hand, elbow, wrist, which arm)
# fill: where her body goes on behind an arm, and the pose whose painting shows what's there (None:
# spread from round it). Anywhere else behind an arm is the room.
# follows: the part of a rolled sleeve that goes with the forearm, and which arm.
# sleeves: outline, shoulder, elbow. head: the middle of the head, and the tip of the nose.
# scrap: where the sheet's grey still shows through her hair. braid: the line it hangs down.
# towel: left, top, right, bottom.
# eyes: middle of the line between the corners, half its length, its slope in degrees, then how far
# the lower edge of the lashes is above it and the lower lid below. A half length of 0 is an eye already shut.
# mouth: the same for the line between the lips, then how far its middle sags; 0 is already open.
# brows: the middle of each.
SHAPES = {
    "neutral": dict(
        arms=[
            (pts("26,302 40,297 58,294 72,298 81,312 89,335 100,354 111,366 128,363 140,351 155,346 168,349 181,356 179,362 166,361 173,372 182,380 179,386 177,395 170,397 164,394 165,403 155,405 140,396 127,388 122,397 108,401 97,395 79,379 59,356 41,333 28,313"), 4, 58, (54, 284), (109, 377), 0),
            (pts("386,296 387,310 379,333 363,353 346,369 331,389 322,395 312,395 306,391 297,401 289,401 287,395 279,391 275,385 271,378 277,370 272,357 281,349 292,345 299,353 312,361 321,350 331,332 337,306 348,295 366,290"), 4, 58, (378, 285), (320, 376), 1),
        ],
        fill=[(pts("143,338 212,338 212,418 165,406 118,402 128,374"), "asks"), (pts("262,338 288,333 297,348 308,366 319,402 300,420 262,402"), "asks")],
        sleeves=[(pts("108,174 150,170 152,230 128,268 90,300 88,314 8,314 10,292 58,228"), (126, 206), (54, 284)),
                 (pts("296,168 332,178 402,278 402,320 330,316 332,296 312,290 304,255"), (312, 204), (378, 285))],
        head=(208, 82), nose=(216, 89), scrap=[(236, 118, 264, 158), (247, 80, 266, 118)],
        braid=pts("168,150 172,220 168,315"), towel=(262, 162, 322, 292),
        eyes=[(196, 79, 10.5, 0, 3.5, 1.5), (233.5, 80, 10.5, 2, 2.8, 2)], mouth=(214, 103.3, 20, 1, 1.4), brows=pts("198,65 234,67.5")),
    "joke": dict(
        arms=[
            (pts("54,291 65,278 77,256 82,242 75,228 67,208 59,196 50,184 53,178 61,181 74,198 59,166 61,157 70,158 83,190 69,155 73,146 81,149 95,186 87,154 93,148 100,154 108,188 116,204 121,195 130,185 142,185 143,193 133,207 127,221 113,237 109,250 106,275 105,300 99,315 88,327 72,332 59,315 54,301"), 34, 78, (80, 319), (99, 235), 0),
            (pts("370,293 375,305 367,326 353,349 333,369 323,381 316,390 306,392 300,387 290,398 284,395 290,386 279,389 273,384 278,378 269,377 267,371 281,360 270,358 267,351 282,342 289,345 294,353 304,357 313,345 319,330 319,312 333,296 352,292"), 4, 58, (366, 288), (312, 376), 1),
        ],
        fill=[(pts("104,178 142,174 152,240 122,292 104,292 107,250 112,230"), "neutral"), (pts("56,285 106,285 100,318 72,332 58,314"), None),
              (pts("262,336 285,333 296,353 306,368 312,396 290,412 262,402"), "asks")],
        follows=[(pts("26,200 84,200 86,286 58,316 26,300"), 0)],
        sleeves=[(pts("100,170 150,170 160,230 125,292 114,325 80,350 32,322 38,285 70,228"), (118, 206), (80, 319)),
                 (pts("294,166 326,176 387,285 384,314 318,314 310,295 302,250"), (304, 204), (366, 288))],
        head=(174, 80), nose=(191, 76), scrap=[(214, 50, 242, 158)],
        braid=pts("172,150 178,220 176,310"), towel=(255, 162, 322, 292),
        eyes=[(162, 76, 0, 0, 0, 0), (196, 63, 0, 0, 0, 0)], mouth=(192, 98, 0, 0, 0), brows=pts("165,62 196,55")),
    "stern": dict(
        arms=[
            (pts("295,266 315,266 329,272 338,288 339,305 334,319 318,324 298,328 275,326 250,320 210,309 232,299 255,285 280,273"), 40, 58, (334, 288), (226, 306), 1),
            (pts("151,221 160,225 172,228 183,239 193,253 176,253 160,249 153,246 145,239 142,230 149,229"), 70, 70, (334, 288), (226, 306), 1),
            (pts("151,290 156,268 162,255 175,250 190,251 210,256 235,257 262,252 275,251 288,257 297,268 280,274 255,286 235,299 212,307 190,311 170,309 157,307 150,298"), 52, 72, (138, 292), (296, 264), 0),
        ],
        fill=[(pts("118,212 302,212 322,322 128,332"), "neutral")],
        sleeves=[(pts("84,166 150,168 168,230 168,312 150,322 114,297 86,250"), (122, 204), (138, 292)),
                 (pts("290,170 320,188 358,275 347,320 330,327 298,265 296,230"), (310, 204), (334, 288))],
        head=(212, 80), nose=(233, 88), scrap=[(236, 126, 264, 152), (253, 80, 274, 126)],
        braid=pts("176,150 181,190 182,240"), towel=(244, 162, 300, 256),
        eyes=[(211, 75, 10.5, 12, 3.5, 3), (243.5, 85, 8.5, 20, 3, 3.5)], mouth=(222.5, 109, 14, 16.5, -3), brows=pts("217,63 247,73")),
    "asks": dict(
        arms=[
            (pts("73,202 79,188 87,172 102,163 130,155 150,146 157,136 161,126 168,123 179,132 185,145 191,158 184,164 172,163 160,173 145,186 134,201 122,215 112,226 98,221 90,222 79,215"), 40, 26, (84, 206), (166, 148), 0),
            (pts("315,352 331,340 346,337 357,341 360,360 358,400 353,430 351,455 354,490 351,511 343,521 330,531 316,536 311,531 321,518 321,500 319,490 319,512 310,518 307,510 309,480 317,462 323,450 322,430 317,400"), 14, 26, (338, 326), (338, 452), 1),
        ],
        fill=[(pts("82,214 95,190 120,177 150,168 166,152 172,128 197,122 197,172 130,222 90,224"), None)],
        follows=[(pts("46,155 86,155 84,196 68,212 46,212"), 0)],
        sleeves=[(pts("54,185 100,166 150,173 138,252 90,257 52,220"), (128, 204), (84, 206)),
                 (pts("300,170 332,178 370,300 372,350 352,364 303,364 296,330 304,290"), (314, 204), (338, 326))],
        head=(210, 86), nose=(248, 104), scrap=[(256, 76, 288, 154)],
        braid=pts("172,150 166,220 155,315"), towel=(248, 160, 314, 298),
        eyes=[(217, 99, 10.5, -14, 3.5, 4), (248, 88, 7.5, -28, 3.5, 3)], mouth=(244.5, 126, 13, -22, -2), brows=pts("222,87 249,78")),
}


def polygon(outline, soft=0.7):
    big = Image.new("L", (W * 4, H * 4))
    ImageDraw.Draw(big).polygon([(x * 4, y * 4) for x, y in outline], fill=255)
    return np.asarray(big.resize((W, H), Image.BOX).filter(ImageFilter.GaussianBlur(soft)), np.float32) / 255


def blur(a, radius):
    # Pillow only blurs bytes, and a depth in bytes comes out in steps.
    pad = int(radius * 3)
    kernel = np.exp(-np.arange(-pad, pad + 1) ** 2 / (2 * radius * radius))
    kernel /= kernel.sum()
    for axis in (0, 1):
        a = np.apply_along_axis(lambda line: np.convolve(np.pad(line, pad, "edge"), kernel, "valid"), axis, a)
    return a


def spread(rgb, known):
    """Fills what isn't known from what's round it: averages down to one pixel, then back up through the gaps."""
    levels = [(rgb * known[..., None], known)]
    while min(levels[-1][1].shape) > 1:
        c, k = levels[-1]
        h, w = (k.shape[0] + 1) // 2 * 2, (k.shape[1] + 1) // 2 * 2
        c = np.pad(c, ((0, h - c.shape[0]), (0, w - c.shape[1]), (0, 0)))
        k = np.pad(k, ((0, h - k.shape[0]), (0, w - k.shape[1])))
        c2 = c.reshape(h // 2, 2, w // 2, 2, 3).sum((1, 3))
        k2 = k.reshape(h // 2, 2, w // 2, 2).sum((1, 3))
        over = np.maximum(k2, 1)
        levels.append((c2 / over[..., None], k2 / over))
    colour = levels[-1][0] / np.maximum(levels[-1][1], 1e-6)[..., None]
    for c, k in reversed(levels[:-1]):
        up = Image.merge("RGB", [Image.fromarray(np.clip(colour[..., i], 0, 255).astype(np.uint8)) for i in range(3)])
        up = np.asarray(up.resize((k.shape[1], k.shape[0]), Image.BILINEAR), np.float32)
        colour = c + up * (1 - np.clip(k, 0, 1))[..., None]
    return colour


def borrowed(rgb, known, outline, other):
    """
    What another painting of her shows inside an outline this one hides: slid to where the two
    agree best round it, then tinted a little toward what's at the edge.
    """
    theirs = np.asarray(Image.open(POSES / f"kasia_{other}.png").convert("RGBA"), np.float32)
    bare = (theirs[..., 3] > 200) & (widened(np.clip(np.maximum.reduce([polygon(a[0]) for a in SHAPES[other]["arms"]]), 0, 1), 5) < 0.1)
    inner = polygon(outline)
    ring = (blur(inner, 8) > 0.05) & (known > 0.5)
    best = None
    for dy in range(-16, 17, 2):
        for dx in range(-16, 17, 2):
            there, shows = np.roll(theirs[..., :3], (dy, dx), (0, 1)), np.roll(bare, (dy, dx), (0, 1))
            both = ring & shows
            if both.sum() < ring.sum() * 0.4:
                continue
            off = np.abs(rgb[both] - there[both]).mean()
            if best is None or off < best[0]:
                best = off, there, shows
    _, there, shows = best
    tint = spread(np.clip((rgb - there) / 2 + 128, 0, 255), known * shows)
    # Only partly: what's round it is mostly the arm's own shadow.
    return np.clip(there + (tint - 128) * 0.7, 0, 255), shows * inner


def widened(mask, size):
    return np.asarray(Image.fromarray((mask * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(size)), np.float32) / 255


def inside(mask, most):
    """How far in from the edge each pixel is, up to `most`."""
    picture, depth = Image.fromarray((mask * 255).astype(np.uint8)), np.zeros((H, W), np.float32)
    picture = picture.point(lambda v: 255 if v > 127 else 0)
    for i in range(most):
        depth += np.asarray(picture, np.float32) / 255
        # Square and cross by turns, so the steps go in as an octagon.
        a = np.asarray(picture)
        if i % 2:
            picture = picture.filter(ImageFilter.MinFilter(3))
        else:
            p = np.pad(a, 1)
            picture = Image.fromarray(np.minimum.reduce([a, p[:-2, 1:-1], p[2:, 1:-1], p[1:-1, :-2], p[1:-1, 2:]]))
    return depth


def dome(depth, reach):
    """A round edge: quick to rise at the outline, flat at the middle."""
    return np.sqrt(np.clip(1 - (1 - np.minimum(depth, reach) / reach) ** 2, 0, 1))


def bump(x, y, at, wide, tall):
    return np.exp(-(((x - at[0]) / wide) ** 2 + ((y - at[1]) / tall) ** 2) / 2)


def smooth(t):
    t = np.clip(t, 0, 1)
    return t * t * (3 - 2 * t)


def along(x, y, a, b):
    ab = np.subtract(b, a)
    return ((x - a[0]) * ab[0] + (y - a[1]) * ab[1]) / float(ab @ ab)


def line_through(x, y, points, wide):
    """1 on a line, dying away `wide` to either side."""
    near = np.full(x.shape, 1e9, np.float32)
    for a, b in zip(points, points[1:]):
        t = np.clip(along(x, y, a, b), 0, 1)
        near = np.minimum(near, np.hypot(x - a[0] - t * (b[0] - a[0]), y - a[1] - t * (b[1] - a[1])))
    return np.exp(-(near / wide) ** 2)


def write_grid(out, box, step, depth, *weights):
    """One mesh: left, top, step, columns, rows (floats), then depth and each weight as rows of floats."""
    x0, y0, x1, y1 = box
    cols, rows = int((x1 - x0) / step) + 1, int((y1 - y0) / step) + 1
    out += struct.pack("<5f", x0, y0, step, cols, rows)
    ys = np.clip(np.round(y0 + np.arange(rows) * step).astype(int), 0, H - 1)
    xs = np.clip(np.round(x0 + np.arange(cols) * step).astype(int), 0, W - 1)
    for a in (depth, *weights):
        out += a[np.ix_(ys, xs)].astype("<f4").tobytes()


def make(name, shape, check):
    painting = np.asarray(Image.open(POSES / f"kasia_{name}.png").convert("RGBA"), np.float32)
    rgb, alpha = painting[..., :3], painting[..., 3] / 255
    y, x = np.mgrid[0:H, 0:W].astype(np.float32)

    # The sheet's grey showing through her loose hair, which the cut-out missed.
    for l, t, r, b in shape["scrap"]:
        grey = (np.ptp(rgb, axis=2) < 26) & (rgb.min(2) > 105) & (x >= l) & (x <= r) & (y >= t) & (y <= b)
        alpha = np.where(grey, 0, alpha)

    arms = [polygon(a[0]) for a in shape["arms"]]
    arm = np.clip(np.maximum.reduce(arms), 0, 1)
    fill = np.maximum.reduce([polygon(outline, 1.2) for outline, _ in shape["fill"]])

    near_arm = widened(arm, 5)
    sleeves = []
    for outline, shoulder, elbow in shape["sleeves"]:
        sleeves.append(blur(polygon(outline, 3) * smooth((along(x, y, shoulder, elbow) + 0.05) / 0.5), 3))
    # A sleeve goes on a little way up inside its cuff, so no gap opens when the forearm moves in it.
    cuff = np.maximum(*sleeves) * alpha * (near_arm < 0.1)
    fill = np.maximum(fill, blur(widened((cuff > 0.3).astype(np.float32), 29), 1.5))
    known = ((alpha > 0.8) & (near_arm < 0.1)).astype(np.float32)
    behind = spread(rgb, known)
    for outline, other in shape["fill"]:
        if other:
            seen, where = borrowed(rgb, known, outline, other)
            behind += (seen - behind) * blur(where, 1.5)[..., None]
    mix = np.maximum(near_arm, 1 - alpha)[..., None]
    # Right against her body there's no rim to clear round an arm.
    beside = widened(known, 7) * (1 - arm)
    body_alpha = np.where(near_arm > 0.02, alpha * np.maximum(np.maximum(1 - near_arm, fill), beside), alpha)
    body = np.dstack([rgb * (1 - mix) + behind * mix, body_alpha * 255])
    arms_rgb = spread(rgb, ((alpha > 0.8) & (arm > 0.9)).astype(np.float32))
    arms_out = np.dstack([rgb * arm[..., None] + arms_rgb * (1 - arm[..., None]), arm * alpha * 255])
    OUT.mkdir(parents=True, exist_ok=True)
    for part, picture in (("body", body), ("arms", arms_out)):
        Image.fromarray(np.clip(picture, 0, 255).astype(np.uint8), "RGBA").save(OUT / f"kasia_{name}_{part}.png")

    # How far she stands out of the page: round limbs, a rounder head with a nose on it.
    depth = 44 * dome(inside(body_alpha, 44), 44)
    hx, hy = shape["head"]
    ball = np.sqrt(np.clip(1 - ((x - hx) / 60) ** 2 - ((y - hy) / 72) ** 2, 0, 1))
    is_head = 1 - smooth((y - (hy + 38)) / 26)
    depth = depth * (1 - is_head) + (62 * ball * dome(inside(body_alpha, 20), 20)) * is_head
    depth += 7 * bump(x, y, (186, 238), 20, 22) + 7 * bump(x, y, (258, 238), 20, 22)
    depth = blur(depth, 3.5)
    nx, ny = shape["nose"]
    depth += 11 * bump(x, y, (nx, ny), 5, 6) + 5 * bump(x, y, (nx - (nx - hx) * 0.15, ny - 13), 4, 10)

    # The loosest strands are all but flat, and still need something to be painted on.
    depth += widened((body_alpha > 0.02).astype(np.float32), 9)

    # What hangs swings most at its end.
    braid = line_through(x, y, shape["braid"], 16) * np.clip((y - 150) / 160, 0, 1) ** 1.5
    l, t, r, b = shape["towel"]
    towel = smooth((x - l) / 10 + 1) * smooth((r - x) / 10 + 1) * np.clip((y - t) / (b - t), 0, 1) ** 2 * smooth((b - y) / 12 + 1)

    follows = [np.zeros((H, W), np.float32) for _ in range(2)]
    for outline, side in shape.get("follows", []):
        follows[side] = blur(polygon(outline), 6)

    out = bytearray()
    for part in (*shape["eyes"], shape["mouth"], *shape["brows"]):
        out += struct.pack(f"<{len(part)}f", *part)
    out += struct.pack("<i", len(arms))
    write_grid(out, (72, 6, 312, 162), 2, depth, *sleeves, braid, towel, *follows)
    write_grid(out, (0, 160, 412, 885), 5, depth, *sleeves, braid, towel, *follows)
    stand = np.zeros((H, W), np.float32)
    for (outline, at_elbow, at_hand, elbow, wrist, side), mask in zip(shape["arms"], arms):
        reach = np.clip(along(x, y, elbow, wrist), 0, 1.2)
        lift = at_elbow + (at_hand - at_elbow) * np.minimum(reach, 1) + 15 * blur(dome(inside(mask, 15), 15), 1.5)
        # Always clear of what it lies on, or she'd show through it.
        lift = np.maximum(lift, depth + 5)
        xs, ys = [p[0] for p in outline], [p[1] for p in outline]
        box = (max(0, int(min(xs)) - 3), int(min(ys)) - 3, min(W - 1, int(max(xs)) + 4), int(max(ys)) + 4)
        out += struct.pack("<i", side)
        write_grid(out, box, 3, lift, mask, smooth((reach - 0.8) / 0.3))
        stand = np.where(mask > 0.5, lift, stand)
    (OUT / f"kasia_{name}_shape.bytes").write_bytes(out)

    if check:
        sheet = Image.new("RGB", (W * 4, 560), (120, 150, 170))
        for i, picture in enumerate((body, arms_out)):
            im = Image.fromarray(np.clip(picture, 0, 255).astype(np.uint8), "RGBA")
            sheet.paste(im, (i * W, 0), im)
        full = np.where(stand > 0, stand, depth * (body_alpha > 0.5))
        sheet.paste(Image.fromarray(np.clip(full * 2.6, 0, 255).astype(np.uint8)), (2 * W, 0))
        sheet.paste(Image.fromarray(np.clip((sleeves[0] + sleeves[1] + braid + towel) * 255, 0, 255).astype(np.uint8)), (3 * W, 0))
        sheet.save(Path(check) / f"bake_{name}.png")


if __name__ == "__main__":
    folder = sys.argv[sys.argv.index("--check") + 1] if "--check" in sys.argv else None
    for pose, outlines in SHAPES.items():
        make(pose, outlines, folder)
        print(f"kasia_{pose}: body, arms and shape")
