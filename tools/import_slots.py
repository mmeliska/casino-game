"""Bring the machines' art into the game: each slot machine's cabinet, with its reel window, and
its symbols; and each video poker machine's cabinet, with its screen.

Everything is drawn in ChatGPT on flat magenta and saved in Images/Slots/ (docs: Bridgehead,
"Slot machine art"):

- A cabinet, <machine>_cabinet.png (CABINETS), and optionally a landscape copy of it,
  <machine>_cabinet_wide.png. Either a cutout, the machine's front alone on magenta, or a full
  scene, the machine in front of its own wall, filling the picture (Mike, 2026-12-08); in both
  the reel window is left as an empty hole of flat magenta. This keys every magenta pixel
  clear (the window, and round a cutout its ground), crops a cutout to the cabinet, measures
  the window (the biggest stretch of magenta walled in by the picture), tells a full scene by
  the magenta not reaching its edges, and writes

      game/Assets/Resources/Slots/<machine>_cabinet.png           the picture, window clear
      game/Assets/Resources/Slots/<machine>_cabinet_window.json   the window, as shares of the
                                                                  picture from its bottom-left,
                                                                  and whether it's a full scene

  (and the same two for _cabinet_wide).

  The game turns the reels behind the picture, in that window (SlotMachine, CabinetArt).

- A video poker cabinet, Images/VideoPoker/<machine>_cabinet.png (POKER_CABINETS), and
  optionally <machine>_cabinet_wide.png: the same, with the machine's screen left as the
  magenta hole, written to game/Assets/Resources/VideoPoker/. The game draws the screen,
  paytable and cards, in that window (VideoPokerMachine; docs: Bridgehead, "The video poker machine").

- A symbol sheet, <machine>_symbols.png (SYMBOL_SHEETS): the machine's symbols in a grid on
  magenta, read left to right and top to bottom, cut out with the scratchers' cutter
  (tools/import_tickets.py) and written as game/Assets/Resources/Symbols/<machine>_<symbol>.png,
  the tags the machine looks its symbols up by (Art.WithArt).

    python3 tools/import_slots.py             # Images/Slots/ -> Resources/Slots, Resources/Symbols;
                                              # Images/VideoPoker/ -> Resources/VideoPoker
    python3 tools/import_slots.py --dry-run   # say what would be written, and measure the windows

Needs Pillow and NumPy.
"""

import argparse
import json
from collections import deque
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter

from import_tickets import cut_picture, keyed, pictures

ROOT = Path(__file__).resolve().parent.parent
DROP = ROOT / "Images" / "Slots"
POKER_DROP = ROOT / "Images" / "VideoPoker"
OUT = ROOT / "game" / "Assets" / "Resources"

# The machines with a cabinet picture: their ids (SlotRules.Id).
CABINETS = ["triplebar", "luckylanes"]

# The video poker machines with a cabinet picture: named for their venue, as Art.WithArt loads them.
POKER_CABINETS = ["bridgehead", "kasia", "lanes"]

# Each machine's symbols in sheet order, as SlotRules names them.
SYMBOL_SHEETS = {
    "triplebar": ["seven", "bar3", "bar2", "bar1", "bell", "cherry"],
    "luckylanes": ["seven", "strike", "spare", "lane", "pins", "shoes", "redball", "blueball"],
}

# The tallest a cabinet is written: twice a landscape phone's machine area, more than enough.
CABINET_HEIGHT = 1600

# A window smaller than this share of the picture is a stray speck of magenta, not the window.
SMALLEST_WINDOW = 0.03

# Magenta round the edges under this share of the picture is a full scene's stray pixels, not a
# cutout's ground.
CUTOUT_GROUND = 0.01


def holes(ground):
    """
    Each stretch of magenta, as (size, box, reaches the edge), its box (left, top, right,
    bottom) in pixels; neighbours are the four pixels beside each one.
    """
    height, width = ground.shape
    flat = ground.ravel()
    seen = np.zeros(flat.shape, dtype=bool)
    found = []
    for start in np.flatnonzero(flat):
        if seen[start]:
            continue
        seen[start] = True
        queue = deque([start])
        size, left, top, right, bottom = 0, width, height, 0, 0
        while queue:
            i = queue.popleft()
            y, x = divmod(int(i), width)
            size += 1
            left, right, top, bottom = min(left, x), max(right, x + 1), min(top, y), max(bottom, y + 1)
            for n, inside in ((i - width, y > 0), (i + width, y < height - 1), (i - 1, x > 0), (i + 1, x < width - 1)):
                if inside and flat[n] and not seen[n]:
                    seen[n] = True
                    queue.append(n)
        edge = left == 0 or top == 0 or right == width or bottom == height
        found.append((size, (left, top, right, bottom), edge))
    return found


