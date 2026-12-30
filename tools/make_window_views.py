#!/usr/bin/env python3
"""Splits a place painted once for each time and weather into layers the game can move
(Mike, 2026-12-24), from the paintings in Images/Locations. The game has no plates of these places,
only the layers. Writes to Resources/Rooms/, for RoomWindow.cs:
  <place>_room.png          the room, see-through where there's glass
  <place>_view_<when>.png   what's outside, only the part round the glass (RoomWindow.cs has where)
  <place>_light_<when>.png  how much lighter or darker than _room.png it's painted then, a half or a third the size
  <place>_wet.png           what's only there when it's wet out, see-through round it
  <place>_open.png          (or, where its paintings differ, <place>_open_<when>.png) where rain and snow fall: red far off, green in the middle, blue up close;
                            see-through but for the wet ground outdoors, where the rain splashes
A place outdoors has no room: its views are the whole plate, with the weather in front of them.
The rain and snow painted in the open sky come out, since the game draws it falling (RoomMotion).
Every place outdoors but the forecourt is cut the same way (Mike, 2026-12-25), from the outlines in
tools/outdoors/<place>.py, and has an _open picture for each weather: <place>_open_<when>.png.

    python3 tools/make_window_views.py [place ...] [--check folder]   (--check also writes pictures to look at)
"""
import importlib.util
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

from import_plates import painting

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "game/Assets/Resources/Rooms"

WHEN = ["day", "day_rain", "day_winter", "night", "night_rain", "night_winter"]
WEATHER = [when for when in WHEN if "_" in when]
ROOM_FROM = "night"


# ---- The motel office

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


def blurred(a, soft):
    """Blurred keeping its fractions and its signs, which Pillow won't."""
    r = int(np.ceil(soft * 3))
    curve = np.exp(-0.5 * (np.arange(-r, r + 1) / soft) ** 2).astype(np.float32)
    for axis in (0, 1):
        pad = [(r, r) if i == axis else (0, 0) for i in range(a.ndim)]
        wide = np.pad(a, pad, "edge")
        a = sum(k * np.take(wide, range(i, i + a.shape[axis]), axis) for i, k in enumerate(curve / curve.sum()))
    return a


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


def opened_along(a, size, step):
    """Without whatever's bright and shorter than size along a line: step is one pixel of it, down and across."""
    r = size // 2
    h, w = a.shape[:2]

    def along(b, pick):
        wide = np.pad(b, [(r, r), (r, r)] + [(0, 0)] * (b.ndim - 2), "edge")
        return pick([wide[r + i * step[0]:r + i * step[0] + h, r + i * step[1]:r + i * step[1] + w] for i in range(-r, r + 1)], 0)

    return along(along(a, np.min), np.max)


def calm(view, within, times=1.8):
    """Where a picture's as smooth as its sky, with no leaf, twig, wire or roof near: 1 there, 0 where it's
    busy. The sky's outline only has to keep off what's smooth itself. How smooth the sky is comes from the
    calmest tenth of what's within the outline, so it holds by day and after dark."""
    busy = blurred(np.abs(view - blurred(view, 2.5)).max(2), 6)
    most = times * np.percentile(busy[within > 0.5], 10)
    smooth = picture(np.clip((most - busy) / (most * 0.25), 0, 1)).filter(ImageFilter.MinFilter(7))
    return np.asarray(smooth.filter(ImageFilter.GaussianBlur(2)), np.float32) / 255


def without_flakes(view, sky, size=9):
    """The painted snow out of a sky with branches across it: a flake is small every way, and a branch,
    a wire or the snow lying along one is long one way, whichever way it slants."""
    plain = np.max([opened_along(view, size, step) for step in ((0, 1), (1, 0), (1, 1), (1, -1))], 0)
    plain = np.asarray(Image.fromarray(plain.astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.2)), np.float32)
    brighter = np.clip(((view - plain).max(2) - 4) / 8, 0, 1)
    brighter = np.asarray(picture(brighter).filter(ImageFilter.MaxFilter(3)), np.float32) / 255
    return view + (plain - view) * (brighter * sky)[..., None]


