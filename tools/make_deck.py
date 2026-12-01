"""Draw the deck of playing cards every card table deals from: the 52 faces, the back, and the
two plain pieces the game draws a card's edge and shadow with, all in one atlas.

    python3 tools/make_deck.py              # write game/Assets/Resources/Cards/deck.png
    python3 tools/make_deck.py --preview    # also write docs/art/deck_preview.png

The cards are the reusable artwork only: warm ivory stock, a little worn, crimson hearts and
diamonds, near-black clubs and spades, a burgundy and ivory back. No table's light or shadow is
painted in; the game lights each card for the room it lies in (CardLighting) and lays it onto
the felt in perspective (FeltPerspective).

The atlas layout is CardDeck.cs's; keep the two in step. 2048 square, 8 cells across and 7
down, each 256 by 292, with the card (190 by 266, 2.5:3.5) in its middle and clear space round
it so the mipmaps of a card far down the table don't bleed into its neighbours. Cell n, counted
across then down from the top left: n = suit * 13 + rank - 2 for the faces (suits in the order
clubs, diamonds, hearts, spades; ranks two to ace), then 52 the back, 53 a blank card (the
edge), 54 solid white (the shadows).

The indices are set in Old Standard TT Bold (tools/fonts, SIL Open Font Licence). Every card
is drawn at four times its size and scaled down, so its curves stay smooth. The wear is seeded
by the card, so the deck comes out the same every time.

Needs Pillow and NumPy.
"""

import argparse
import math
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "game/Assets/Resources/Cards/deck.png"
PREVIEW = ROOT / "docs/art/deck_preview.png"
FONT = ROOT / "tools/fonts/OldStandard-Bold.ttf"

# CardDeck.cs
ATLAS = 2048
COLUMNS, ROWS = 8, 7
CELL_W, CELL_H = 256, 292
CARD_W, CARD_H = 190, 266
BACK, BLANK, SOLID = 52, 53, 54

SS = 4  # drawn at four times the size
W, H = CARD_W * SS, CARD_H * SS
CORNER = int(0.055 * W)  # a slight round, as a real card's

IVORY = (243, 236, 220)
RED = (152, 24, 36)
BLACK = (30, 28, 32)
BURGUNDY = (112, 30, 40)
BURGUNDY_DARK = (84, 22, 30)
# The court figures' colours, as on old woodcut courts: crimson, mustard, slate blue, black.
CRIMSON = (166, 34, 40)
MUSTARD = (214, 164, 58)
SLATE = (48, 72, 118)
SKIN = (240, 214, 182)
INK = (26, 24, 28)

SUITS = ("C", "D", "H", "S")
RANKS = ("2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A")


# ---- Suit shapes, in a box from -1 to 1 each way, y down ----


def bezier(p0, p1, p2, steps=24):
    return [((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0],
             (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1])
            for t in (i / steps for i in range(steps + 1))]


def heart_outline(steps=160):
    """The classic heart curve, point down, filling the box's width."""
    pts = []
    for i in range(steps):
        t = 2 * math.pi * i / steps
        x = 16 * math.sin(t) ** 3
        y = 13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)
        pts.append((x / 16, -(y + 2.5) / 14.5))
    return pts


def circle(cx, cy, r, steps=72):
    return [(cx + r * math.cos(2 * math.pi * i / steps), cy + r * math.sin(2 * math.pi * i / steps)) for i in range(steps)]


def stem():
    """A spade's or club's stem, flaring to its foot with curved sides."""
    left = bezier((-0.05, 0.25), (-0.06, 0.82), (-0.42, 1.0))
    right = bezier((0.42, 1.0), (0.06, 0.82), (0.05, 0.25))
    return left + right


def suit_shapes(suit):
    """The suit as polygons, unioned when filled."""
    if suit == "H":
        return [heart_outline()]
    if suit == "D":
        top, right, bottom, left = (0, -1), (0.74, 0), (0, 1), (-0.74, 0)
        pull = 0.9  # the sides bow in a touch
        pts = []
        for a, b in ((top, right), (right, bottom), (bottom, left), (left, top)):
            mid = ((a[0] + b[0]) / 2 * pull, (a[1] + b[1]) / 2 * pull)
            pts += bezier(a, mid, b)[:-1]
        return [pts]
    if suit == "S":
        # The heart turned point up, set a little high to leave room for the stem.
        body = [(x * 0.98, -y * 0.86 - 0.16) for x, y in heart_outline()]
        return [body, stem()]
    # Clubs: three leaves and a stem.
    r = 0.37
    return [circle(0, -0.5, r), circle(-0.46, 0.12, r), circle(0.46, 0.12, r), circle(0, -0.02, 0.24), stem()]


