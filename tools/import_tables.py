"""Bring the blackjack tables' pictures into the game, and draw the template they're drawn to.

Each table is one picture from the player's seat: the room and the table together (docs: Table
felts). It's saved as Images/Tables/<tag>.png (table_flare.png), and this writes it to
game/Assets/Resources/Tables/<tag>.png for the game, which deals the cards onto its spots.

A table with its dealer painted in (DEALERS, Rosa's) also has a picture per expression,
<tag>_<expression>.png (table_rosa_cards.png), made in ChatGPT as an edit of the table's
picture. An edit redraws the whole picture a little differently, so only the box round the
dealer is taken from it, feathered into the table's own picture: the room and the felt stay
still while the game swaps her expression (Mike, 2026-11-30).

ChatGPT makes 3:2. The game lays the bottom 16:9 over the felt's spots and keeps the extra
room above for tall screens, so a 3:2 picture goes in as it is. A taller one is cut to 3:2
from the top; a wider one than 16:9 loses its sides.

    python3 tools/import_tables.py               # Images/Tables/    -> Resources/Tables
    python3 tools/import_tables.py --style alt   # ImagesAlt/Tables/ -> Resources/Styles/alt/Tables
    python3 tools/import_tables.py --dry-run     # say what would be written
    python3 tools/import_tables.py --template    # draw docs/art/blackjack_felt_template.png

The template is the layout guide to attach in ChatGPT with each table's prompt: 3:2, with
the 16:9 the felt's spots are measured in marked, and every spot the game deals to. Its
numbers are TableSpots.cs's (the game's template); keep the two in step.

Needs Pillow and NumPy.
"""

import argparse
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont


ROOT = Path(__file__).resolve().parent.parent

# Every table with a felt, by tag (docs: Table felts).
TABLES = {
    "table_rosa": "Rosa's table, Kasia's back room",
    "table_flare": "the Flare",
    "table_flare_decline": "the Flare after the notice",
    "table_queen": "the Prairie Queen, table four",
    "table_railyard": "the Railyard",
    "table_cinder": "the Cinder Room",
    "table_aurelian": "the Aurelian",
    "table_obsidian": "Obsidian",
}

# Tables with the dealer painted in: the box round them, as fractions of the picture (left, top,
# right, bottom), wide enough for a lifted hand and the shadows on the felt; and their expressions.
DEALERS = {
    # Rosa's wide picture (2.25:1, Mike, 2026-12-01): her hair to her hands, and the teaching
    # hand reaching out on the viewer's left.
    "table_rosa": ((0.3, 0.0, 0.67, 0.81), ("cards", "teaching", "nod")),
}

# How soft the edge of a dealer's box is, in pixels.
FEATHER = 24

ASPECT = 16 / 9

# TableSpots.cs: fractions of the 16:9 felt picture, x from the left, y down from the top.
RAIL_Y = 0.5
DEALER_CARDS = (0.5, 0.575)
PRINT = (0.5, 0.655)
PLAYER_CARDS = (0.5, 0.765)
BET = (0.5, 0.87)
BET_RADIUS = 0.048
DEALER_CARD_HEIGHT = 0.1
PLAYER_CARD_HEIGHT = 0.12
COLUMN = (0.3, 0.7)
CARD_ASPECT = 5 / 7

# The bar of controls along the bottom in landscape (BlackjackTable.LandscapeBar), which the
# betting circle sits just above (TableLayout.Felt): the near rail under it is hidden.
BAR = (0.0, BET[1] + BET_RADIUS, 1.0, 1.0)

# Where the shoe and the discard tray stand, outside the portrait column.
SHOE = (0.8, 0.53)
TRAY = (0.2, 0.53)

TEMPLATE_SIZE = (1536, 1024)
TEMPLATE = ROOT / "docs/art/blackjack_felt_template.png"


def to_shape(image):
    """
    No taller than 3:2 (a taller picture loses its top). A wider one is kept whole: a wide
    picture (Rosa's, 2.25:1) fills a wide phone without zooming in, and the game crops its
    sides on narrower screens (TableLayout).
    """
    w, h = image.size
    if h / w > 2 / 3:
        keep = round(w * 2 / 3)
        return image.crop((0, h - keep, w, h))
    return image


