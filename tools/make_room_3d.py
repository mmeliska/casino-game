#!/usr/bin/env python3
"""Turns the paintings of Kasia's bar into a 3D room to look round (an experiment, Mike, 2026-12-22).

All her bar's plates are the same room painted from the same spot, so what a chair hides in one shows
in another. This works the empty room out from all of them, then for each writes, to Resources/Rooms/:
  <plate>_behind.png   what's behind the furniture and the people
  <plate>_layers.png   what stands in front of the room: red, the near things (the stools and who's on
                       them, the front table); green, the middle (the bar, the other tables); blue and
                       alpha, where the room and the middle take their colour from <plate>_behind
  <plate>_shape.bytes  how near each point of the room, the middle and the near things is

The outlines are read off the paintings, in pixels of 1672 by 941. A redrawn plate, or another room,
needs its own. RoomSkin.cs reads the files; write_shape() has the format.

    python3 tools/make_room_3d.py [--check folder]   (--check also writes pictures to look at)
"""
import struct
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageOps

ROOT = Path(__file__).resolve().parent.parent
PLATES = ROOT / "game/Assets/Resources/Plates"
OUT = ROOT / "game/Assets/Resources/Rooms"
W, H = 1672, 941

# Everything's nearness is 1 at the back wall, 2 half as far off, and so on. Where the lines of the
# room run to, and where the back wall meets the floor, the ceiling and the side walls.
VANISH = (830, 370)
FLOOR, CEILING, LEFT, RIGHT = 475, 180, 448, 1322

# The room as shapes on the grid the meshes are cut from: a point every STEP pixels, and past the edges.
STEP, MARGIN = 8, 48


def pts(text):
    return [tuple(float(v) for v in p.split(",")) for p in text.split()]


BAR = pts("0,625 50,602 52,527 90,527 92,518 108,473 235,458 240,456 325,450 345,485 358,494 400,480 400,432 428,427 462,432 "
          "463,455 480,450 482,419 500,418 505,427 526,427 528,440 551,433 551,405 555,390 570,390 576,429 648,428 648,446 636,456 "
          "636,490 540,587 450,682 245,900 205,941 0,941")
# The bar's far end is a little nearer in three of them.
SHORT_BAR = BAR[:16] + pts("480,450 482,425 502,425 524,434 524,450 604,449 604,466 590,480 590,535") + BAR[-5:]

# What stands on the bar: outline, nearness.
ON_BAR = [(pts("92,520 108,473 235,458 262,500 325,600 240,625 100,612"), 4.2), (pts("240,456 325,450 400,555 340,578 290,562"), 3.5),
          (pts("48,525 104,525 104,630 48,630"), 4.7), (pts("104,550 168,550 168,638 104,638"), 4.8), (pts("398,425 464,425 464,492 398,492"), 2.15)]

# The stools' seats: middle, top, half the width, bottom.
SEATS = [(385, 825, 141, 960), (497, 700, 97, 802), (552, 635, 77, 706), (592, 586, 63, 646), (618, 550, 53, 600),
         (640, 522, 45, 554), (658, 500, 39, 530), (674, 485, 34, 510), (685, 469, 31, 494)]

# Tables with whoever's at them: a loose outline round each (what's really there is what differs from
# the empty room inside it), its nearness, and whether it's one of the near things.
T1 = "828,556 895,552 905,590 1000,590 1012,541 1183,541 1188,575 1230,600 1235,588 1318,568 1322,935 826,935"
T2 = "800,437 1140,437 1140,640 800,640"
T2_FULL = "798,470 825,440 838,380 935,375 942,438 985,438 1000,420 1025,383 1080,383 1112,410 1122,465 1150,470 1150,640 798,640"
T3 = "1212,432 1442,432 1442,597 1212,597"
T4 = "1424,485 1672,485 1672,775 1424,775"
NEAR = {"T1": (4.55, True), "T2": (2.0, False), "T3": (1.85, False), "T4": (3.2, False)}

