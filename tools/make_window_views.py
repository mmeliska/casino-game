#!/usr/bin/env python3
"""Splits a room painted once for each time and weather into one room and the views from its window
(an experiment, Mike, 2026-12-24). The motel office's six plates are the same room; only what's
outside the glass changes. Writes to Resources/Rooms/:
  <place>_room.png          the room, see-through where there's glass
  <place>_view_<when>.png   what's outside, only the part round the glass (RoomWindow.cs has where)
The rain and snow painted in the open sky come out, since the game draws it falling (RoomMotion).

    python3 tools/make_window_views.py [--check folder]   (--check also writes pictures to look at)
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
PLATES = ROOT / "game/Assets/Resources/Plates"
OUT = ROOT / "game/Assets/Resources/Rooms"

PLACE = "motel_office"
WHEN = ["day", "day_rain", "day_winter", "night", "night_rain", "night_winter"]
ROOM_FROM = "night"
# Left, top, width, height on the plate: every pane is inside it.
VIEW = (852, 186, 818, 372)

# The glass, read off the plates in their pixels: the window's two panes below the blinds, less the
# lamp that stands in front of them, and the door's nine, which lean with its two bars.
WINDOW = [[(1207, 274), (1433, 235), (1433, 538), (1207, 513)], [(1462, 234), (1671, 194), (1671, 558), (1462, 541)]]
LAMP = [(1518, 575), (1560, 486), (1563, 482), (1596, 480), (1599, 474), (1606, 474), (1609, 480), (1640, 482), (1645, 488), (1674, 552), (1674, 575)]
DOOR_ACROSS = [(865, 890), (898, 918), (925, 950)]
# Each row's top and bottom, at x 871 and at x 949.
DOOR_DOWN = [((251, 227), (304, 282)), ((314, 297), (369, 355)), ((378, 367), (443, 447))]


def pane(across, down):
    (x0, x1), (top, bottom) = across, down
    at = lambda line, x: line[0] + (line[1] - line[0]) * (x - 871) / 78
    return [(x0, at(top, x0)), (x1, at(top, x1)), (x1, at(bottom, x1)), (x0, at(bottom, x0))]


DOOR = [pane(across, down) for down in DOOR_DOWN for across in DOOR_ACROSS]

# Open sky, where the painted rain and snow can come out without taking the leaves or the chimneys along.
SKY = [
    [(1207, 277), (1275, 266), (1282, 305), (1325, 325), (1345, 338), (1431, 346), (1431, 354), (1207, 356)],
    [(1462, 344), (1500, 351), (1536, 353), (1536, 362), (1462, 362)], [(1570, 346), (1669, 332), (1669, 352), (1570, 358)],
    [(864, 262), (950, 240), (950, 335), (864, 344)],
]
CHIMNEYS = [[(a, b), (c, b), (c, 370), (a, 370)] for a, b, c in ((1225, 356, 1233), (1257, 351, 1263), (1265, 340, 1274), (1281, 332, 1292), (1316, 314, 1329))]

# What the pasted snow missed on the daytime plate: the strip beside the lamp and the panes' left edges.
MISSED = [[(1636, 478), (1642, 483), (1674, 513), (1674, 562), (1640, 495)]] + [pane(across, down) for down in DOOR_DOWN for across in ((864, 872), (897, 902), (924, 932))]


def inside(outlines, size, soft=0.0):
    big = Image.new("L", (size[0] * 2, size[1] * 2))
    for outline in outlines:
        ImageDraw.Draw(big).polygon([(x * 2, y * 2) for x, y in outline], fill=255)
    small = big.resize(size, Image.BOX)
    return np.asarray(small.filter(ImageFilter.GaussianBlur(soft)) if soft else small, np.float32) / 255


def picture(mask):
    return Image.fromarray((np.clip(mask, 0, 1) * 255).astype(np.uint8))


def slide(a, size, axis, pick):
    """The least or most of each pixel's neighbours along one axis."""
    r = size // 2
    pad = [(0, 0)] * a.ndim
    pad[axis] = (r, r)
    a = np.pad(a, pad, "edge")
    return pick([np.take(a, range(i, i + a.shape[axis] - 2 * r), axis) for i in range(size)], 0)