def folders(style):
    resources = ROOT / "game/Assets/Resources"
    if style == "base":
        return ROOT / "Images/Tables", resources / "Tables"
    return ROOT / f"Images{style.capitalize()}/Tables", resources / f"Styles/{style}/Tables"


def expression_of(stem):
    """(table tag, expression) for a dealer's expression picture, else None."""
    for tag, (_, expressions) in DEALERS.items():
        for expression in expressions:
            if stem == f"{tag}_{expression}":
                return tag, expression
    return None


def dealer_patch(table, edit, box):
    """The table's picture with the box round the dealer taken from the edit, edges feathered."""
    if edit.size != table.size:
        edit = edit.resize(table.size, Image.LANCZOS)
    w, h = table.size
    left, top, right, bottom = box
    mask = Image.new("L", table.size, 0)
    # A box touching the picture's edge isn't feathered along it.
    inset = lambda v, edge: v if edge else v + FEATHER
    ImageDraw.Draw(mask).rectangle((
        inset(left * w, left <= 0), inset(top * h, top <= 0),
        -inset(-right * w, right >= 1), -inset(-bottom * h, bottom >= 1)), fill=255)
    mask = mask.filter(ImageFilter.GaussianBlur(FEATHER / 2))
    return Image.composite(edit, table, mask)


def import_felts(style, dry_run):
    drop, out = folders(style)
    if not drop.exists():
        print(f"No {drop.relative_to(ROOT)}/ yet: no tables to bring in.")
        return
    for path in sorted(drop.glob("*.png")):
        tag = path.stem
        expression = expression_of(tag)
        if tag not in TABLES and expression is None:
            print(f"  {path.name}: not a table in TABLES or an expression in DEALERS "
                  "(name it by its tag, e.g. table_flare.png or table_rosa_nod.png); skipped")
            continue
        felt = to_shape(Image.open(path).convert("RGB"))
        note = TABLES.get(tag)
        if expression is not None:
            table_tag, word = expression
            master = drop / f"{table_tag}.png"
            if not master.exists():
                print(f"  {path.name}: no {master.name} to take the room from; skipped")
                continue
            felt = dealer_patch(to_shape(Image.open(master).convert("RGB")), felt, DEALERS[table_tag][0])
            note = f"{TABLES[table_tag]}: the dealer's box, {word}"
        target = out / f"{tag}.png"
        print(f"  {path.name} -> {target.relative_to(ROOT)} ({felt.width}x{felt.height}, {note})")
        if not dry_run:
            out.mkdir(parents=True, exist_ok=True)
            felt.save(target)


