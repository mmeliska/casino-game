"""The back lot behind Millstone Lanes, for tools/make_window_views.py: outlines read off its paintings, in their pixels.

tools/outdoors/motel_lot.py says what each name is.
"""

# Above the alley's roof line and over the wires, from the vent on the roof to the mill's stack; and the
# bit under the wires, between the pole behind the roof and the stack.
SKY = [[(430, 0), (1380, 0), (1380, 126), (1336, 132), (1296, 139), (1256, 143), (1222, 138), (1172, 138), (1146, 148), (1120, 170), (1080, 181), (1060, 185),
        (1022, 191), (430, 55)],
       [(1284, 192), (1380, 178), (1380, 233), (1336, 233), (1316, 222)]]

# Past the stack: over the wires, round the stack's top and the pole behind the fence; and under the wires,
# between the stack and the water tower. Three paintings agree.
PAST_THE_STACK = [[(1376, 0), (1672, 0), (1672, 56), (1628, 56), (1596, 66), (1590, 88), (1530, 103), (1470, 116), (1461, 117), (1461, 14), (1411, 14), (1411, 126),
                   (1376, 132)],
                  [(1468, 162), (1532, 150), (1556, 147), (1532, 168), (1526, 196), (1526, 239), (1470, 239), (1466, 170)]]
SKY_WHEN = {when: PAST_THE_STACK for when in ("day_rain", "night_rain", "night_winter")}
# The snowy day's stack and tower stand further left, and its vent is narrower.
SKY_WHEN["day_winter"] = [[(1376, 0), (1672, 0), (1672, 56), (1628, 56), (1596, 66), (1592, 84), (1566, 91), (1526, 100), (1486, 109), (1446, 114), (1436, 116), (1436, 13),
                           (1388, 13), (1388, 124), (1376, 126)],
                          [(1444, 162), (1486, 154), (1528, 147), (1519, 168), (1512, 196), (1512, 231), (1448, 231), (1442, 170)],
                          [(403, 0), (432, 0), (432, 56), (403, 49)]]

# The mill's little stack and its smoke (the rainy day has none).
NIGHT_SMOKE = [(1238, 264), (1238, 242), (1252, 232), (1257, 205), (1258, 185), (1265, 166), (1270, 152), (1284, 134), (1296, 124), (1304, 112), (1322, 100), (1342, 94),
               (1378, 92), (1385, 112), (1380, 140), (1366, 156), (1342, 162), (1324, 165), (1316, 178), (1300, 185), (1287, 188), (1279, 197), (1276, 208), (1280, 228),
               (1290, 236), (1290, 264)]
MASTS_WHEN = {
    "day_winter": [[(1240, 256), (1240, 212), (1244, 196), (1252, 180), (1262, 172), (1274, 158), (1280, 140), (1292, 128), (1305, 114), (1325, 110), (1338, 96), (1358, 94),
                    (1380, 104), (1382, 140), (1372, 158), (1355, 170), (1340, 166), (1322, 185), (1312, 192), (1290, 192), (1278, 204), (1268, 214), (1270, 256)]],
    "night_rain": [NIGHT_SMOKE],
    "night_winter": [NIGHT_SMOKE],
}

# The poles and the wires between them, and the mill with its stack and water tower, down to the top of the fence.
BEYOND = [[(1000, 186), (1010, 170), (1080, 158), (1120, 146), (1146, 124), (1172, 116), (1284, 116), (1284, 0), (1672, 0), (1672, 314), (1306, 344), (1306, 256),
           (1272, 248)]]

# Under the awning, between its posts, down to the ground it covers.
DRY = [[(285, 382), (422, 337), (972, 387), (934, 392), (932, 680), (938, 692), (418, 744), (368, 742), (280, 694), (285, 400)]]

GROUND = [[(0, 700), (285, 694), (560, 668), (795, 658), (935, 664), (1120, 668), (1150, 652), (1420, 660), (1425, 645), (1672, 655), (1672, 941), (0, 941)]]
# The grate and the steam off it.
OFF_GROUND = [[(1354, 691), (1445, 676), (1450, 640), (1525, 640), (1530, 678), (1596, 692), (1508, 714)]]

FAR_ROW, MIDDLE_ROW, WET_ROW = 630, 690, 660

# The rings on the day's puddles. The night's wet ground glints all over, with no rings to tell apart.
SPLASHES = {
    "day_rain": [(285, 893, 34, 9, 0), (482, 868, 31, 9, 0), (1223, 729, 23, 5, 0), (1543, 902, 32, 10, 0), (154, 718, 8, 3, 0)],
}

FLAKE = 17

# The clouds are heavy.
CALM = {"day_rain": 5, "day_winter": 5, "night_rain": 8, "night_winter": 4}