def draw_suit(draw, suit, cx, cy, size, fill, flip=False):
    """A suit centred on (cx, cy), size its height in pixels; flipped for the lower half of a card."""
    s = size / 2
    for poly in suit_shapes(suit):
        pts = [(cx + x * s * (-1 if flip else 1), cy + y * s * (-1 if flip else 1)) for x, y in poly]
        draw.polygon(pts, fill=fill)


def suit_colour(suit):
    return RED if suit in ("H", "D") else BLACK


# ---- The card's stock ----


def rounded_mask(w, h, r):
    mask = Image.new("L", (w, h), 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, w - 1, h - 1), radius=r, fill=255)
    return mask


def noise(shape, rng, blur):
    """Smooth random variation, -1 to 1."""
    field = Image.fromarray((rng.random(shape) * 255).astype(np.uint8))
    field = field.filter(ImageFilter.GaussianBlur(blur))
    a = np.asarray(field, dtype=np.float32)
    a -= a.mean()
    peak = np.abs(a).max() or 1
    return a / peak


def stock(seed, colour=IVORY, wear=1.0):
    """Ivory card stock: a soft mottle, fine grain, the edge a shade greyer from handling, and a few specks."""
    rng = np.random.default_rng(seed)
    base = np.ones((H, W, 3), dtype=np.float32) * np.array(colour, dtype=np.float32)
    mottle = noise((H // 8, W // 8), rng, 6)
    mottle = np.asarray(Image.fromarray(((mottle + 1) * 127.5).astype(np.uint8)).resize((W, H), Image.BICUBIC),
                        dtype=np.float32) / 127.5 - 1
    grain = rng.normal(0, 1, (H, W)).astype(np.float32)
    shade = 1 + 0.018 * wear * mottle + 0.012 * grain

    # Handling greys the edge: a band a few percent wide, strongest at the corners.
    ys, xs = np.mgrid[0:H, 0:W].astype(np.float32)
    edge = np.minimum(np.minimum(xs, W - 1 - xs), np.minimum(ys, H - 1 - ys)) / (0.06 * W)
    shade *= 1 - 0.05 * wear * np.clip(1 - edge, 0, 1) ** 2
    img = base * shade[..., None]

    # A few faint specks.
    for _ in range(int(14 * wear)):
        x, y = rng.integers(0, W), rng.integers(0, H)
        r = rng.uniform(1.5, 4) * SS / 2
        yy0, yy1, xx0, xx1 = int(max(0, y - r)), int(min(H, y + r + 1)), int(max(0, x - r)), int(min(W, x + r + 1))
        img[yy0:yy1, xx0:xx1] *= 1 - rng.uniform(0.03, 0.08)
    return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), "RGB")


def finish(face, seed):
    """Cut the corners round, add the faint rim a card's edge shows, and scale down to size."""
    rim = Image.new("L", (W, H), 0)
    ImageDraw.Draw(rim).rounded_rectangle((0, 0, W - 1, H - 1), radius=CORNER, outline=255, width=int(1.1 * SS))
    rim_colour = Image.new("RGB", (W, H), (150, 140, 124))
    face = Image.composite(rim_colour, face, rim.point(lambda v: v * 0.55))
    out = face.convert("RGBA")
    out.putalpha(rounded_mask(W, H, CORNER))
    return out.resize((CARD_W, CARD_H), Image.LANCZOS)


# ---- Indices ----


def glyph(text, height, colour):
    """The rank set in the index face, cropped to its ink and scaled to this cap height."""
    font = ImageFont.truetype(str(FONT), int(height * 1.6))
    box = font.getbbox(text)
    img = Image.new("L", (box[2] - box[0] + 8, box[3] - box[1] + 8), 0)
    ImageDraw.Draw(img).text((4 - box[0], 4 - box[1]), text, font=font, fill=255)
    img = img.crop(img.getbbox())
    scale = height / img.height
    img = img.resize((max(1, int(img.width * scale)), int(height)), Image.LANCZOS)
    solid = Image.new("RGBA", img.size, colour + (255,))
    solid.putalpha(img)
    return solid