def without_streaks(view, sky):
    """The same for a whole sky of painted rain: a streak is thin and only a little lighter than what's behind it."""
    middle = lambda a: np.asarray(Image.fromarray(a.astype(np.uint8)).filter(ImageFilter.MedianFilter(9)), np.float32)
    plain = middle(view)
    streak = np.clip((view.mean(2) - plain.mean(2) - 1) / 4, 0, 1)
    streak = np.asarray(picture(streak).filter(ImageFilter.MaxFilter(3)), np.float32) / 255
    return view + (plain - view) * (streak * sky)[..., None]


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


def painted(place):
    return {w: np.asarray(Image.open(painting(f"{place}_{w}")).convert("RGB"), np.float32) for w in WHEN}


def save(name, pixels, mode="RGB"):
    Image.fromarray(np.clip(np.round(pixels), 0, 255).astype(np.uint8), mode).save(OUT / f"{name}.png")


def cut(view):
    left, top, wide, high = view
    return slice(top, top + high), slice(left, left + wide)


def see_through(glass):
    return np.asarray(picture(glass).filter(ImageFilter.GaussianBlur(0.5)), np.float32) / 255


def office(check):
    paint = painted("motel_office")
    h, w = paint[ROOM_FROM].shape[:2]
    size, part = (w, h), cut(VIEW)
    glass = inside(WINDOW + DOOR, size) * (1 - inside([LAMP], size))
    clear = see_through(glass)
    save("motel_office_room", np.dstack([paint[ROOM_FROM], (1 - clear) * 255]), "RGBA")

    sky = (inside(SKY, size, 1.5) * (1 - inside(CHIMNEYS, size, 0.7)) * glass)[part]
    # Along the top of the glass the paste is a pixel or two short as well.
    edge = np.asarray(picture(glass).filter(ImageFilter.MinFilter(9))) < 128
    for when in WHEN:
        view = paint[when][part]
        if when == "day_winter":
            same = np.abs(paint[when] - paint[ROOM_FROM]).max(2) < 14
            view = patched_snow(view, ((inside(MISSED, size) > 0.3) | same & edge)[part] & (glass > 0)[part])
        view = np.floor(np.clip(without_weather(view, when, sky), 0, 255))
        save(f"motel_office_view_{when}", view)
        if check:
            whole = paint[ROOM_FROM].copy()
            a = clear[part][..., None]
            whole[part] = whole[part] * (1 - a) + view * a
            Image.fromarray(whole.astype(np.uint8)).save(Path(check) / f"motel_office_{when}.png")


# ---- Bridgehead's store: the light inside changes too, and there's a sign on the wet floor.

