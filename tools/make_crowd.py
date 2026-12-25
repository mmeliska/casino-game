#!/usr/bin/env python3
"""Takes Kasia's bar apart into one empty room and the crowd in pieces (Mike, 2026-12-24).

Her bar's paintings (Images/Locations/kasias_tap/inside_*.png) are all the same room from the same
spot, so whoever's in one can be cut out by what differs from the room with nobody there. Writes to
game/Assets/Resources/Rooms/, for RoomCrowd.cs:
  kasia_bar_room.png            the room, nobody in it, chairs down
  kasia_bar_<spot>_<who>.png    one group where they sit, see-through round them
  kasia_bar_crowd.json          where each piece goes on the picture, back to front, and who's in each painting

The outlines are read off the paintings, in pixels of 1672 by 941: a redrawn one needs its own.

    python3 tools/make_crowd.py [--check folder]   (--check also writes pictures to look at)
"""
import json
import random
import sys
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageOps

ROOT = Path(__file__).resolve().parent.parent
PAINTINGS = ROOT / "Images/Locations/kasias_tap"
OUT = ROOT / "game/Assets/Resources/Rooms"
W, H = 1672, 941
NAMES = ["1", "2", "3", "4", "5", "6", "closed"]
# The room's from the one with the fewest people in it.
ROOM_FROM = "2"


def pts(text):
    return [tuple(float(v) for v in p.split(",")) for p in text.split()]


# ---- Where people sit, back to front. Loose outlines round everything a spot can hold with its own
# chairs; what's really cut is what differs from the empty room inside them.

SPOTS = ["left_booth", "middle_booth", "right_booth", "corner", "middle", "wall", "bar", "front"]
BOOTHS = {"left_booth": "592,322 836,322 836,482 592,482", "middle_booth": "836,322 1088,322 1088,482 836,482", "right_booth": "1088,322 1330,322 1330,482 1088,482"}
# Two paintings have people at the restroom door behind whoever's at the bar, who can't do without them.
DOOR = "440,280 600,280 600,430 440,430"
# Hers in painting 6 goes on past the doorway: her back, close beside the woman in the booth.
DOOR_6 = DOOR + "|590,316 622,318 633,328 632,346 624,354 629,372 629,412 626,440 620,470 590,470"
STOOLS = "636,466 745,466 780,560 740,800 700,941 185,941 215,850 320,765 400,700"
BAR_END = "480,400 646,400 650,422 660,432 660,500 600,600 480,600"

