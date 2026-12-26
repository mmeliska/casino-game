"""The front of the Starflare, for tools/make_window_views.py: outlines read off its paintings, in their pixels.

tools/outdoors/motel_lot.py says what each name is.
"""

# Left of the rocket, down to the ring and the low roof; right of it, along the roofs, round the three brick
# chimneys and the vents beside them, and back up past the ring and the rocket's fin; and the gap under the ring.
SKY = [[(0, 0), (380, 0), (352, 12), (328, 30), (306, 56), (291, 80), (278, 102), (266, 116), (250, 120), (234, 128), (217, 144), (203, 162), (192, 182), (184, 204),
        (178, 230), (176, 246), (176, 293), (150, 298), (128, 303), (108, 315), (93, 335), (89, 356), (90, 368), (100, 381), (118, 393), (134, 402), (134, 404),
        (87, 406), (0, 414)],
       [(424, 0), (1672, 0), (1672, 160), (1440, 193), (1364, 206), (1300, 213), (1226, 224), (1100, 242), (916, 265), (800, 281), (700, 292), (676, 295), (676, 243),
        (628, 243), (628, 217), (592, 217), (592, 184), (502, 184), (502, 314), (449, 314), (449, 332), (428, 332), (428, 300), (425, 294), (422, 282), (412, 270),
        (398, 262), (385, 258), (387, 245), (390, 215), (390, 185), (396, 160), (408, 135), (416, 105), (420, 80), (424, 50)],
       [(377, 364), (379, 335), (398, 328), (398, 364)]]
# With no snow lying, the sky comes down to the roofs themselves.
BARE_ROOFS = [[(676, 280), (1672, 145), (1672, 168), (1576, 183), (1432, 201), (1380, 208), (1304, 219), (1240, 227), (1144, 240), (904, 261), (872, 264), (712, 295),
               (676, 299)],
              [(0, 410), (87, 404), (134, 403), (134, 410), (100, 414), (80, 416), (40, 421), (0, 424)]]
# More of the gap under the ring: the night's rain has an aerial standing in it.
UNDER_RING = [[(398, 328), (414, 318), (424, 306), (428, 300), (428, 334), (398, 336)]]
SKY_WHEN = {"day_rain": BARE_ROOFS + UNDER_RING, "night_rain": BARE_ROOFS, "day_winter": UNDER_RING, "night_winter": UNDER_RING}

# On the high roof, right to left: the plant box, a vent, the short chimney, the tall one, a vent, the chimney
# with the big box beside it, a small box, a vent and the long low box.
MASTS = [[(1434, 172), (1505, 150), (1522, 150), (1562, 168), (1562, 200), (1434, 216)], [(1391, 177), (1424, 177), (1424, 215), (1391, 220)],
         [(1318, 139), (1371, 139), (1371, 222), (1318, 228)], [(1163, 71), (1224, 71), (1224, 245), (1163, 252)], [(1104, 214), (1137, 214), (1137, 255), (1104, 260)],
         [(915, 200), (998, 200), (1042, 201), (1090, 222), (1106, 238), (1106, 262), (915, 284)], [(853, 259), (918, 259), (918, 285), (853, 292)],
         [(829, 223), (863, 223), (863, 290), (829, 294)], [(716, 274), (760, 264), (815, 259), (872, 272), (872, 292), (716, 310)]]

# Under the canopy: its underside out to the tip, and beneath it the statue, the doors and the pavement to the kerb.
DRY = [[(349, 548), (362, 528), (430, 516), (480, 508), (533, 499), (586, 491), (638, 485), (691, 477), (744, 470), (796, 463), (849, 457), (901, 450), (954, 443),
        (1065, 427), (1170, 411), (1276, 395), (1381, 382), (1460, 375), (1513, 372), (1538, 376), (1546, 384), (1540, 392), (1513, 413), (1460, 442), (1407, 463),
        (1381, 474), (1328, 496), (1276, 516), (1223, 532), (1181, 542), (1155, 549), (1160, 797), (1212, 800), (1212, 845), (378, 840), (378, 800), (350, 700)]]

# The pavement and the street.
GROUND = [[(0, 798), (1672, 798), (1672, 941), (0, 941)]]
# The planters and the pylon's foot, the statue's plinth, the foot of the steel V, and the planters on the right.
OFF_GROUND = [[(0, 780), (372, 780), (372, 808), (290, 821), (0, 819)], [(372, 770), (528, 770), (528, 817), (372, 817)], [(1210, 780), (1360, 780), (1360, 841), (1210, 841)],
              [(1170, 780), (1672, 780), (1672, 832), (1620, 830), (1350, 824), (1170, 810)]]

# The pavement's joints run to a horizon at row 715 and the roofs to one at 645: the game takes 680 (RoomWindow.cs),
# so the rain can land on the pavement as well as the street.
FAR_ROW, MIDDLE_ROW, WET_ROW = 800, 860, 800

# The rings on the night's street. The day's is rippled all over, with nothing to pick out.
SPLASHES = {
    "night_rain": [(132, 931, 54, 6, 0), (272, 925, 24, 5, 0), (217, 927, 9, 3, 0), (271, 897, 20, 3, 0), (372, 894, 22, 3, 0), (408, 917, 30, 5, 0), (537, 886, 31, 5, 0),
                   (498, 869, 25, 4, 0), (553, 912, 33, 5, 0), (532, 933, 31, 5, 0), (642, 923, 29, 5, 0), (682, 911, 39, 5, 0), (800, 926, 31, 5, 0),
                   (1022, 921, 44, 6, 0), (1022, 899, 20, 4, 0), (1026, 881, 18, 3, 0), (1215, 909, 27, 5, 0), (1213, 931, 30, 5, 0), (1510, 920, 40, 6, 0),
                   (1614, 926, 53, 7, 0), (1558, 904, 30, 4, 0), (1562, 892, 20, 3, 0), (1650, 901, 17, 3, 0)],
}

# The night's snow has big soft flakes.
FLAKE = 21

# Nothing busy stands in this sky, no trees and no wires, and by day it's heavy cloud.
CALM = {"day_rain": 8, "day_winter": 6, "night_rain": 10, "night_winter": 8}
