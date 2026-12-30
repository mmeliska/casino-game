"""The Slack Water's lot, for tools/make_window_views.py: outlines read off its paintings, in their pixels.

Every place outdoors has a file like this one. What each name is:
  SKY         the open sky, which the painted rain and snow come out of. It only has to keep off what's
              smooth (a roof, a sign, a wall): it can run straight over trees and wires, which are left alone
  MASTS       what stands up into that sky: a vent, a chimney, a pole
  BEYOND      what's far off but isn't sky (the far bank, the skyline): the far weather falls in front of it too
  FRONT       what's nearer than the middle of the weather, so only the nearest falls in front of it
  DRY         what a roof keeps the weather off: only a little of the nearest shows there
  GROUND      the open paving, for the rain to splash on
  OFF_GROUND  what stands on it
  FAR_ROW     the row the far weather has landed by, MIDDLE_ROW the same for the middle, and WET_ROW
              the row the splashes begin at, far enough below the horizon (RoomWindow.cs) to tell apart
  SPLASHES    the splashes painted on the wet ground, by painting, which the game draws landing instead: the
              middle of the rings, how far they reach across and down, and how tall the drop is
  FLAKE       the size of the largest painted flake (9 if it isn't given): one number, or one for each snowy painting
  CALM        how many times busier than its calmest tenth the sky may be, by painting (3 if it isn't given,
              and 1.8 on a wet night, when leaves hardly show against it): higher under heavy cloud
Any outline with _WHEN after its name holds what only one painting has (a car that isn't there in the others).
"""

SKY = [[(0, 0), (1672, 0), (1672, 372), (1362, 372), (1360, 286), (1304, 286), (1302, 352), (1236, 352), (1226, 372), (1140, 372), (1140, 396), (1092, 396),
        (1066, 342), (806, 348), (800, 344), (560, 266), (436, 240), (448, 200), (440, 178), (130, 84), (56, 104), (60, 150), (0, 152)]]
MASTS = [[(604, 244), (630, 244), (630, 302), (604, 302)], [(772, 300), (806, 300), (806, 352), (772, 352)], [(944, 316), (972, 316), (972, 350), (944, 350)],
         [(1044, 316), (1078, 316), (1078, 350), (1044, 350)]]
BEYOND = [[(1088, 286), (1672, 286), (1672, 530), (1088, 530)]]

# The tree, roots and all; the sky shows through its leaves.
FRONT = [[(640, 0), (1672, 0), (1672, 941), (1250, 941), (1250, 870), (1470, 840), (1530, 690), (1540, 330), (1300, 320), (1180, 300), (1000, 250), (790, 160), (640, 70)]]

# Under the office's porch, and along the rooms under the balcony and the eaves.
DRY = [[(0, 398), (505, 428), (505, 470), (482, 664), (105, 722), (0, 752)],
       [(440, 274), (800, 362), (1066, 358), (1086, 400), (1086, 584), (960, 590), (730, 600), (482, 650), (505, 430)]]

GROUND = [[(0, 758), (105, 722), (482, 664), (730, 600), (1050, 585), (1082, 582), (1140, 622), (1124, 700), (1090, 800), (1040, 941), (0, 941)]]
OFF_GROUND = [[(118, 652), (246, 652), (246, 728), (118, 728)]]
# Whoever's parked there.
OFF_GROUND_WHEN = {
    "day_rain": [[(728, 512), (966, 512), (966, 610), (728, 610)]],
    "night_rain": [[(595, 520), (1085, 520), (1085, 625), (930, 652), (595, 652)]],
}

FAR_ROW, MIDDLE_ROW, WET_ROW = 590, 650, 640

# The rings on the day's puddles, some of them several together. The night's has none.
SPLASHES = {
    "day_rain": [(707, 874, 28, 9, 10), (646, 863, 17, 5, 0), (750, 865, 22, 8, 0), (892, 815, 14, 5, 0), (959, 844, 20, 6, 8), (953, 915, 23, 7, 12), (1017, 915, 14, 5, 0),
                 (786, 771, 10, 4, 0), (702, 788, 14, 5, 0), (702, 763, 16, 5, 0), (680, 900, 40, 14, 0), (736, 817, 9, 4, 0), (609, 883, 14, 4, 0), (1040, 766, 16, 6, 0),
                 (809, 919, 28, 8, 0), (285, 920, 45, 16, 0), (345, 812, 20, 8, 0)],
}

# The night's snow is painted blowing: its longest flakes are streaks.
FLAKE = 15