def draw_indices(face, rank, suit):
    """Rank over suit in the top-left corner, and turned round in the bottom-right: large, for a phone."""
    colour = suit_colour(suit)
    layer = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    rank_h = 0.17 * H
    g = glyph(rank, rank_h, colour)
    max_w = 0.2 * W  # the "10" squeezes in
    if g.width > max_w:
        g = g.resize((int(max_w), g.height), Image.LANCZOS)
    cx = 0.115 * W
    top = 0.035 * H
    layer.alpha_composite(g, (int(cx - g.width / 2), int(top)))
    pip = 0.115 * W
    draw_suit(ImageDraw.Draw(layer), suit, cx, top + rank_h + 0.025 * H + pip / 2, pip, colour + (255,))
    face.paste(layer, (0, 0), layer)
    turned = layer.rotate(180)
    face.paste(turned, (0, 0), turned)


# ---- Pips ----

L, C, R = 0.0, 0.5, 1.0
PIPS = {
    2: [(C, 0), (C, 1)],
    3: [(C, 0), (C, 0.5), (C, 1)],
    4: [(L, 0), (R, 0), (L, 1), (R, 1)],
    5: [(L, 0), (R, 0), (C, 0.5), (L, 1), (R, 1)],
    6: [(L, 0), (R, 0), (L, 0.5), (R, 0.5), (L, 1), (R, 1)],
    7: [(L, 0), (R, 0), (C, 0.25), (L, 0.5), (R, 0.5), (L, 1), (R, 1)],
    8: [(L, 0), (R, 0), (C, 0.25), (L, 0.5), (R, 0.5), (C, 0.75), (L, 1), (R, 1)],
    9: [(L, 0), (R, 0), (L, 1 / 3), (R, 1 / 3), (C, 0.5), (L, 2 / 3), (R, 2 / 3), (L, 1), (R, 1)],
    10: [(L, 0), (R, 0), (C, 1 / 6), (L, 1 / 3), (R, 1 / 3), (L, 2 / 3), (R, 2 / 3), (C, 5 / 6), (L, 1), (R, 1)],
}


def draw_pips(face, n, suit):
    colour = suit_colour(suit) + (255,)
    draw = ImageDraw.Draw(face)
    left, right = 0.33 * W, 0.67 * W
    top, bottom = 0.2 * H, 0.8 * H
    size = 0.17 * W
    for u, v in PIPS[n]:
        x = left + (right - left) * u
        y = top + (bottom - top) * v
        draw_suit(draw, suit, x, y, size, colour, flip=v > 0.5)


def draw_ace(face, suit):
    colour = suit_colour(suit)
    draw = ImageDraw.Draw(face)
    cx, cy = W / 2, H / 2
    if suit == "S":
        # The ace of spades gets its flourish: a big spade in a double ring of fine line.
        for r, width in ((0.33 * W, 3), (0.3 * W, 1)):
            draw.ellipse((cx - r, cy - r, cx + r, cy + r), outline=colour, width=int(width * SS))
        for i in range(16):
            a = 2 * math.pi * i / 16
            px, py = cx + 0.315 * W * math.cos(a), cy + 0.315 * W * math.sin(a)
            d = 0.012 * W
            draw.polygon([(px, py - d), (px + d, py), (px, py + d), (px - d, py)], fill=colour)
        draw_suit(draw, suit, cx, cy, 0.38 * W, colour)
        draw_suit(draw, suit, cx, cy - 0.02 * W, 0.14 * W, IVORY)
        draw_suit(draw, suit, cx, cy - 0.02 * W, 0.1 * W, colour)
    else:
        draw_suit(draw, suit, cx, cy, 0.3 * W, colour)


# ---- Courts ----


