"""Bring the games' icons from the drop folder into the game.

Each picture under Images/Icons/ is one game's icon on a transparent background, drawn large
(about 1254 pixels square). This scales each down to SIZE and writes it under its own name as

    game/Assets/Resources/GameIcons/<name>.png

which Art.GameIcon loads by that name for the Games menu's tiles (GamesMenu). Every .png in
the folder is copied; a new game's icon needs no change here.

    python3 tools/import_icons.py

Needs Pillow.
"""

from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
DROP = ROOT / "Images" / "Icons"
OUT = ROOT / "game" / "Assets" / "Resources" / "GameIcons"

# A tile shows its icon about 170 units square (1080 across the short side); twice that keeps
# it sharp on a large phone, and the importer gives it mipmaps for the way down.
SIZE = 384


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    for source in sorted(DROP.glob("*.png")):
        image = Image.open(source).convert("RGBA")
        image.thumbnail((SIZE, SIZE), Image.LANCZOS)
        target = OUT / source.name
        image.save(target, optimize=True)
        print(f"{source.name} -> {target.relative_to(ROOT)} ({image.width}x{image.height})")


if __name__ == "__main__":
    main()