# Each plate: its tables, whoever's at the bar (loose outlines), and its own bar and seats where they differ.
SCENES = {
    "kasia_bar_night": dict(T1=T1, T2=T2, T3=T3, T4=T4),
    "kasia_bar_day_2": dict(T1=T1, T2=T2, T3=T3, T4=T4),
    "kasia_bar_day": dict(
        T1="826,556 850,548 868,480 905,468 988,468 1002,538 1012,543 1120,533 1140,538 1150,480 1165,463 1238,463 1248,520 1300,570 1336,575 1336,935 826,935",
        T2=T2_FULL, T3="1212,432 1345,432 1388,376 1442,376 1458,480 1458,597 1212,597", T4=T4,
        people=["498,362 602,362 612,438 668,498 668,592 528,592 540,500 505,440"]),
    "kasia_bar_night_2": dict(
        T1="826,556 895,552 905,590 1000,590 1012,541 1062,541 1064,490 1090,433 1158,433 1192,520 1232,540 1240,585 1318,568 1322,935 826,935",
        T2=T2, T3=T3, T4=T4, people=["478,480 520,420 514,362 592,362 602,402 670,480 670,592 510,606 540,510 484,497"]),
    "kasia_bar_night_3": dict(
        T1="823,620 858,560 893,488 982,488 1002,588 1095,578 1150,500 1163,478 1252,478 1264,530 1312,620 1347,632 1347,937 823,937",
        T2="798,445 1158,445 1158,640 798,640", T3="1203,433 1427,433 1427,597 1203,597",
        T4="1393,500 1428,403 1502,403 1532,480 1560,480 1563,403 1672,403 1672,775 1418,775 1393,720",
        people=["246,535 322,520 322,460 338,418 432,414 448,490 522,580 558,700 558,775 400,838 276,838 276,720 330,690 246,655",
                "563,455 608,390 662,390 668,425 702,450 707,552 585,574 563,480"],
        bar=SHORT_BAR, seats=[(387, 830, 141, 960), (480, 772, 77, 850), (585, 662, 62, 722), (602, 600, 54, 652), (623, 565, 47, 606), (647, 546, 43, 575)] + SEATS[6:]),
    "kasia_bar_night_weekend": dict(
        T1="818,600 858,540 898,488 962,488 982,548 1020,478 1080,466 1112,520 1140,500 1163,488 1232,488 1240,482 1292,482 1348,590 1372,593 1372,937 818,937",
        T2=T2_FULL, T3="1213,445 1233,383 1290,383 1300,372 1342,372 1348,440 1370,378 1422,378 1460,420 1460,597 1213,597",
        T4="1423,520 1448,450 1478,423 1542,423 1562,490 1590,418 1672,413 1672,775 1423,775",
        people=["370,600 372,470 420,460 418,398 505,398 510,386 560,390 566,376 612,376 652,376 703,440 703,530 682,584 642,604 572,684 500,708 370,708"]),
    "kasia_bar_night_weekend_2": dict(
        T1="818,610 862,560 912,493 976,493 985,468 1042,468 1072,518 1130,472 1192,472 1206,498 1230,478 1272,478 1302,518 1348,608 1382,618 1382,941 818,941",
        T2=T2_FULL, T3="1168,450 1198,430 1228,380 1272,380 1290,382 1347,382 1362,392 1402,392 1433,460 1443,597 1193,597 1168,480",
        T4="1393,520 1428,450 1453,412 1532,412 1562,480 1588,417 1672,417 1672,775 1393,775",
        people=["428,560 452,428 498,428 498,382 582,382 592,440 620,382 682,382 700,398 730,384 758,480 753,522 702,532 662,612 612,668 500,692 448,684 458,570"],
        bar=SHORT_BAR, seats=[(419, 795, 110, 930), (500, 707, 89, 796), (553, 660, 79, 722), (640, 614, 36, 650), (655, 578, 36, 610), (678, 550, 33, 580), (686, 530, 36, 556), (715, 514, 26, 540)]),
    "kasia_bar_night_closed": dict(
        T1="844,482 962,482 985,500 1090,476 1252,470 1252,875 844,875", T2="885,398 1097,398 1097,585 885,585",
        T3="1236,386 1418,386 1418,597 1236,597", T4="1424,420 1672,420 1672,762 1424,762", bar=SHORT_BAR),
}