FRONT, MIDDLE = "828,556 895,552 905,590 1000,590 1012,541 1183,541 1188,575 1230,600 1235,588 1318,568 1322,935 826,935", "800,437 1140,437 1140,640 800,640"
MIDDLE_FULL = "798,470 825,440 838,380 935,375 942,438 985,438 1000,420 1025,383 1080,383 1112,410 1122,465 1150,470 1150,640 798,640"
CORNER, WALL = "1212,432 1442,432 1442,597 1212,597", "1424,514 1462,492 1672,485 1672,775 1424,775"
TABLES = {
    "1": dict(front="826,556 850,548 868,480 905,468 988,468 1002,538 1012,543 1120,533 1140,538 1150,480 1165,463 1238,463 1248,520 1300,570 1336,575 1336,935 826,935",
              middle=MIDDLE_FULL, corner="1212,432 1345,432 1388,376 1442,376 1458,480 1458,597 1212,597", bar="498,362 602,362 612,438 668,498 668,592 528,592 540,500 505,440"),
    "2": {},
    "3": dict(front="826,556 895,552 905,590 1000,590 1012,541 1062,541 1064,490 1090,433 1158,433 1192,520 1232,540 1240,585 1318,568 1322,935 826,935",
              bar="478,480 520,420 514,362 592,362 602,402 670,480 670,592 510,606 540,510 484,497"),
    "4": dict(front="823,620 858,560 893,488 982,488 1002,588 1095,578 1150,500 1163,478 1252,478 1264,530 1312,620 1347,632 1347,937 823,937",
              wall="1393,500 1428,403 1502,403 1532,480 1560,480 1563,403 1672,403 1672,775 1418,775 1393,720",
              bar="246,535 322,520 322,460 338,418 432,414 448,490 522,580 558,700 558,775 400,838 276,838 276,720 330,690 246,655|572,470 581,469 612,402 620,399 641,400 645,416 655,434 664,441 676,447 686,460 691,480 694,545 585,570 570,480"),
    "5": dict(front="818,600 858,540 898,488 962,488 982,548 1020,478 1080,466 1112,520 1140,500 1163,488 1232,488 1240,482 1292,482 1348,590 1372,593 1372,937 818,937",
              middle=MIDDLE_FULL, corner="1213,445 1233,383 1290,383 1300,372 1342,372 1348,440 1370,378 1422,378 1460,420 1460,597 1213,597",
              wall="1423,520 1462,502 1462,440 1478,423 1542,423 1562,490 1590,418 1672,413 1672,775 1423,775",
              bar="370,600 372,470 420,460 418,398 505,398 510,386 560,390 566,376 608,380 616,388 630,384 641,384 648,389 653,400 657,420 668,440 677,462 703,480 703,530 682,584 642,604 572,684 500,708 370,708"),
    "6": dict(front="818,610 862,560 912,493 976,493 985,468 1042,468 1072,518 1130,472 1192,472 1206,498 1230,480 1262,480 1272,505 1274,522 1316,534 1342,608 1382,618 1382,941 818,941",
              middle=MIDDLE_FULL, corner="1168,450 1198,430 1228,380 1272,380 1290,382 1347,382 1362,392 1402,392 1433,460 1443,597 1193,597 1168,480",
              wall="1393,520 1428,450 1453,412 1532,412 1562,480 1588,417 1672,417 1672,775 1393,775",
              bar="428,560 452,428 498,428 498,382 582,382 592,440 628,422 633,399 642,393 651,396 659,411 671,431 684,444 693,426 693,410 698,398 706,394 714,395 718,404 719,420 731,431 742,452 753,480 750,522 702,532 662,612 612,668 500,692 448,684 458,570"),
    "closed": dict(front="844,482 962,482 985,500 1090,476 1252,470 1252,875 844,875", middle="885,398 1097,398 1097,585 885,585",
                   corner="1236,386 1418,386 1418,597 1236,597", wall="1424,420 1672,420 1672,762 1424,762"),
}
PLAIN = dict(front=FRONT, middle=MIDDLE, corner=CORNER, wall=WALL)

# Who's cut out of which painting: what's left out is either empty there or the same people as another.
# The two men at the middle table are in three of them, each time with someone else in front.
GROUPS = {
    "1": ["left_booth", "middle_booth", "corner", "bar", "front"],
    "2": ["left_booth", "right_booth"],
    "3": ["left_booth", "bar", "front"],
    "4": ["left_booth", "middle_booth", "right_booth", "wall", "bar", "front"],
    "5": ["left_booth", "middle_booth", "right_booth", "corner", "middle", "wall", "bar", "front"],
    "6": ["left_booth", "middle_booth", "right_booth", "corner", "wall", "bar", "front"],
    "closed": ["corner", "middle", "wall", "front"],
}
SAME_MIDDLE = ["5", "1", "6"]
# Traced round their heads and shoulders, since there are people in the booth right behind.
THE_MEN = ("806,640 804,473 832,470 838,440 846,430 862,425 872,420 872,412 868,408 875,403 877,393 884,385 893,382 905,385 911,392 914,397 926,398 925,402 915,405 "
           "912,410 918,418 913,424 912,432 903,433 910,441 922,436 938,437 941,444 943,440 954,440 960,450 960,464 973,464 974,453 994,453 992,442 1002,445 1011,450 "
           "1012,439 1018,443 1022,461 1029,461 1034,448 1044,440 1042,437 1034,434 1032,420 1029,414 1033,400 1037,392 1050,387 1062,388 1071,397 1073,408 1082,410 "
           "1091,419 1100,429 1107,445 1114,462 1119,470 1135,469 1149,475 1152,490 1152,640")