STORE_VIEW = (1172, 52, 488, 684)
STORE_GLASS = [
    [(1178.4, 315.8), (1206, 301.8), (1206, 447.5), (1178.4, 447.5)],
    [(1218.4, 296.6), (1257.6, 275.8), (1257.6, 459), (1253.5, 459), (1253, 453), (1250, 449), (1218.4, 446.5)],
    [(1329.4, 239.8), (1370.7, 216.6), (1371.5, 300), (1374.4, 563), (1352, 559.5), (1329.4, 559)],
    [(1393.4, 203.2), (1432.8, 182.2), (1432.8, 255.5), (1393.4, 274.2)],
    [(1458.4, 167.8), (1508.2, 140), (1508.2, 225), (1497, 224.5), (1458.4, 243)],
    [(1540.9, 120.2), (1648.2, 58), (1651, 300), (1654, 590.5), (1590, 578.5), (1543, 569.5)],
    [(1398.2, 329.8), (1440.5, 315.8), (1443, 696.5), (1400.2, 677.5)],
    [(1466.9, 305.8), (1509.5, 292.8), (1512.4, 727.5), (1469, 707.5)],
]
URN = [(1296, 470), (1303, 463), (1327, 461), (1345, 462), (1350.5, 467), (1349.5, 475), (1347, 478), (1347, 521), (1349.5, 521), (1349.5, 528), (1347.5, 530), (1347.5, 546), (1351.5, 547), (1353.5, 553), (1353, 562), (1296, 562)]
HANDLES = [[(1430, 500), (1434, 495.5), (1445, 495.5), (1445, 555), (1434, 553), (1430, 548)], [(1446, 496.5), (1474, 497.5), (1479, 502), (1479, 549), (1474, 555.5), (1446, 555.5)]]
IN_HANDLES = [[(1437.8, 502.5), (1441, 502.5), (1441, 547), (1437.8, 546)], [(1466.9, 504), (1470.5, 504), (1472.5, 507), (1472.5, 547), (1467.5, 548.5)]]
STORE_SKY = [
    [(1172, 280), (1262, 270), (1262, 330), (1172, 336)], [(1325, 210), (1376, 210), (1376, 296), (1325, 306)],
    [(1390, 170), (1512, 130), (1512, 280), (1390, 280)], [(1536, 50), (1656, 50), (1656, 224), (1600, 226), (1536, 262)],
]
# The sign and its reflection.
WET = (976, 612, 144, 300)

# What's near enough to hide the far rain, and what the canopy keeps the middle of it off.
STORE_CANOPY = [[(1320, 344), (1466, 303), (1490, 294), (1660, 302), (1660, 350), (1541, 362), (1470, 374), (1320, 374)]]
STORE_PUMPS = [[(1396, 360), (1413, 360), (1413, 540), (1396, 540)], [(1342, 424), (1376, 424), (1376, 540), (1342, 540)], [(1563, 336), (1585, 336), (1585, 404), (1563, 404)], [(1565, 402), (1628, 402), (1630, 565), (1560, 565)]]
STORE_GROUND = [[(1172, 505), (1660, 505), (1660, 740), (1172, 740)]]

# How many times smaller the light's picture is, finer by day for the sun's edges, and what counts as no change.
LIGHT_SHRINK, LIGHT_ZERO = {"day": 2}, 64