# The light that moves: middle, reach, and 0 for a candle, 1 for a television.
LIGHTS = [(135, 595, 95, 0), (512, 445, 60, 0), (985, 466, 70, 0), (1070, 588, 105, 0), (693, 371, 60, 0), (959, 372, 60, 0), (1183, 372, 60, 0),
          (1328, 447, 60, 0), (1602, 515, 95, 0), (235, 215, 190, 1)]


def polygon(outline, soft=0.0):
    big = Image.new("L", (W * 2, H * 2))
    ImageDraw.Draw(big).polygon([(x * 2, y * 2) for x, y in outline], fill=255)
    small = big.resize((W, H), Image.BOX)
    return np.asarray(small.filter(ImageFilter.GaussianBlur(soft)) if soft else small, np.float32) / 255


def ellipse(cx, cy, rx, ry):
    y, x = np.mgrid[0:H, 0:W]
    return ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 <= 1


def filtered(mask, *filters):
    picture = Image.fromarray((np.clip(mask, 0, 1) * 255).astype(np.uint8))
    for f in filters:
        picture = picture.filter(f)
    return np.asarray(picture, np.float32) / 255


def filled(mask):
    """The mask with its holes filled: whatever the outside can't reach."""
    small = Image.fromarray((mask * 255).astype(np.uint8)).resize((W // 2, H // 2), Image.BOX).point(lambda v: 255 if v > 127 else 0)
    small = ImageOps.expand(small, 2, 0)
    ImageDraw.floodfill(small, (0, 0), 128)
    holes = small.crop((2, 2, W // 2 + 2, H // 2 + 2)).point(lambda v: 255 if v == 0 else 0).resize((W, H), Image.NEAREST)
    return mask | (np.asarray(holes.filter(ImageFilter.MaxFilter(3))) > 0)


def blur(a, radius):
    """A box blur three times over, near enough a Gaussian and quick on a whole plate."""
    r = max(1, int(round(radius)))
    for axis in (0, 1) * 3:
        pad = [(0, 0), (0, 0)]
        pad[axis] = (r + 1, r)
        c = np.cumsum(np.pad(a, pad, "edge"), axis, dtype=np.float64)
        n = a.shape[axis]
        a = ((np.take(c, range(2 * r + 1, 2 * r + 1 + n), axis) - np.take(c, range(n), axis)) / (2 * r + 1)).astype(np.float32)
    return a


def spread(values, known):
    """Fills what isn't known from what's round it: averages down to one point, then back up through the gaps."""
    values = values.reshape(H, W, -1).astype(np.float32)
    n = values.shape[2]
    levels = [(values * known[..., None], known.astype(np.float32))]
    while max(levels[-1][1].shape) > 1:
        c, k = levels[-1]
        h, w = (k.shape[0] + 1) // 2 * 2, (k.shape[1] + 1) // 2 * 2
        c = np.pad(c, ((0, h - c.shape[0]), (0, w - c.shape[1]), (0, 0))).reshape(h // 2, 2, w // 2, 2, n).sum((1, 3))
        k = np.pad(k, ((0, h - k.shape[0]), (0, w - k.shape[1]))).reshape(h // 2, 2, w // 2, 2).sum((1, 3))
        over = np.maximum(k, 1)
        levels.append((c / over[..., None], k / over))
    out = levels[-1][0] / np.maximum(levels[-1][1], 1e-6)[..., None]
    for c, k in reversed(levels[:-1]):
        up = np.dstack([np.asarray(Image.fromarray(out[..., i]).resize((k.shape[1], k.shape[0]), Image.BILINEAR)) for i in range(n)])
        out = c + up * (1 - np.clip(k, 0, 1))[..., None]
    return out


Y, X = np.mgrid[0:H, 0:W].astype(np.float32)
FLOOR_NEAR = (Y - VANISH[1]) / (FLOOR - VANISH[1])


def bare_floor(picture):
    """Where a plate shows the floor itself: grey, a little warm (jeans aren't), neither lit nor black."""
    light = picture.mean(2)
    return (np.ptp(picture, axis=2) < 26) & (light > 34) & (light < 92) & (picture[..., 0] > picture[..., 2] + 4) & (Y > 490)


def room_nearness(x, y):
    """The box of the room: whichever of its planes is nearest along each line of sight."""
    vx, vy = VANISH
    planes = [np.ones_like(x), (y - vy) / (FLOOR - vy), (vy - y) / (vy - CEILING), (vx - x) / (vx - LEFT), (x - vx) / (RIGHT - vx)]
    return np.maximum.reduce(planes)


def bar_nearness():
    # Its edge runs from the far end to the near corner; its front goes straight down from that.
    far, near = (648, 430), (160, 745)
    edge = np.clip(near[1] + (X - near[0]) * (far[1] - near[1]) / (far[0] - near[0]), far[1], near[1])
    d = np.clip((np.minimum(Y, edge) - VANISH[1]) / 60 * 1.1, 1.1, 6.9)
    for outline, near_to in ON_BAR:
        d = np.where(polygon(outline) > 0.5, near_to, d)
    return d


def grid(values):
    """The points the meshes are made of; past the painting's edges, the edge's own."""
    xs = np.clip(np.arange(-MARGIN, W + MARGIN + 1, STEP), 0, W - 1)
    ys = np.clip(np.arange(-MARGIN, H + MARGIN + STEP, STEP), 0, H - 1)
    return values[np.ix_(ys, xs)]


def write_shape(path, room, middle, near):
    """The vanishing point, step, margin, columns, rows and lights, then three grids of nearness in 4096ths,
    0 where there's nothing."""
    grids = [grid(room), grid(middle), grid(near)]
    rows, columns = grids[0].shape
    out = bytearray(struct.pack("<6f2i", W, H, *VANISH, STEP, MARGIN, columns, rows))
    out += struct.pack("<i", len(LIGHTS))
    for light in LIGHTS:
        out += struct.pack("<4f", *light)
    for g in grids:
        out += np.clip(np.round(g * 4096), 0, 65535).astype("<u2").tobytes()
    path.write_bytes(out)


def main(check):
    paint = {n: np.asarray(Image.open(PLATES / f"{n}.png").convert("RGB").resize((W, H), Image.LANCZOS), np.float32) for n in SCENES}
    loose, bars = {}, {}
    for name, scene in SCENES.items():
        zones = [(polygon(pts(scene[t])) > 0.5, t) for t in ("T3", "T4", "T2", "T1")]
        people = [polygon(pts(p)) > 0.5 for p in scene.get("people", [])]
        loose[name] = zones, people
        bars[name] = polygon(scene.get("bar", BAR)) > 0.5

    # Floor right of the line where the bar's front meets it, where the stools stand.
    stool_floor = (Y > 468) & (X < 745) & (X > 636 - (Y - 485) * 0.943)

    # The empty room. Each plate's brought to the first one's colours, by what they all show.
    base = paint["kasia_bar_night"]
    clear = np.ones((H, W), bool)
    for name in SCENES:
        for zone in [z for z, _ in loose[name][0]] + loose[name][1] + [bars[name], stool_floor]:
            clear &= ~zone
    clear &= (Y < 300) | (Y > 480)
    tone = {}
    for name, picture in paint.items():
        tone[name] = np.array([np.polyfit(picture[clear][::7, i], base[clear][::7, i], 1) for i in range(3)])
    level = {n: p * tone[n][:, 0] + tone[n][:, 1] for n, p in paint.items()}

    seen, ok = [], []
    for name, picture in level.items():
        shows = ~bars[name] & ~stool_floor
        for zone in [z for z, _ in loose[name][0]] + loose[name][1]:
            shows &= ~zone
        # Between the legs of the chairs it's still floor.
        floor = filtered(bare_floor(picture), ImageFilter.MinFilter(9)) > 0.5
        in_people = np.zeros((H, W), bool)
        for zone in loose[name][1]:
            in_people |= zone
        seen.append(picture)
        ok.append(shows | (floor & ~bars[name] & ~in_people))
    stack, valid = np.stack(seen), np.stack(ok)
    # Faces in the booths come and go; the plain room is what most of them agree on.
    empty = np.nanmedian(np.where(valid[..., None], stack, np.nan), axis=0) if valid.any() else base
    known = valid.any(0)
    empty = np.nan_to_num(empty)
    # The step up to the booths runs straight across, so behind the tables it's what's either side.
    for row in range(425, 492):
        at = np.flatnonzero(known[row, 640:1330]) + 640
        gap = np.flatnonzero(~known[row, 700:1240]) + 700
        if len(at):
            empty[row, gap] = np.stack([np.interp(gap, at, empty[row, at, i]) for i in range(3)], 1)
            known[row, gap] = True
    room = spread(empty, known)

    # The bar with nobody at it and no stools in front.
    seats = np.zeros((H, W), bool)
    for cx, top, half, bottom in SEATS:
        lid = half * 0.27
        seats |= ellipse(cx, top + lid, half, lid + 2) | ((abs(X - cx) < half) & (Y > top + lid) & (Y < bottom)) & ~ellipse(cx, bottom + 60, half * 3, 40)
    bare = polygon(BAR) > 0.5
    bar = spread(base, bare & (filtered(seats, ImageFilter.MaxFilter(13)) < 0.5) & (X < 640 - (Y - 485) * 0.99))

    # What each plate shows with nobody near in the way. The tables further back are much the same from
    # plate to plate, so another plate says what's behind this one's front table and whose edge is whose.
    gaps_closed = lambda mask, size: filtered(mask, ImageFilter.MedianFilter(5), ImageFilter.MaxFilter(size), ImageFilter.MinFilter(size), ImageFilter.MedianFilter(5)) > 0.5
    open_to, back_tables = {}, {}
    for name in SCENES:
        zones, people = loose[name]
        back_tables[name] = next(z for z, t in zones if t == "T2") & gaps_closed(np.abs(level[name] - room).max(2) > 24, 7)
        nearby = stool_floor | (filtered(seats, ImageFilter.MaxFilter(5)) > 0.5)
        for zone in [z for z, t in zones if NEAR[t][1]] + people:
            nearby = nearby | zone
        open_to[name] = ~nearby

    bar_near = bar_nearness()
    OUT.mkdir(parents=True, exist_ok=True)
    for name, scene in SCENES.items():
        picture, zones, people, on_bar = level[name], *loose[name], bars[name]
        plain = np.where(on_bar[..., None], bar, room)
        differs = np.abs(picture - plain).max(2)
        # A crowd's clothes have more of the room's own colours in them, so more gaps to close, and a
        # grey top isn't floor.
        crowd = len(people) > 0 or "weekend" in name
        floor = bare_floor(picture) & ((Y > 720) | (X < 745)) if crowd else bare_floor(picture)
        differs = (differs > 24) & ~(filtered(floor, ImageFilter.MinFilter(5)) > 0.5)
        close = 19 if crowd else 7
        there = gaps_closed(differs, close)

        # The other plates, the likest behind the front table first.
        others = [n for n in SCENES if n != name]
        unlike = {}
        for n in others:
            both = open_to[n] & open_to[name] & (polygon(pts(T2_FULL)) > 0.5)
            unlike[n] = np.abs(picture - level[n]).max(2)[both].mean()
        others.sort(key=unlike.get)
        near_differs = differs.copy()
        for n in others:
            alike = filtered(np.abs(picture - level[n]).max(2) < 20, ImageFilter.MedianFilter(5)) > 0.5
            near_differs &= ~(alike & open_to[n])
        near_there = gaps_closed(near_differs, 13 if crowd else 7)
        if crowd:
            # Only down to the seats: between the legs it's floor.
            near_there |= filled(near_there) & (Y < 740)

        front, middle = np.zeros((H, W), bool), on_bar.copy()
        front_near, middle_near = np.full((H, W), 4.5, np.float32), np.where(on_bar, bar_near, 2)
        for zone, table in zones:
            nearness, near = NEAR[table]
            stands = np.maximum(nearness, FLOOR_NEAR)
            here = zone & near_there if near else zone & there & ~on_bar
            (front if near else middle)[here] = True
            if near:
                middle &= ~here
                front_near = np.where(zone, stands, front_near)
            else:
                middle_near = np.where(zone & ~on_bar, stands, middle_near)
        # Whoever's at the bar, then the stools, the near ones last.
        for zone in people:
            front |= zone & near_there
            front_near = np.where(zone, np.interp(X, [330, 420, 520, 590, 640, 700], [5.6, 5.2, 4.6, 3.5, 2.8, 2.1]), front_near)
        legs = stool_floor & there
        front |= legs
        front_near = np.where(stool_floor & ~np.any([z for z in people] or [np.zeros((H, W), bool)], axis=0), np.clip(FLOOR_NEAR + 0.4, 1.5, 5.6), front_near)
        for cx, top, half, bottom in sorted(scene.get("seats", SEATS), key=lambda s: s[2]):
            lid = half * 0.27
            seat = ellipse(cx, top + lid, half, lid + 1) | ((abs(X - cx) < half - 1) & (Y > top + lid) & (Y < bottom - lid)) | ellipse(cx, bottom - lid, half - 1, lid)
            taken = np.zeros((H, W), bool)
            for zone in people:
                taken |= zone & near_there
            seat &= ~(taken & (Y < top + lid * 2)) | (half > 130)
            front |= seat
            front_near = np.where(seat, min(half * 0.0625, 6.6), front_near)
        middle &= ~front

        # The table behind the front one carries on behind it, as the likest plate has it.
        beyond, known_beyond = room.copy(), np.zeros((H, W), bool)
        back_table = next(z for z, t in zones if t == "T2") & front & ~on_bar
        for n in others:
            shown = back_table & open_to[n] & ~known_beyond
            stands = shown & back_tables[n]
            beyond[stands] = level[n][stands]
            middle |= stands
            known_beyond |= shown

        smooth = ImageFilter.GaussianBlur(0.8)
        f, m = filtered(front, smooth), filtered(middle | (front & on_bar), smooth)
        middle_only = middle & ~front
        wide = ImageFilter.MaxFilter(7)
        hide_room, hide_middle = filtered(front | middle_only, wide, smooth), filtered(front, wide, smooth)
        layers = np.dstack([f, m, hide_room, hide_middle])

        behind = np.where((on_bar & (hide_middle > 0.01))[..., None], bar, beyond)
        behind = (behind - tone[name][:, 1]) / tone[name][:, 0]
        behind = np.clip(behind, 0, 255).astype(np.uint8)
        Image.fromarray(behind).resize((W // 2, H // 2), Image.LANCZOS).save(OUT / f"{name}_behind.png")
        Image.fromarray(np.round(layers * 255).astype(np.uint8), "RGBA").save(OUT / f"{name}_layers.png")

        # Past its own edges each layer keeps going at the nearness it had, so its edges don't lean.
        # Well clear of it there's no mesh at all: 0.
        def out_from(nearness, mask):
            nearby = filtered(mask, ImageFilter.MaxFilter(35)) > 0.5
            return blur(spread(nearness, mask.astype(np.float32))[..., 0], 5) * nearby
        room_near = room_nearness(X, Y)
        room_near = room_near + 0.12 * polygon(pts("590,325 1325,325 1325,470 590,470"), 6)
        write_shape(OUT / f"{name}_shape.bytes", blur(room_near, 4), out_from(middle_near, middle | (front & on_bar)), out_from(front_near, front))
        print(f"{name}: behind, layers and shape")

        if check:
            sheet = Image.new("RGB", (W, H * 2 // 2 * 2))
            cut = lambda a, back: Image.fromarray(np.clip(paint[name] * a[..., None] + np.array(back) * (1 - a[..., None]), 0, 255).astype(np.uint8)).resize((W // 2, H // 2))
            sheet.paste(cut(f, (0, 160, 190)), (0, 0))
            sheet.paste(cut(filtered(middle, smooth), (0, 160, 190)), (W // 2, 0))
            sheet.paste(Image.fromarray(behind).resize((W // 2, H // 2)), (0, H // 2))
            near_to = np.where(front, front_near, np.where(middle, middle_near, room_near))
            sheet.paste(Image.fromarray(np.clip(near_to * 36, 0, 255).astype(np.uint8)).resize((W // 2, H // 2)), (W // 2, H // 2))
            sheet.crop((0, 0, W, H)).save(Path(check) / f"room_{name}.png")


if __name__ == "__main__":
    main(sys.argv[sys.argv.index("--check") + 1] if "--check" in sys.argv else None)