# Some are cut off by whoever's in front of them in their painting, or have them in the gaps, so they
# only go with one of these.
NEEDS = {
    "middle_booth_1": ["middle_5"], "middle_booth_5": ["middle_5"], "middle_booth_6": ["middle_5"],
    # With nobody in front of them the two men's near chair would show where the front table cut it off.
    "middle_5": ["front_1", "front_4", "front_5", "front_6"],
    "front_1": ["middle_5"], "front_5": ["middle_5"], "front_6": ["middle_5"],
    # And at the bar end of the left booth: who's in it has no legs without someone in front, or a bit of the bar.
    "left_booth_1": ["bar_1", "bar_3", "bar_4", "bar_5", "bar_6"], "left_booth_4": ["bar_4", "bar_5", "bar_6"], "left_booth_5": ["bar_5"], "left_booth_6": ["bar_6"],
    "right_booth_5": ["corner_5"], "corner_5": ["right_booth_5"], "corner_6": ["right_booth_6"], "right_booth_6": ["corner_6"],
}
# The seven paintings again, as pieces. A digit is the painting it's from.
CROWDS = {n: [f"{s}_{n}" for s in SPOTS if s in GROUPS[n]] for n in NAMES}
for n in ("1", "3"):
    CROWDS[n].append("right_booth_2")
for n in ("1", "6"):
    CROWDS[n].append("middle_5")


def allowed(who):
    """A crowd without the pieces that are missing whoever they go with."""
    while True:
        left = [p for p in who if p not in NEEDS or set(NEEDS[p]) & set(who)]
        if left == who:
            return who
        who = left


# ---- Pictures

def polygon(outline, soft=0.0):
    out = Image.new("L", (W * 2, H * 2))
    for part in outline.split("|"):
        ImageDraw.Draw(out).polygon([(x * 2, y * 2) for x, y in pts(part)], fill=255)
    small = out.resize((W, H), Image.BOX)
    return np.asarray(small.filter(ImageFilter.GaussianBlur(soft)) if soft else small, np.float32) / 255


def filtered(mask, *filters):
    picture = Image.fromarray((np.clip(mask, 0, 1) * 255).astype(np.uint8))
    for f in filters:
        # A wide square is the same as small ones one after another, and those are much quicker.
        wide = f.size if isinstance(f, (ImageFilter.MaxFilter, ImageFilter.MinFilter)) else 0
        while wide > 5:
            picture = picture.filter(type(f)(5))
            wide -= 4
        picture = picture.filter(type(f)(wide) if wide else f)
    return np.asarray(picture, np.float32) / 255