def store(check):
    place = "bridgehead_store"
    paint = painted(place)
    h, w = paint[ROOM_FROM].shape[:2]
    size, part = (w, h), cut(STORE_VIEW)
    kept = inside([URN] + HANDLES, size) * (1 - inside(IN_HANDLES, size))
    glass = inside(STORE_GLASS, size) * (1 - kept)
    clear = see_through(glass)
    room = paint[ROOM_FROM]
    save(f"{place}_room", np.dstack([room, (1 - clear) * 255]), "RGBA")

    # The sign's outline, and its reflection by how much yellower the floor is there.
    at, wet = cut(WET), paint["night_rain"]
    yellower = (wet[..., 0] - wet[..., 2]) - (room[..., 0] - room[..., 2])
    reflection = np.clip(blurred(yellower, 1.5) / 25, 0, 1) * inside(SIGN_REFLECTION, size, 3)
    sign = np.maximum(inside(SIGN, size, 0.6), reflection)
    save(f"{place}_wet", np.dstack([wet, sign * 255])[at], "RGBA")
    wet_room = room + (wet - room) * sign[..., None]

    solid = 1 - np.asarray(picture(glass).filter(ImageFilter.MaxFilter(5)), np.float32) / 255
    sky = (inside(STORE_SKY, size, 1.5) * glass)[part]
    for when in WHEN:
        base = room if when in ("day", "night") else wet_room
        # Under the glass there's nothing to light: it takes what's round it.
        shrink = LIGHT_SHRINK.get(when, 3)
        soft = 0.5 * shrink
        light = blurred((paint[when] - base) * solid[..., None], soft) / np.maximum(blurred(solid, soft), 0.02)[..., None]
        small = Image.fromarray(np.clip(np.round(light + LIGHT_ZERO), 0, 255).astype(np.uint8)).resize((w // shrink, h // shrink), Image.BOX)
        if when != ROOM_FROM:
            small.save(OUT / f"{place}_light_{when}.png")
        view = without_weather(paint[when][part], when, sky)
        save(f"{place}_view_{when}", view)
        if check:
            lit = base + (np.asarray(small.resize(size, Image.BILINEAR), np.float32) - LIGHT_ZERO if when != ROOM_FROM else 0)
            a = clear[part][..., None]
            lit[part] = lit[part] * (1 - a) + view * a
            Image.fromarray(np.clip(lit, 0, 255).astype(np.uint8)).save(Path(check) / f"{place}_{when}.png")
            off = np.abs(np.clip(lit, 0, 255) - paint[when])
            print(f"  {when}: {off.mean():.1f} off the painting, {np.abs(base - paint[when]).mean():.1f} without its light")

    near = inside(STORE_CANOPY + STORE_PUMPS, size, 1)
    ground = inside(STORE_GROUND, size, 6)
    under = inside([[(1320, 350), (1660, 318), (1660, 560), (1320, 560)]], size, 4)
    save(f"{place}_open", np.dstack([(1 - near) * (1 - ground), (1 - near) * (1 - under), np.ones((h, w))])[part] * 255)
    if check:
        picture(clear).save(Path(check) / f"{place}_glass.png")


# The sign itself, and where its reflection is.
SIGN = [[(989, 786), (1018, 632), (1022, 627), (1030, 625), (1078, 628), (1084, 635), (1108.5, 776), (1106, 780.5), (1092, 779.5), (1088, 774), (1084, 770), (1072.5, 768.5), (1069, 798), (1050, 797), (1047, 787), (1008, 782), (1005, 789.5), (992, 788.5)]]
SIGN_REFLECTION = [[(984, 782), (1112, 776), (1086, 900), (990, 900)]]


# ---- The motel room (Mike, 2026-12-26). Its lamps are out by day, and the window has a blind half down.

# The whole window inside its frame, blind and all: what's seen between the slats changes with the
# weather, so the blind goes with the view, and the mask keeps the weather off it.
ROOM_VIEW = (744, 122, 528, 326)
ROOM_GLASS = [[(745, 124), (1270.5, 124), (1270.5, 446.5), (745, 446.5)]]
# Below the blind, the two panes, less the cord that hangs into one.
ROOM_PANES = [[(746, 234), (997, 234), (997, 442), (746, 442)], [(1017, 234), (1270, 234), (1270, 442), (1017, 442)]]
ROOM_CORD = [[(1257, 228), (1269, 228), (1269, 250), (1257, 250)]]
ROOM_BLIND = [[(746, 128), (997, 128), (997, 221), (746, 221)], [(1017, 128), (1270, 128), (1270, 221), (1017, 221)]]
# The walkway's railing. The walkway's roofed, so all the weather is beyond it.
ROOM_RAIL = (406, 418)
# The open sky, down to the roofs, and the river, which only the snow is painted over.
ROOM_SKY = [
    [(746, 234), (997, 234), (997, 308), (985, 314), (968, 309), (962, 311), (935, 318), (934, 324), (858, 324), (856, 296), (834, 293), (830, 294), (806, 304), (804, 322), (793, 322), (791, 300), (775, 288), (746, 286)],
    [(1017, 234), (1224, 234), (1224, 312), (1204, 312), (1204, 282), (1191, 274), (1178, 282), (1178, 316), (1160, 322), (1086, 322), (1084, 300), (1073, 280), (1068, 270), (1063, 280), (1048, 300), (1046, 320), (1017, 320)],
    [(1254, 234), (1270, 234), (1270, 299), (1254, 299)], [(1222, 234), (1256, 234), (1256, 246), (1222, 246)],
]
ROOM_RIVER = [[(746, 376), (997, 376), (997, 402), (746, 402)], [(1017, 376), (1270, 376), (1270, 402), (1017, 402)]]
# As far as the light's picture can darken the room: past this it's the room that's darker.
MOST_DARKER = LIGHT_ZERO - 6


def aligned(paint):
    """Some of the room's paintings are a pixel wider, on the left."""
    w = min(p.shape[1] for p in paint.values())
    return {when: p[:, p.shape[1] - w:] for when, p in paint.items()}


def between_slats(view):
    """Where the sky shows through the blind: bluer than the wood, and lighter than the lines round it."""
    light = view.max(2)
    return np.clip((view[..., 2] - view[..., 0] + 4) / 10, 0, 1) * np.clip((light / np.percentile(light, 75) - 0.45) / 0.25, 0, 1)


def motel_room(check):
    place = "motel_room"
    paint = aligned(painted(place))
    h, w = paint[ROOM_FROM].shape[:2]
    size, part = (w, h), cut(ROOM_VIEW)
    glass = inside(ROOM_GLASS, size)
    clear = see_through(glass)
    solid = 1 - np.asarray(picture(glass).filter(ImageFilter.MaxFilter(5)), np.float32) / 255
    shrink = 2
    soften = lambda a: blurred(a * solid[..., None], 0.5 * shrink) / np.maximum(blurred(solid, 0.5 * shrink), 0.02)[..., None]

    # Lit lamps are further from unlit ones than the light's picture goes, so the room's painted that
    # much darker there, and the clear night has a light of its own to put it back.
    lights = {when: soften(paint[when] - paint[ROOM_FROM]) for when in WHEN}
    darker = np.maximum(-np.min(list(lights.values()), 0) - MOST_DARKER, 0)
    room = np.clip(paint[ROOM_FROM] - darker, 0, 255)
    save(f"{place}_room", np.dstack([room, (1 - clear) * 255]), "RGBA")

    sky, river = inside(ROOM_SKY, size, 1.2)[part], inside(ROOM_RIVER, size, 1)[part]
    blind, cord = inside(ROOM_BLIND, size)[part], inside(ROOM_CORD, size)[part]
    panes = inside(ROOM_PANES, size)[part] * (1 - cord)
    rows = np.arange(ROOM_VIEW[1], ROOM_VIEW[1] + ROOM_VIEW[3])
    for when in WHEN:
        light = soften(paint[when] - room)
        small = Image.fromarray(np.clip(np.round(light + LIGHT_ZERO), 0, 255).astype(np.uint8)).resize((w // shrink, h // shrink), Image.BOX)
        small.save(OUT / f"{place}_light_{when}.png")

        view = paint[when][part]
        if when in WEATHER:
            gaps = blind * between_slats(view)
            # The railing's darker than the river behind it, but for the snow on it.
            behind = blurred(view.max(2), 6)
            bars = np.clip((view.max(2) / behind - 0.62) / 0.2, 0, 1)
            bars[rows < ROOM_RAIL[0]] = 1
            bars[(rows >= ROOM_RAIL[0]) & (rows < ROOM_RAIL[1])] = 0
            shows = np.maximum(gaps, panes * bars)
            save(f"{place}_open_{when}", np.dstack([shows] * 3) * 255)
            view = without_streaks(view, sky * panes) if "rain" in when else without_flakes(view, np.maximum(sky, river) * panes)
        save(f"{place}_view_{when}", view)
        if check:
            lit = room + np.asarray(small.resize(size, Image.BILINEAR), np.float32) - LIGHT_ZERO
            a = clear[part][..., None]
            lit[part] = lit[part] * (1 - a) + view * a
            lit = np.clip(lit, 0, 255)
            Image.fromarray(lit.astype(np.uint8)).save(Path(check) / f"{place}_{when}.png")
            print(f"  {when}: {np.abs(lit - paint[when]).mean():.1f} off the painting")
            if when in WEATHER:
                Image.fromarray(np.vstack([paint[when][part], view, np.dstack([shows] * 3) * 255]).astype(np.uint8)).resize((ROOM_VIEW[2] * 2, ROOM_VIEW[3] * 6)).save(Path(check) / f"{place}_{when}_open.png")


# ---- Bridgehead's forecourt, outdoors.

POLE = [[(54, 0), (124, 0), (108, 560), (100, 800), (18, 800), (42, 420)], [(10, 136), (32, 136), (16, 590), (0, 590)]]
CANOPY = [[(246, 232), (678, 21), (1270, 146), (1270, 234), (921, 298), (735, 335), (600, 329), (247, 302)]]
PUMPS = [[(547, 298), (601, 298), (601, 640), (547, 640)], [(480, 425), (558, 425), (558, 625), (480, 625)], [(445, 550), (624, 550), (636, 645), (418, 645)],
         [(642, 538), (706, 538), (706, 664), (642, 664)], [(851, 200), (921, 200), (921, 690), (851, 690)], [(742, 395), (860, 395), (860, 670), (742, 670)], [(712, 650), (970, 650), (970, 700), (712, 700)]]
STORE_FRONT = [[(921, 290), (1270, 146), (1668, 22), (1668, 650), (921, 600)], [(1360, 70), (1412, 70), (1412, 130), (1360, 130)], [(1515, 14), (1568, 14), (1568, 80), (1515, 80)]]
# Everything the canopy covers, down to its shadow at noon.
DRY = [[(247, 302), (678, 146), (1270, 232), (1270, 625), (1000, 700), (800, 728), (420, 640), (440, 545), (480, 420), (547, 325)]]
GROUND = 580

# The open sky, clear of the wires, the lamp posts and the roofs.
OPEN_SKY = [[(120, 165), (300, 128), (340, 0), (1668, 0), (1668, 18), (1270, 138), (678, 14), (244, 224), (244, 262), (120, 224)], [(124, 0), (345, 0), (345, 130), (124, 170)],
            [(252, 306), (545, 330), (545, 385), (330, 312)], [(603, 334), (735, 340), (849, 315), (849, 392), (740, 392), (740, 425), (700, 435), (603, 400)]]
WIRES = [[(192, 0), (212, 0), (290, 42), (390, 92), (484, 116), (478, 129), (385, 101), (290, 59)], [(160, 0), (197, 0), (275, 54), (340, 91), (462, 131), (452, 143), (335, 105), (262, 65)],
         [(118, 143), (180, 111), (240, 63), (298, 0), (314, 0), (256, 63), (190, 119), (118, 157)], [(118, 155), (180, 133), (250, 87), (330, 0), (351, 0), (260, 93), (190, 139), (118, 169)],
         [(118, 16), (136, 0), (182, 0), (180, 18), (128, 98), (118, 98)]]

# The splashes painted on the wet ground, which the game draws landing: the middle of the rings, how far
# they reach across and down, and how tall the drop is.
SPLASHES = {
    "day_rain": [(343, 707, 26, 6, 14), (386, 786, 17, 6, 28), (432, 823, 27, 7, 32), (509, 859, 27, 10, 30), (562, 858, 17, 7, 22), (590, 889, 30, 8, 24), (689, 899, 14, 6, 22),
                 (624, 823, 22, 7, 0), (214, 883, 36, 8, 10), (1060, 826, 20, 8, 14), (1143, 813, 14, 5, 22), (1174, 813, 9, 4, 30), (1226, 815, 11, 5, 28), (1283, 869, 9, 4, 16),
                 (1313, 889, 17, 8, 14), (1440, 912, 32, 10, 18), (1507, 882, 20, 8, 18), (1561, 902, 34, 10, 16), (1614, 864, 18, 7, 16), (937, 909, 9, 4, 20)],
    "night_rain": [(377, 758, 11, 4, 20), (406, 787, 11, 4, 42), (417, 819, 16, 5, 14), (601, 848, 15, 5, 28), (824, 876, 20, 8, 38), (220, 888, 12, 5, 24), (1233, 823, 15, 5, 32),
                   (1259, 880, 17, 6, 24), (1216, 915, 30, 10, 46), (1543, 891, 22, 8, 20), (1639, 893, 18, 6, 60), (1416, 908, 12, 4, 26)],
}


def splashes(painted):
    """Round each painted splash: its rings, and the drop standing up from them."""
    outlines = []
    for x, y, across, down, tall in painted:
        round_it = np.linspace(0, 2 * np.pi, 24, endpoint=False)
        outlines.append([(x + (across + 3) * np.cos(a), y + (down + 3) * np.sin(a)) for a in round_it])
        outlines.append([(x - 6, y - tall - 3), (x + 6, y - tall - 3), (x + 6, y), (x - 6, y)])
    return outlines


def forecourt(check):
    place = "bridgehead_forecourt"
    paint = painted(place)
    h, w = paint[ROOM_FROM].shape[:2]
    size = (w, h)
    sky = inside(OPEN_SKY, size, 1.5) * (1 - inside(WIRES + CANOPY + STORE_FRONT, size, 1))
    for when in WHEN:
        # On a clear day there's nothing to move: that stays the plate.
        if when in ("day", "night"):
            continue
        if "rain" in when:
            view = without_streaks(paint[when], np.maximum(sky, inside(splashes(SPLASHES[when]), size, 1)))
        else:
            view = without_weather(paint[when], when, sky)
        save(f"{place}_view_{when}", view)
        if check:
            Image.fromarray(np.clip(view, 0, 255).astype(np.uint8)).save(Path(check) / f"{place}_{when}.png")

    down = np.repeat(np.arange(h, dtype=np.float32)[:, None], w, 1)
    pole, hidden = inside(POLE, size, 1), inside(CANOPY + PUMPS + STORE_FRONT, size, 1)
    far = (1 - hidden) * (1 - pole) * (1 - np.clip((down - GROUND + 20) / 60, 0, 1))
    middle = (1 - inside(DRY, size, 3)) * (1 - pole) * (1 - np.clip((down - 640) / 160, 0, 1))
    small = lambda a: np.asarray(picture(a).resize((w // 2, h // 2), Image.BOX), np.float32)
    # The nearest falls between you and the canopy too, but a lot of it there looks like a leak.
    near = 1 - 0.65 * inside(DRY, size, 3)
    wet = np.clip((down - 640) / 110, 0, 1) * (1 - inside(DRY + PUMPS + POLE, size, 2)) * (1 - inside(STORE_FRONT, size, 2))
    save(f"{place}_open", np.dstack([small(far), small(middle), small(near), small(wet)]), "RGBA")


# ---- The other places outdoors (Mike, 2026-12-25): one way of cutting them, and each one's outlines in tools/outdoors/.

OUTDOORS = ["motel_lot", "kasia_front", "lanes_front", "lanes_backlot", "flare_front", "pq_landing"]

# How far under cover the nearest of the weather still shows, as on the forecourt.
UNDER_COVER = 0.35


def outlines(place):
    """A place's outlines: tools/outdoors/<place>.py says what each is."""
    spec = importlib.util.spec_from_file_location(place, Path(__file__).resolve().parent / "outdoors" / f"{place}.py")
    spot = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(spot)
    return spot


def of(spot, name, when):
    """A place's outlines of one kind: what all its paintings share, and what only this one has (<NAME>_WHEN)."""
    return list(getattr(spot, name, [])) + list(getattr(spot, name + "_WHEN", {}).get(when, []))


def tinted(view, mask, colour, strength=0.6):
    return view + (np.array(colour, np.float32) - view) * (mask * strength)[..., None]


def outdoors(place):
    def make(check):
        spot = outlines(place)
        for when in WEATHER:
            paint = np.asarray(Image.open(painting(f"{place}_{when}")).convert("RGB"), np.float32)
            h, w = paint.shape[:2]
            size = (w, h)
            masts = inside(of(spot, "MASTS", when), size, 1)
            rain = "rain" in when
            flake = getattr(spot, "FLAKE", 9)
            flake = flake.get(when, 9) if isinstance(flake, dict) else flake
            lift = (lambda sky: without_streaks(paint, sky)) if rain else (lambda sky: without_flakes(paint, sky, flake))
            # The sky's outline runs over the trees: what's still busy with the weather out of it isn't sky.
            sky = inside(of(spot, "SKY", when), size, 1.5) * (1 - masts)
            if sky.max() > 0.5:
                sky = sky * calm(lift(sky), sky, getattr(spot, "CALM", {}).get(when, 1.8 if when == "night_rain" else 3))
            painted = inside(splashes(getattr(spot, "SPLASHES", {}).get(when, [])), size, 1)
            view = lift(np.maximum(sky, painted) if rain else sky)
            save(f"{place}_view_{when}", view)

            down = np.repeat(np.arange(h, dtype=np.float32)[:, None], w, 1)
            dry = inside(of(spot, "DRY", when), size, 3)
            # A tree in front has sky through it, and what's far off shows there.
            front = inside(of(spot, "FRONT", when), size, 1) * (1 - sky)
            far = np.maximum(sky, inside(of(spot, "BEYOND", when), size, 1.5) * (1 - masts) * (1 - front))
            far = far * (1 - np.clip((down - spot.FAR_ROW + 20) / 60, 0, 1))
            middle = (1 - dry) * (1 - front) * (1 - np.clip((down - spot.MIDDLE_ROW) / 160, 0, 1))
            near = 1 - (1 - UNDER_COVER) * dry
            wet = inside(of(spot, "GROUND", when), size, 2) * (1 - inside(of(spot, "DRY", when) + of(spot, "OFF_GROUND", when), size, 2)) * np.clip((down - spot.WET_ROW) / 110, 0, 1)
            small = lambda a: np.asarray(picture(a).resize((w // 2, h // 2), Image.BOX), np.float32)
            save(f"{place}_open_{when}", np.dstack([small(far), small(middle), small(near), small(wet)]), "RGBA")
            if check:
                Image.fromarray(np.clip(view, 0, 255).astype(np.uint8)).save(Path(check) / f"{place}_{when}.png")
                # Where each shows: the far weather red, the middle green, the wet ground blue, and what's dry dark.
                shown = tinted(tinted(tinted(tinted(paint, dry, (0, 0, 0), 0.7), middle, (0, 255, 0), 0.25), far, (255, 0, 0), 0.45), wet, (0, 80, 255), 0.55)
                Image.fromarray(np.clip(shown, 0, 255).astype(np.uint8)).save(Path(check) / f"{place}_{when}_open.jpg", quality=88)
                # What came out of the painting, strong enough to see.
                Image.fromarray(np.clip(128 + (paint - view) * 6, 0, 255).astype(np.uint8)).save(Path(check) / f"{place}_{when}_out.jpg", quality=88)
    return make


PLACES = {"motel_office": office, "motel_room": motel_room, "bridgehead_store": store, "bridgehead_forecourt": forecourt}
PLACES.update({place: outdoors(place) for place in OUTDOORS})


def main(arguments):
    check = None
    if "--check" in arguments:
        i = arguments.index("--check")
        check = arguments[i + 1]
        del arguments[i:i + 2]
    OUT.mkdir(parents=True, exist_ok=True)
    for place in arguments or PLACES:
        PLACES[place](check)
        print(f"{place}: {len(list(OUT.glob(place + '_*.png')))} pictures")


if __name__ == "__main__":
    main(sys.argv[1:])