def court_half(rank, suit, w, h):
    """
    The top half of a double-ended court: a figure from the chest up in the old woodcut colours,
    ink outlines, the suit by their head. The bottom half is this turned round.
    """
    img = Image.new("RGBA", (w, h), IVORY + (255,))
    d = ImageDraw.Draw(img)
    line = max(2, int(0.9 * SS))
    colour = suit_colour(suit)

    def P(u, v):
        return (u * w, v * h)

    def poly(points, fill):
        d.polygon([P(u, v) for u, v in points], fill=fill, outline=INK, width=line)

    robe, trim, band = {"K": (CRIMSON, MUSTARD, SLATE), "Q": (SLATE, CRIMSON, MUSTARD), "J": (MUSTARD, CRIMSON, SLATE)}[rank]
    if suit in ("D", "S"):  # the other two suits wear the colours the other way round
        robe, band = band, robe

    # What they hold, behind them: the king a sword, the queen a flower, the jack a halberd.
    if rank == "K":
        poly([(0.79, 0.04), (0.82, 0.0), (0.85, 0.04), (0.85, 0.95), (0.79, 0.95)], (205, 208, 214))
        poly([(0.72, 0.62), (0.92, 0.62), (0.92, 0.67), (0.72, 0.67)], MUSTARD)
    elif rank == "Q":
        d.line([P(0.2, 0.95), P(0.2, 0.35)], fill=INK, width=line * 2)
        for a in range(5):
            ang = 2 * math.pi * a / 5 - math.pi / 2
            cx, cy = 0.2 + 0.06 * math.cos(ang), 0.3 + 0.05 * math.sin(ang)
            d.ellipse([P(cx - 0.045, cy - 0.04), P(cx + 0.045, cy + 0.04)], fill=CRIMSON, outline=INK, width=line)
        d.ellipse([P(0.175, 0.28), P(0.225, 0.32)], fill=MUSTARD, outline=INK, width=line)
    else:
        d.line([P(0.82, 0.95), P(0.82, 0.08)], fill=INK, width=line * 2)
        poly([(0.82, 0.1), (0.94, 0.16), (0.94, 0.3), (0.82, 0.26)], (205, 208, 214))
        poly([(0.82, 0.02), (0.85, 0.1), (0.79, 0.1)], (205, 208, 214))

    # Shoulders and robe, with a trimmed collar and a patterned band down the front.
    shoulders = bezier((0.04, 1.0), (0.05, 0.64), (0.32, 0.6)) + bezier((0.68, 0.6), (0.95, 0.64), (0.96, 1.0))
    poly(shoulders, robe)
    poly([(0.28, 0.6), (0.72, 0.6), (0.62, 0.74), (0.5, 0.78), (0.38, 0.74)], trim)
    poly([(0.43, 0.76), (0.57, 0.76), (0.6, 1.0), (0.4, 1.0)], band)
    for v in (0.82, 0.89, 0.96):
        d.polygon([P(0.5, v - 0.025), P(0.53, v), P(0.5, v + 0.025), P(0.47, v)], fill=IVORY)
    for u in (0.16, 0.84):
        for v in (0.8, 0.9):
            d.ellipse([P(u - 0.02, v - 0.018), P(u + 0.02, v + 0.018)], fill=trim, outline=INK, width=line)

    # Hair behind the face.
    hair = {"K": (236, 230, 214), "Q": MUSTARD, "J": MUSTARD}[rank]
    box = {"K": (0.33, 0.2, 0.67, 0.5), "Q": (0.29, 0.18, 0.71, 0.64), "J": (0.32, 0.22, 0.68, 0.54)}[rank]
    d.ellipse([P(box[0], box[1]), P(box[2], box[3])], fill=hair, outline=INK, width=line)

    # Face.
    d.ellipse([P(0.37, 0.22), P(0.63, 0.56)], fill=SKIN, outline=INK, width=line)
    # The king's beard.
    if rank == "K":
        poly([(0.37, 0.42), (0.63, 0.42), (0.6, 0.56), (0.5, 0.64), (0.4, 0.56)], hair)
        d.line([P(0.44, 0.46), P(0.5, 0.44), P(0.56, 0.46)], fill=INK, width=line)
    # Eyes, brows, nose, mouth.
    for u in (0.45, 0.55):
        d.ellipse([P(u - 0.018, 0.345), P(u + 0.018, 0.365)], fill=INK)
        d.line([P(u - 0.03, 0.32), P(u + 0.025, 0.315)], fill=INK, width=line)
    d.line([P(0.5, 0.36), P(0.49, 0.42), P(0.51, 0.425)], fill=INK, width=line)
    if rank != "K":
        d.line([P(0.47, 0.475), P(0.53, 0.475)], fill=(150, 50, 50), width=line + 1)

    # Crowns, and the jack's cap.
    if rank == "K":
        poly([(0.34, 0.25), (0.36, 0.06), (0.42, 0.15), (0.5, 0.02), (0.58, 0.15), (0.64, 0.06), (0.66, 0.25)], MUSTARD)
        for u in (0.42, 0.5, 0.58):
            d.ellipse([P(u - 0.02, 0.19), P(u + 0.02, 0.23)], fill=CRIMSON)
    elif rank == "Q":
        poly([(0.36, 0.25), (0.38, 0.12), (0.44, 0.17), (0.5, 0.08), (0.56, 0.17), (0.62, 0.12), (0.64, 0.25)], MUSTARD)
        d.line([P(0.5, 0.08), P(0.5, 0.0)], fill=INK, width=line)
        d.line([P(0.47, 0.03), P(0.53, 0.03)], fill=INK, width=line)
        for u in (0.3, 0.7):
            for v in (0.34, 0.44):
                d.ellipse([P(u - 0.015, v - 0.012), P(u + 0.015, v + 0.012)], fill=IVORY, outline=INK, width=1)
    else:
        poly([(0.3, 0.27), (0.36, 0.1), (0.64, 0.1), (0.72, 0.27)], CRIMSON)
        poly([(0.3, 0.27), (0.72, 0.27), (0.7, 0.31), (0.32, 0.31)], MUSTARD)
        poly([(0.62, 0.12), (0.74, 0.0), (0.7, 0.14)], SLATE)

    # The suit by the head.
    draw_suit(d, suit, 0.15 * w, 0.14 * h, 0.17 * w, colour + (255,))
    return img