def softened(picture, radius=1.2):
    return np.asarray(Image.fromarray(np.clip(picture, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(radius)), np.float32)


def filled(mask):
    """The mask with its holes filled: whatever the outside can't reach."""
    small = ImageOps.expand(Image.fromarray((mask * 255).astype(np.uint8)).resize((W // 2, H // 2), Image.BOX).point(lambda v: 255 if v > 127 else 0), 2, 0)
    ImageDraw.floodfill(small, (0, 0), 128)
    holes = small.crop((2, 2, W // 2 + 2, H // 2 + 2)).point(lambda v: 255 if v == 0 else 0).resize((W, H), Image.NEAREST)
    return mask | (np.asarray(holes.filter(ImageFilter.MaxFilter(3))) > 0)


def whole(mask):
    """The mask without its specks: only what a good-sized middle is left of when it's worn down, grown back."""
    seeds = filtered(mask, ImageFilter.MinFilter(11)) > 0.5
    for _ in range(12):
        seeds = (filtered(seeds, ImageFilter.MaxFilter(9)) > 0.5) & mask
    return seeds


def unlike(a, b):
    return np.abs(softened(a) - softened(b)).max(2)


def paintings():
    """All of them in the colours of the one the room's from, going by the ceiling and the right wall, which they all show."""
    paint = {n: np.asarray(Image.open(PAINTINGS / f"inside_{n}.png").convert("RGB").resize((W, H), Image.LANCZOS), np.float32) for n in NAMES}
    walls = np.zeros((H, W), bool)
    walls[60:300, 480:1600] = walls[300:380, 1360:1600] = True
    to = paint[ROOM_FROM][walls]
    for n in NAMES:
        of = paint[n][walls]
        scale = to.std(0) / of.std(0)
        paint[n] = np.clip((paint[n] - of.mean(0)) * scale + to.mean(0), 0, 255)
    return paint


def empty_room(paint):
    """The room's painting without its two booth sitters: the closed one has those booths empty."""
    room, closed = paint[ROOM_FROM].copy(), paint["closed"]

    def put(outline, picture, soft=2.0):
        a = polygon(outline, soft)[..., None]
        room[:] = room * (1 - a) + picture * a

    put("598,322 832,322 832,470 598,470", closed)
    put("1092,322 1330,322 1330,470 1092,470", closed)
    # But its chairs are up in front of the right booth's last bench, so that's the middle booth's, moved over.
    put("1222,380 1326,380 1326,470 1222,470", np.roll(paint[ROOM_FROM], 244, 1))
    put(CORNER.replace("432", "440"), paint[ROOM_FROM], 0)
    return room


def zones(n):
    at = {k: polygon(v) > 0.5 for k, v in BOOTHS.items()}
    for table, plain in PLAIN.items():
        at[table] = filtered((polygon(TABLES[n].get(table, plain)) > 0.5) | (polygon(plain) > 0.5), ImageFilter.MaxFilter(9)) > 0.5
    at["bar"] = polygon(STOOLS) > 0.5
    if "bar" in TABLES[n]:
        at["bar"] |= filtered(polygon(TABLES[n]["bar"]) > 0.5, ImageFilter.MaxFilter(13)) > 0.5
    if n in ("4", "6"):
        at["bar"] |= polygon(BAR_END + "|" + (DOOR_6 if n == "6" else DOOR)) > 0.5
    return at


def cut(n):
    """One painting's groups: (name, left, top, picture)."""
    paint, room = WORK
    at, picture = zones(n), paint[n]
    differs = filtered(unlike(picture, room) > 20, ImageFilter.MedianFilter(5), ImageFilter.MaxFilter(9), ImageFilter.MinFilter(9)) > 0.5
    if n in SAME_MIDDLE:
        # Round the heads at the front table it's the men behind, wherever another painting has the same.
        behind = np.zeros((H, W), bool)
        for m in SAME_MIDDLE:
            if m != n:
                behind |= (unlike(picture, paint[m]) < 22) & ~zones(m)["front"] & (polygon(MIDDLE_FULL) > 0.5)
        at["front"] &= ~(filtered(behind, ImageFilter.MedianFilter(5), ImageFilter.MinFilter(3)) > 0.5)
        at["middle"] = the_men()
    out, taken = [], np.zeros((H, W), bool)
    for spot in reversed(SPOTS):
        # Not right up to whoever's in front, or the edge of them would come along on their own.
        here = at[spot] & ~(filtered(taken, ImageFilter.MaxFilter(11)) > 0.5)
        solid = whole(filled(differs & here) & here)
        if solid.sum() < 250:
            continue
        taken |= solid
        if spot not in GROUPS[n]:
            continue
        colours = picture
        if spot == "middle" and n in SAME_MIDDLE:
            solid, colours = whole_middle(solid)
        # After close there's nobody to cut round, and its floor's a little lighter: a wide soft edge.
        out.append(piece(f"{spot}_{n}", colours, solid, *((25, 7) if n == "closed" else (7, 1.6))))
    return out


def the_men():
    # Just inside the line: a piece goes a little past its edges.
    return filtered(polygon(THE_MEN), ImageFilter.MinFilter(5)) > 0.5


def whole_middle(solid):
    """The two men with nobody in front of them, from the paintings between them."""
    paint, room = WORK
    men = the_men()
    solid, colours = solid.copy(), paint[SAME_MIDDLE[0]].copy()
    for m in SAME_MIDDLE[1:]:
        at = zones(m)
        shows = (filtered(unlike(paint[m], room) > 20, ImageFilter.MedianFilter(5), ImageFilter.MaxFilter(9), ImageFilter.MinFilter(9)) > 0.5) & men & ~at["front"] & ~solid
        colours[shows] = paint[m][shows]
        solid |= shows
    return filled(solid), colours


def piece(name, picture, solid, past, soft):
    # A little past its edges, where it's the same as the room behind it, so there's no seam.
    a = filtered(solid, ImageFilter.MaxFilter(past), ImageFilter.GaussianBlur(soft))
    ys, xs = np.where(a > 0.02)
    left, top, right, bottom = max(xs.min() - 2, 0), max(ys.min() - 2, 0), min(xs.max() + 3, W), min(ys.max() + 3, H)
    s = np.s_[top:bottom, left:right]
    colours = picture[s] * (filtered(solid, ImageFilter.MaxFilter(2 * past + 1))[s] > 0.5)[..., None]
    return name, int(left), int(top), np.round(np.dstack([colours, a[s] * 255])).astype(np.uint8)


def together(room, pieces, names):
    out = room.copy()
    for name in sorted(names, key=lambda p: SPOTS.index(p.rsplit("_", 1)[0])):
        left, top, p = pieces[name]
        s = np.s_[top:top + p.shape[0], left:left + p.shape[1]]
        a = p[..., 3:] / 255
        out[s] = out[s] * (1 - a) + p[..., :3] * a
    return np.clip(out, 0, 255).astype(np.uint8)


WORK = None


def main(check):
    global WORK
    paint = paintings()
    room = empty_room(paint)
    WORK = paint, room
    import multiprocessing
    with ProcessPoolExecutor(7, mp_context=multiprocessing.get_context("fork")) as pool:
        cuts = [p for found in pool.map(cut, NAMES) for p in found]
    pieces = {name: (left, top, p) for name, left, top, p in cuts}

    for old in OUT.glob("kasia_bar_*.png"):
        if old.stem[len("kasia_bar_"):] not in pieces and old.stem != "kasia_bar_room":
            print("not made any more:", old.name)
    Image.fromarray(np.clip(np.round(room), 0, 255).astype(np.uint8)).save(OUT / "kasia_bar_room.png")
    for name, (_, _, p) in pieces.items():
        Image.fromarray(p, "RGBA").save(OUT / f"kasia_bar_{name}.png")
    order = sorted(pieces, key=lambda p: (SPOTS.index(p.rsplit("_", 1)[0]), p))
    (OUT / "kasia_bar_crowd.json").write_text(json.dumps({
        "pieces": [{"name": n, "x": pieces[n][0], "y": pieces[n][1], "needs": NEEDS.get(n, [])} for n in order],
        "crowds": [{"name": n, "who": [p for p in order if p in CROWDS[n]]} for n in NAMES],
    }, indent=1) + "\n")
    area = sum(p.shape[0] * p.shape[1] for _, _, p in pieces.values()) + W * H
    print(f"the room and {len(pieces)} pieces, {area / 36 * 16 / 1e6:.2f} MB on iPhone")

    if check:
        folder = Path(check)
        folder.mkdir(parents=True, exist_ok=True)
        for n in NAMES:
            made = together(room, pieces, CROWDS[n])
            off = (np.abs(made - paint[n]).max(2) > 30).mean()
            print(f"  {n}: {100 * off:.1f}% of it off the painting")
            Image.fromarray(np.hstack([paint[n].astype(np.uint8), made])).resize((W, H // 2)).save(folder / f"crowd_{n}.png")
        by_spot = {s: [p for p in order if p.rsplit("_", 1)[0] == s and not p.endswith("closed")] for s in SPOTS}
        chance = random.Random(4)
        for i in range(8):
            who = [chance.choice(by_spot[s]) for s in SPOTS if chance.random() < (0.5 if i < 4 else 0.85)]
            who = allowed(who)
            print("  mix", i, who)
            Image.fromarray(together(room, pieces, who)).save(folder / f"mix_{i}.png")
        Image.fromarray(np.clip(room, 0, 255).astype(np.uint8)).save(folder / "room.png")


if __name__ == "__main__":
    main(sys.argv[sys.argv.index("--check") + 1] if "--check" in sys.argv else None)
