"""Cut the pull tab pictures out of their drop-folder files and put them in the game.

Each picture under Images/PullTabs/ is one piece of a pull tab drawn flat on a backdrop
(grey, cream, dark wood). This makes the backdrop round it transparent, from the picture's
edges inwards, so the worn corners and the tab's thumb notch show what's behind them, and
writes it as Resources/PullTabs/<tag>.png under its tag (SOURCES): the ticket's face
(<game id>), a tab's cover (<game id>_tab) and the prize card (<game id>_card), as Art.PullTab
loads them. ArtImporter makes them sprites and nine-slices the card.

Symbols, once drawn, go under Images/PullTabs/Symbols/ on a transparent ground already and
are copied as they are to Resources/PullTabs/Symbols/<game id>_<symbol>.png.

    python3 tools/import_pulltabs.py             # cut and copy
    python3 tools/import_pulltabs.py --dry-run   # only report

Needs Pillow and NumPy.
"""

import argparse
import shutil
from collections import deque
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
DROP = ROOT / "Images" / "PullTabs"
OUT = ROOT / "game" / "Assets" / "Resources" / "PullTabs"

# Drop-folder file -> tag. The tags are PullTabGame.LastCall's id with Art.PullTab's suffixes.
SOURCES = {
    "lastcall.png": "lastcall",
    "lastcall_tab.png": "lastcall_tab",
    "lastcall_card.png": "lastcall_card",
}

# How far from the backdrop's colour a pixel may be and still count as backdrop.
TOLERANCE = 40


def backdrop_colour(rgb):
    """The backdrop, from a small patch in each corner: they're the one place it always shows."""
    k = 6
    corners = [rgb[:k, :k], rgb[:k, -k:], rgb[-k:, :k], rgb[-k:, -k:]]
    return np.median(np.concatenate([c.reshape(-1, 3) for c in corners]), axis=0)


def cut(rgb):
    """The picture on a clear ground: backdrop reached from the edges goes, and is cropped away."""
    ground = backdrop_colour(rgb)
    near = np.abs(rgb - ground).sum(2) < TOLERANCE
    if ground.max() - ground.min() < 12:
        # A grey backdrop is lit unevenly (lighter in one corner, darker in another) but stays
        # colourless, and the card stock never is: any grey reached from the edge is backdrop.
        spread = rgb.max(2) - rgb.min(2)
        shade = rgb.mean(2)
        near |= (spread < 16) & (np.abs(shade - ground.mean()) < 70)
    h, w = near.shape
    clear = np.zeros_like(near)
    queue = deque()
    for x in range(w):
        for y in (0, h - 1):
            if near[y, x] and not clear[y, x]:
                clear[y, x] = True
                queue.append((y, x))
    for y in range(h):
        for x in (0, w - 1):
            if near[y, x] and not clear[y, x]:
                clear[y, x] = True
                queue.append((y, x))
    while queue:
        y, x = queue.popleft()
        for ny, nx in ((y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1)):
            if 0 <= ny < h and 0 <= nx < w and near[ny, nx] and not clear[ny, nx]:
                clear[ny, nx] = True
                queue.append((ny, nx))

    # One pixel in from the backdrop, softened, so none of it rims the edge.
    edge = Image.fromarray(np.where(clear, 0, 255).astype(np.uint8))
    alpha = np.asarray(edge.filter(ImageFilter.MinFilter(3)).filter(ImageFilter.GaussianBlur(0.6)))
    rows, cols = np.where(alpha > 0)
    y0, y1, x0, x1 = rows.min(), rows.max() + 1, cols.min(), cols.max() + 1
    cleared = clear.mean()
    rgba = np.dstack([rgb.astype(np.uint8), alpha])[y0:y1, x0:x1]
    return Image.fromarray(rgba, "RGBA"), ground, cleared


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--dry-run", action="store_true", help="report only; write nothing")
    args = parser.parse_args()

    for path in sorted(DROP.glob("*.png")):
        if path.name not in SOURCES:
            print(f"  {path.name}: no entry in SOURCES, skipped")
    if not args.dry_run:
        OUT.mkdir(parents=True, exist_ok=True)

    for name, tag in SOURCES.items():
        path = DROP / name
        if not path.exists():
            print(f"  {name}: missing")
            continue
        rgb = np.asarray(Image.open(path).convert("RGB")).astype(int)
        picture, ground, cleared = cut(rgb)
        r, g, b = (int(v) for v in ground)
        print(f"{tag:16} {picture.width:5}x{picture.height:<5} backdrop ({r}, {g}, {b}), {cleared:.1%} cleared")
        if not args.dry_run:
            picture.save(OUT / f"{tag}.png")

    symbols = DROP / "Symbols"
    if symbols.exists():
        for path in sorted(symbols.glob("*.png")):
            print(f"Symbols/{path.name}")
            if not args.dry_run:
                (OUT / "Symbols").mkdir(parents=True, exist_ok=True)
                shutil.copyfile(path, OUT / "Symbols" / path.name)


if __name__ == "__main__":
    main()