def draw_court(face, rank, suit):
    colour = suit_colour(suit)
    x0, y0, x1, y1 = int(0.235 * W), int(0.075 * H), int(0.765 * W), int(0.925 * H)
    w, h = x1 - x0, y1 - y0
    half = court_half(rank, suit, w, h // 2)
    face.paste(half, (x0, y0))
    turned = half.rotate(180)
    face.paste(turned, (x0, y0 + h - turned.height))
    d = ImageDraw.Draw(face)
    d.line([(x0, y0 + h / 2), (x1, y0 + h / 2)], fill=INK, width=int(0.8 * SS))
    # A double frame: ink outside, the suit's colour inside.
    d.rectangle((x0, y0, x1, y1), outline=INK, width=int(1.2 * SS))
    inset = int(1.6 * SS)
    d.rectangle((x0 + inset, y0 + inset, x1 - inset, y1 - inset), outline=colour, width=int(0.7 * SS))


def card_face(rank, suit, seed):
    face = stock(seed).convert("RGBA")
    if rank == "A":
        draw_ace(face, suit)
    elif rank in ("J", "Q", "K"):
        draw_court(face, rank, suit)
    else:
        draw_pips(face, int(rank), suit)
    draw_indices(face, rank, suit)
    return finish(face.convert("RGB"), seed)


# ---- The back ----


def card_back():
    """A traditional back, symmetrical both ways: an ivory border, a burgundy field with a fine
    ivory lattice and a rosette at each crossing, a double frame and a medallion at the centre."""
    face = stock(9999, wear=0.8)
    d = ImageDraw.Draw(face)
    m = int(0.075 * W)
    field = (m, m, W - m, H - m)
    d.rounded_rectangle(field, radius=int(CORNER * 0.5), fill=BURGUNDY)

    # The lattice: two families of diagonals, symmetrical about the centre.
    lattice = Image.new("L", (W, H), 0)
    ld = ImageDraw.Draw(lattice)
    cx, cy = W / 2, H / 2
    step = 0.09 * W
    width = int(0.55 * SS)
    for k in range(-40, 41):
        off = k * step
        ld.line([(cx + off - H, cy - H), (cx + off + H, cy + H)], fill=255, width=width)
        ld.line([(cx + off + H, cy - H), (cx + off - H, cy + H)], fill=255, width=width)
    # Rosettes where the lines cross, and a dot in each diamond.
    for i in range(-20, 21):
        for j in range(-20, 21):
            x, y = cx + (i + j) * step / 2, cy + (i - j) * step / 2
            r = 0.016 * W
            ld.ellipse((x - r, y - r, x + r, y + r), outline=255, width=width)
            if (i + j) % 2 == 0:
                continue
            ld.ellipse((x - r * 0.45, y - r * 0.45, x + r * 0.45, y + r * 0.45), fill=255)
    clip = Image.new("L", (W, H), 0)
    ImageDraw.Draw(clip).rectangle((m + int(0.04 * W), m + int(0.04 * W), W - m - int(0.04 * W), H - m - int(0.04 * W)), fill=255)
    lattice = Image.fromarray((np.asarray(lattice, dtype=np.float32) * np.asarray(clip, dtype=np.float32) / 255 * 0.72).astype(np.uint8))
    face.paste(Image.new("RGB", (W, H), (226, 206, 190)), (0, 0), lattice)

    # Double frame inside the field.
    for inset, wd in ((int(0.02 * W), 1.2), (int(0.035 * W), 0.6)):
        d.rectangle((m + inset, m + inset, W - m - inset, H - m - inset), outline=(226, 206, 190), width=int(wd * SS))

    # The medallion: rings and an eight-pointed star.
    for r, fill in ((0.2 * W, BURGUNDY_DARK), (0.17 * W, BURGUNDY)):
        d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=fill, outline=(226, 206, 190), width=int(0.9 * SS))
    star = []
    for i in range(16):
        a = math.pi * i / 8 - math.pi / 2
        r = (0.14 if i % 2 == 0 else 0.065) * W
        star.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    d.polygon(star, fill=(226, 206, 190))
    r = 0.04 * W
    d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=BURGUNDY_DARK, outline=(226, 206, 190), width=int(0.6 * SS))
    # Corner fans in the field's corners.
    for sx, sy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):
        ox = m + int(0.04 * W) if sx > 0 else W - m - int(0.04 * W)
        oy = m + int(0.04 * W) if sy > 0 else H - m - int(0.04 * W)
        for rr in (0.08, 0.06):
            rad = rr * W
            box = (ox - rad, oy - rad, ox + rad, oy + rad)
            start = {(1, 1): 0, (-1, 1): 90, (-1, -1): 180, (1, -1): 270}[(sx, sy)]
            d.pieslice(box, start, start + 90, fill=BURGUNDY_DARK, outline=(226, 206, 190), width=int(0.6 * SS))
    return finish(face, 9999)