def opened(a, size, axis):
    """Without whatever's bright and thinner than size along the axis."""
    return slide(slide(a, size, axis, np.min), size, axis, np.max)


def without_weather(view, when, sky):
    if "rain" in when:
        plain = opened(view, 5, 1)
    elif "winter" in when:
        # A flake is small both ways; a chimney or a branch is long one way.
        plain = np.maximum(opened(view, 9, 0), opened(view, 9, 1))
    else:
        return view
    plain = np.asarray(Image.fromarray(plain.astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.2)), np.float32)
    brighter = np.clip(((view - plain).max(2) - 4) / 8, 0, 1)
    # Round a speck too, where it fades into the sky.
    brighter = np.asarray(picture(brighter).filter(ImageFilter.MaxFilter(3)), np.float32) / 255
    return view + (plain - view) * (brighter * sky)[..., None]


def patched_snow(view, missed):
    """The daytime snow was pasted into the night's room and missed some of the glass: that takes what's beside it."""
    out = view.copy()
    # The ground beside the lamp has nothing near it; the same ground further left does.
    strip = missed.copy()
    strip[:, :1630 - VIEW[0]] = False
    ys, xs = np.where(strip)
    out[ys, xs] = view[ys, xs - 170]
    todo = missed & ~strip
    while todo.any():
        for dy, dx in ((0, -1), (-1, 0), (0, 1), (1, 0)):
            good = np.roll(~todo, (dy, dx), (0, 1)) & todo
            out[good] = np.roll(out, (dy, dx), (0, 1))[good]
            todo &= ~good
    return out


def main(check):
    paint = {w: np.asarray(Image.open(PLATES / f"{PLACE}_{w}.png").convert("RGB"), np.float32) for w in WHEN}
    h, w = paint[ROOM_FROM].shape[:2]
    size = (w, h)
    left, top, wide, high = VIEW
    part = (slice(top, top + high), slice(left, left + wide))

    glass = inside(WINDOW + DOOR, size) * (1 - inside([LAMP], size))
    see_through = np.asarray(picture(glass).filter(ImageFilter.GaussianBlur(0.5)), np.float32) / 255

    OUT.mkdir(parents=True, exist_ok=True)
    alpha = np.round((1 - see_through) * 255)
    Image.fromarray(np.dstack([paint[ROOM_FROM], alpha]).astype(np.uint8), "RGBA").save(OUT / f"{PLACE}_room.png")

    sky = (inside(SKY, size, 1.5) * (1 - inside(CHIMNEYS, size, 0.7)) * glass)[part]
    # Along the top of the glass the paste is a pixel or two short as well.
    edge = np.asarray(picture(glass).filter(ImageFilter.MinFilter(9))) < 128
    for when in WHEN:
        view = paint[when][part]
        if when == "day_winter":
            same = np.abs(paint[when] - paint[ROOM_FROM]).max(2) < 14
            view = patched_snow(view, ((inside(MISSED, size) > 0.3) | same & edge)[part] & (glass > 0)[part])
        view = without_weather(view, when, sky)
        Image.fromarray(np.clip(view, 0, 255).astype(np.uint8)).save(OUT / f"{PLACE}_view_{when}.png")
        if check:
            whole = paint[ROOM_FROM].copy()
            a = see_through[part][..., None]
            whole[part] = whole[part] * (1 - a) + view * a
            Image.fromarray(np.clip(whole, 0, 255).astype(np.uint8)).save(Path(check) / f"layered_{when}.png")
    if check:
        picture(see_through).save(Path(check) / "glass.png")
    print(f"{PLACE}: a room and {len(WHEN)} views, {see_through.mean():.0%} of it glass")


if __name__ == "__main__":
    main(sys.argv[sys.argv.index("--check") + 1] if "--check" in sys.argv else None)