def draw_template():
    """The layout guide: the room above the far rail, the felt below, and every spot labelled."""
    W, H = TEMPLATE_SIZE
    frame_h = round(W / ASPECT)
    top = H - frame_h
    image = Image.new("RGB", (W, H), (58, 62, 74))
    draw = ImageDraw.Draw(image)
    font = ImageFont.load_default(size=26)
    small = ImageFont.load_default(size=20)

    def at(x, y):
        return (x * W, top + y * frame_h)

    def label(xy, text, fill=(255, 255, 255), f=font):
        draw.text(xy, text, fill=fill, font=f, anchor="mm", align="center")

    # The felt: the dealer's side is the table's straight edge, level across the middle; the
    # curved players' side sweeps round toward the viewer only at the left and right ends.
    def far_edge(u):
        end = max(0.0, abs(2 * u - 1) - 0.86) / 0.14
        return RAIL_Y + 0.13 * end ** 2
    edge = [at(x / 200, far_edge(x / 200)) for x in range(201)]
    draw.polygon(edge + [at(1, 1), at(0, 1)], fill=(44, 74, 58))
    draw.line(edge, fill=(92, 58, 34), width=22)
    draw.rectangle([at(0, 0.965), at(1, 1)], fill=(92, 58, 34))

    # The printed arc, blank.
    for dy in (-0.027, 0.058):
        arc = [at(x, PRINT[1] + dy - 0.5 * (x - 0.5) ** 2) for x in np.linspace(0.27, 0.73, 60)]
        draw.line(arc, fill=(214, 182, 102), width=3)
    label(at(*PRINT), "printed arc: lines and stars only, NO lettering\n(the game letters the rules here)", (240, 214, 140), small)

    # Cards and the betting circle.
    for (cx, cy), card_h, name in ((DEALER_CARDS, DEALER_CARD_HEIGHT, "dealer's cards"), (PLAYER_CARDS, PLAYER_CARD_HEIGHT, "your cards")):
        ch = card_h * frame_h
        cw = ch * CARD_ASPECT
        x, y = at(cx, cy)
        for dx in (-0.53, 0.53):
            draw.rectangle([x + dx * cw - cw / 2, y - ch / 2, x + dx * cw + cw / 2, y + ch / 2], outline=(255, 255, 255), width=3)
        label((x + cw * 2.9, y), name, f=small)
    bx, by = at(*BET)
    r = BET_RADIUS * frame_h
    draw.ellipse([bx - r * 1.25, by - r, bx + r * 1.25, by + r], outline=(214, 182, 102), width=4)
    label((bx, by), "betting\ncircle", (240, 214, 140), small)

    # The shoe and the discard tray, just in front of the far rail.
    for (sx, sy), name in ((SHOE, "card shoe"), (TRAY, "discard tray")):
        x, y = at(sx, sy)
        draw.rectangle([x - 70, y - 40, x + 70, y + 40], outline=(200, 200, 200), width=3)
        label((x, y), name, f=small)

    # Where the bar of controls covers the picture in landscape: just the near rail.
    a, b = at(BAR[0], BAR[1]), at(BAR[2], BAR[3])
    draw.rectangle([a, b], fill=(40, 52, 58), outline=(150, 200, 170), width=2)
    label(((a[0] + b[0]) / 2, (a[1] + b[1]) / 2), "the controls cover this: the near rail", (200, 235, 215), small)

    # The portrait column.
    for x in COLUMN:
        for y in range(top, H, 28):
            draw.line([(x * W, y), (x * W, y + 14)], fill=(255, 255, 255), width=2)
    label(at(0.5, 0.025), "portrait shows only between the dashed lines", f=small)

    # The room, and where the dealer stands in it.
    rail_y = at(0.5, RAIL_Y)[1]
    dx = 0.1 * W
    draw.rectangle([W / 2 - dx, top + 0.06 * frame_h, W / 2 + dx, rail_y - 4], outline=(255, 210, 120), width=3)
    label((W / 2, (top + 0.06 * frame_h + rail_y) / 2), "the dealer stands here:\nkeep it open\n(plain wall or far room,\nnothing tall right behind)", (255, 220, 150), small)
    label((W * 0.2, top + frame_h * 0.2), "THE ROOM, seen from\nthis seat, no people", f=font)
    label((W * 0.8, top + frame_h * 0.2), "the room's light\nfalls on the table", f=font)
    label((W / 2, rail_y - 44), "far rail: straight and level;\nthe dealer is cut off here", (255, 220, 150), small)
    draw.line([(0, top), (W, top)], fill=(255, 255, 255), width=2)
    label((W / 2, top / 2), "more of the room up here: shown on tall screens, fading to dark at the very top", f=small)

    TEMPLATE.parent.mkdir(parents=True, exist_ok=True)
    image.save(TEMPLATE)
    print(f"  wrote {TEMPLATE.relative_to(ROOT)}")


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--style", default="base", help="art style: base (Images/) or e.g. alt (ImagesAlt/)")
    parser.add_argument("--dry-run", action="store_true", help="say what would be written without writing")
    parser.add_argument("--template", action="store_true", help="draw the layout guide instead")
    args = parser.parse_args()
    if args.template:
        draw_template()
    else:
        import_felts(args.style, args.dry_run)


if __name__ == "__main__":
    main()