def blank_card():
    """The card's shape in plain ivory, which the game draws its edge with."""
    return finish(stock(4242, wear=0.3), 4242)


# ---- The atlas ----


def cell_origin(n):
    col, row = n % COLUMNS, n // COLUMNS
    return col * CELL_W + (CELL_W - CARD_W) // 2, row * CELL_H + (CELL_H - CARD_H) // 2


def build():
    atlas = Image.new("RGBA", (ATLAS, ATLAS), (0, 0, 0, 0))
    for s, suit in enumerate(SUITS):
        for r, rank in enumerate(RANKS):
            n = s * 13 + r
            atlas.alpha_composite(card_face(rank, suit, 1000 + n), cell_origin(n))
    atlas.alpha_composite(card_back(), cell_origin(BACK))
    atlas.alpha_composite(blank_card(), cell_origin(BLANK))
    # Solid white over the whole cell, so even the smallest mipmap of its middle stays white.
    col, row = SOLID % COLUMNS, SOLID // COLUMNS
    atlas.paste((255, 255, 255, 255), (col * CELL_W, row * CELL_H, (col + 1) * CELL_W, (row + 1) * CELL_H))
    return atlas


def preview(atlas):
    """A few cards side by side on a felt green, for the docs."""
    picks = [("A", "S"), ("K", "H"), ("Q", "C"), ("J", "D"), ("10", "H"), ("7", "C"), ("3", "D")]
    gap = 16
    sheet = Image.new("RGBA", ((CARD_W + gap) * (len(picks) + 1) + gap, CARD_H + 2 * gap), (32, 64, 44, 255))
    for i, (rank, suit) in enumerate(picks):
        n = SUITS.index(suit) * 13 + RANKS.index(rank)
        x, y = cell_origin(n)
        sheet.alpha_composite(atlas.crop((x, y, x + CARD_W, y + CARD_H)), (gap + i * (CARD_W + gap), gap))
    x, y = cell_origin(BACK)
    sheet.alpha_composite(atlas.crop((x, y, x + CARD_W, y + CARD_H)), (gap + len(picks) * (CARD_W + gap), gap))
    return sheet


def main():
    parser = argparse.ArgumentParser(description=__doc__.split("\n\n")[0])
    parser.add_argument("--preview", action="store_true", help="also write the docs' preview")
    args = parser.parse_args()
    atlas = build()
    OUT.parent.mkdir(parents=True, exist_ok=True)
    atlas.save(OUT)
    print(f"wrote {OUT.relative_to(ROOT)}")
    if args.preview:
        preview(atlas).convert("RGB").save(PREVIEW)
        print(f"wrote {PREVIEW.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
