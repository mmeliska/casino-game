"""The front of the Starflare, for tools/make_window_views.py: outlines read off its paintings, in their pixels.

Redrawn as the old office building it began as (Mike, 2026-12-29): the starburst sign on its pylon, and the
rocket on the roof. tools/outdoors/motel_lot.py says what each name is.
"""


def beam(x0, y0, x1, y1, wide, narrow=None):
    """A straight bar from one point to another, as wide as given at its start and at its end."""
    narrow = wide if narrow is None else narrow
    long = ((x1 - x0) ** 2 + (y1 - y0) ** 2) ** 0.5
    across, down = (y1 - y0) / long / 2, -(x1 - x0) / long / 2
    return [(x0 + across * wide, y0 + down * wide), (x1 + across * narrow, y1 + down * narrow),
            (x1 - across * narrow, y1 - down * narrow), (x0 - across * wide, y0 - down * wide)]


def bulb(x, y, r):
    k = r * 0.41
    return [(x - k, y - r), (x + k, y - r), (x + r, y - k), (x + r, y + k), (x + k, y + r), (x - k, y + r), (x - r, y + k), (x - r, y - k)]


# With snow lying: over the roof's railing and down the building's right side to the low wing, along the top of the
# canopy to the sign, round the sign and down the pylon's left side; and the gap between the pylon and the canopy.
SKY = [[(0, 0), (1670, 0), (1670, 400), (1600, 402), (1544, 406), (1544, 256), (1532, 230), (1470, 176), (1392, 118), (1320, 122), (1230, 134), (1080, 152), (1000, 158),
        (860, 170), (740, 172), (650, 184), (568, 196), (554, 206), (554, 226), (534, 232), (534, 252), (542, 258), (542, 358), (480, 362), (434, 376), (412, 380),
        (432, 312), (434, 288), (414, 268), (380, 258), (300, 238), (250, 226), (170, 212), (130, 200), (95, 198), (64, 210), (44, 234), (35, 262), (35, 302),
        (50, 334), (94, 358), (84, 408), (0, 408)],
       [(210, 376), (362, 391), (328, 393), (294, 401), (265, 424), (254, 440), (256, 456), (274, 474), (288, 480), (184, 482)]]
# With none, the sky comes down to the sign, the canopy, the railing and the wing themselves.
BARE = [[(1390, 118), (1390, 130), (1240, 145), (1080, 162), (850, 184), (700, 199), (556, 212), (546, 236), (534, 236), (534, 190), (850, 160), (1080, 145)],
        [(1390, 118), (1534, 240), (1534, 225), (1470, 170)], [(1544, 400), (1670, 396), (1670, 419), (1544, 427)],
        [(545, 352), (545, 387), (412, 404), (330, 416), (290, 426), (262, 440), (254, 440), (290, 395), (378, 392), (410, 382), (432, 352)],
        [(35, 266), (66, 236), (100, 225), (130, 227), (250, 247), (400, 279), (430, 292), (434, 280), (300, 230), (130, 196), (90, 194), (35, 240)]]
SKY_WHEN = {"day_rain": BARE, "night_rain": BARE}

# The starburst: its eight long rays, their bulbs, the short rays between them and its middle.
STAR = (245, 145)
TIPS = [(245, 41), (333, 78), (372, 144), (330, 210), (159, 208), (116, 141), (154, 76)]
SHORT = [(204, 73), (287, 75), (336, 118), (330, 176), (285, 216), (207, 214), (155, 174), (155, 114)]
STARBURST = [beam(*STAR, *tip, 30, 8) for tip in TIPS] + [bulb(x, y - 3, 17) for x, y in TIPS] + [beam(*STAR, *tip, 12) for tip in SHORT] + [bulb(*STAR, 24), beam(*STAR, 245, 252, 28, 14)]

# The rocket, and the frame it stands on.
ROCKET = [[(828, 12), (860, 7), (892, 12), (938, 32), (960, 46), (1000, 42), (1030, 54), (1048, 84), (1068, 108), (1082, 143), (1036, 150), (1000, 134), (984, 150),
           (950, 138), (924, 107), (885, 90), (850, 66), (830, 32)],
          beam(848, 45, 848, 208, 16), beam(895, 85, 895, 206, 15), beam(964, 112, 964, 202, 15), beam(1068, 138, 1068, 192, 14),
          beam(852, 86, 962, 162, 13), beam(897, 124, 852, 174, 13)]
MASTS = STARBURST + ROCKET

# Under the canopy: its underside out to the tip, and beneath it the statue, the doors and the pavement to the columns' feet.
DRY = [[(262, 458), (300, 447), (400, 436), (500, 424), (600, 413), (700, 403), (835, 393), (950, 381), (1100, 366), (1250, 353), (1350, 348), (1440, 347), (1482, 354),
        (1488, 364), (1470, 386), (1426, 421), (1440, 768), (330, 745), (330, 476), (300, 480), (272, 470)]]

# The paving out front, to the wall's foot.
GROUND = [[(175, 750), (215, 722), (475, 725), (610, 738), (1200, 748), (1570, 770), (1570, 942), (0, 942), (0, 840), (175, 822)]]
# The planter on the left, the statue's plinth, the columns' feet, and the planter on the right.
OFF_GROUND = [[(0, 730), (178, 730), (178, 828), (0, 848)], [(470, 675), (612, 675), (612, 740), (470, 740)], [(318, 720), (378, 720), (378, 744), (318, 744)],
              [(1364, 738), (1442, 738), (1442, 770), (1364, 770)], [(1474, 806), (1510, 794), (1562, 788), (1562, 740), (1672, 740), (1672, 942), (1474, 942)]]

# The roof and the kerb run to a horizon at row 606; the paving's joints don't quite agree. The game takes 620 (RoomWindow.cs).
FAR_ROW, MIDDLE_ROW, WET_ROW = 740, 800, 740

# No splashes, rain or snow are painted. By day it's heavy cloud.
CALM = {"day_rain": 8, "day_winter": 8, "night_rain": 10, "night_winter": 8}