def window_of(ground):
    """
    The reel window: the biggest stretch of magenta the cabinet walls in, which doesn't reach
    the picture's edge. Returns its box (left, top, right, bottom) in pixels, or None.
    """
    inside = [(size, box) for size, box, edge in holes(ground) if not edge]
    if not inside:
        return None
    size, box = max(inside)
    return box if size >= SMALLEST_WINDOW * ground.size else None


def import_cabinet(tag, dry_run, required=True, drop=DROP, folder="Slots"):
    path = drop / f"{tag}.png"
    if not path.exists():
        if required:
            print(f"  {path.name}: not drawn yet")
        return
    rgb = np.asarray(Image.open(path).convert("RGB")).astype(int)
    ground = keyed(rgb)
    edge_ground = sum(size for size, _, edge in holes(ground) if edge)
    full = edge_ground < CUTOUT_GROUND * ground.size

    # Crop to the cabinet: everything that isn't magenta.
    rows = np.where((~ground).any(1))[0]
    cols = np.where((~ground).any(0))[0]
    top, bottom, left, right = rows[0], rows[-1] + 1, cols[0], cols[-1] + 1
    rgb, ground = rgb[top:bottom, left:right], ground[top:bottom, left:right]
    height, width = ground.shape

    box = window_of(ground)
    if box is None:
        print(f"  {path.name}: no window found; skipped. The window must be plain magenta, "
              "walled in all round by the cabinet.")
        return
    x0, y0, x1, y1 = box
    window = {
        "x": round(x0 / width, 4),
        "y": round((height - y1) / height, 4),
        "width": round((x1 - x0) / width, 4),
        "height": round((y1 - y0) / height, 4),
        "full": bool(full),
    }
    kind = "full scene" if full else "cutout"
    print(f"{path.name}: {kind} {width}x{height}, window {window}")
    if dry_run:
        return

    # Every magenta pixel goes clear, softened a touch at the outline as the cutter does.
    edge = Image.fromarray(np.where(ground, 0, 255).astype(np.uint8))
    alpha = np.asarray(edge.filter(ImageFilter.MinFilter(3)).filter(ImageFilter.GaussianBlur(0.6)))
    picture = Image.fromarray(np.dstack([rgb.astype(np.uint8), alpha]), "RGBA")
    if height > CABINET_HEIGHT:
        picture = picture.resize((round(width * CABINET_HEIGHT / height), CABINET_HEIGHT), Image.LANCZOS)

    out = OUT / folder
    out.mkdir(parents=True, exist_ok=True)
    picture.save(out / f"{tag}.png")
    (out / f"{tag}_window.json").write_text(json.dumps(window) + "\n")


def import_symbols(machine, names, dry_run):
    path = DROP / f"{machine}_symbols.png"
    if not path.exists():
        print(f"  {path.name}: not drawn yet")
        return
    rgb = np.asarray(Image.open(path).convert("RGB")).astype(int)
    boxes = pictures(rgb)
    if len(boxes) != len(names):
        print(f"  {path.name}: found {len(boxes)} pictures, expected {len(names)}; skipped. "
              "Check every symbol stands clear of the others on plain magenta.")
        return
    tags = [f"{machine}_{name}" for name in names]
    print(f"{path.name}: {', '.join(tags)}")
    if dry_run:
        return
    out = OUT / "Symbols"
    out.mkdir(parents=True, exist_ok=True)
    for box, tag in zip(boxes, tags):
        cut_picture(rgb, box).save(out / f"{tag}.png")


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--dry-run", action="store_true", help="measure only; write nothing")
    args = parser.parse_args()
    if DROP.exists():
        for machine in CABINETS:
            import_cabinet(f"{machine}_cabinet", args.dry_run)
            import_cabinet(f"{machine}_cabinet_wide", args.dry_run, required=False)
        for machine, names in SYMBOL_SHEETS.items():
            import_symbols(machine, names, args.dry_run)
    else:
        print(f"No {DROP.relative_to(ROOT)}/ yet: no slot machines to bring in.")
    if POKER_DROP.exists():
        for machine in POKER_CABINETS:
            import_cabinet(f"{machine}_cabinet", args.dry_run, drop=POKER_DROP, folder="VideoPoker")
            import_cabinet(f"{machine}_cabinet_wide", args.dry_run, required=False, drop=POKER_DROP, folder="VideoPoker")
    else:
        print(f"No {POKER_DROP.relative_to(ROOT)}/ yet: no video poker machines to bring in.")


if __name__ == "__main__":
    main()
