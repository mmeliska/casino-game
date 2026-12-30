"""Copy location art from the drop folder into the game as plates, renamed to their tags.

The art is drawn and dropped under Images/Locations/<place>/ with the names it was made
under (inside_night.png, outside_day_snow.png); the game wants each one under its plate
tag (kasia_bar_night.png, kasia_front_day_winter.png). SOURCES below is that mapping.
The files are copied as they are: the game imports them as sprites itself (ArtImporter).

    python3 tools/import_plates.py               # Images/    -> Resources/Plates
    python3 tools/import_plates.py --style alt   # ImagesAlt/ -> Resources/Styles/alt/Plates

A second art style's drop folder mirrors Images/ (ImagesAlt/ for "alt"), and only needs
the pictures redrawn so far: the game shows the base art for the rest (ArtStyles). Files
already up to date are left alone; a file with no entry in SOURCES is listed, so a new
picture gets its tag added here before it goes in. Run it with --dry-run to see what
would change.

The places in LAYERS don't go in as plates: the game shows them from the layers that
tools/make_window_views.py (or for Kasia's bar, tools/make_crowd.py) cuts out of these same
pictures, so run that when one is redrawn.
"""

import argparse
import filecmp
import shutil
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent

# Drop-folder path under Locations/ -> plate tag, or a list of tags for a picture that serves several.
SOURCES = {
    "millstone_lanes/inside_counter.png": "lanes_counter_night",
    "millstone_lanes/inside_lanes.png": "lanes_lanes_night",
    "millstone_lanes/inside_lanes_league.png": "lanes_league_night",
    "millstone_lanes/dice_background_landscape.png": "lanes_circle_night_wide",
    "millstone_lanes/dice_background_portrait.png": "lanes_circle_night",
    "millstone_lanes/outside_day.png": "lanes_front_day",
    "millstone_lanes/outside_day_rain.png": "lanes_front_day_rain",
    "millstone_lanes/outside_day_snow.png": "lanes_front_day_winter",
    "millstone_lanes/outside_night.png": "lanes_front_night",
    "millstone_lanes/outside_night_rain.png": "lanes_front_night_rain",
    "millstone_lanes/outside_night_snow.png": "lanes_front_night_winter",
    "millstone_lanes/outside_rear_lot_day.png": "lanes_backlot_day",
    "millstone_lanes/outside_rear_lot_day_rain.png": "lanes_backlot_day_rain",
    "millstone_lanes/outside_rear_lot_day_snow.png": "lanes_backlot_day_winter",
    "millstone_lanes/outside_rear_lot_night.png": "lanes_backlot_night",
    "millstone_lanes/outside_rear_lot_night_rain.png": "lanes_backlot_night_rain",
    "millstone_lanes/outside_rear_lot_night_snow.png": "lanes_backlot_night_winter",
    "starflare/bar.png": "flare_bar_night",
    "starflare/bar_closed.png": "flare_bar_night_decline",
    "starflare/floor.png": "flare_floor_night",
    "starflare/floor_closed.png": "flare_floor_night_decline",
    "starflare/inside_gus_office_day.png": "flare_office_day",
    "starflare/inside_gus_office_day_rain.png": "flare_office_day_rain",
    "starflare/inside_gus_office_day_snow.png": "flare_office_day_winter",
    "starflare/inside_gus_office_night.png": "flare_office_night",
    "starflare/inside_gus_office_night_rain.png": "flare_office_night_rain",
    "starflare/inside_gus_office_night_snow.png": "flare_office_night_winter",
    "starflare/lounge.png": "flare_lounge_night",
    "starflare/lounge_closed.png": "flare_lounge_night_covered",
    "starflare/outside_condemned.png": "flare_front_condemned",
    "starflare/outside_day.png": "flare_front_day",
    "starflare/outside_day_burned.png": "flare_burned_day",
    "starflare/outside_day_rain.png": "flare_front_day_rain",
    "starflare/outside_day_snow.png": "flare_front_day_winter",
    "starflare/outside_night.png": "flare_front_night",
    "starflare/outside_night_banner.png": "flare_front_night_banner",
    "starflare/outside_night_rain.png": "flare_front_night_rain",
    "starflare/outside_night_snow.png": "flare_front_night_winter",
    "starflare/outside_predawn_covered.png": "flare_front_dawn_covered",
    "starflare/outside_predawn_truck.png": "flare_front_dawn_flatbed",
    "bridge_head_fuel/backroom.png": "bridgehead_backroom_night",
    "bridge_head_fuel/inside_day.png": "bridgehead_store_day",
    "bridge_head_fuel/inside_day_rain.png": "bridgehead_store_day_rain",
    "bridge_head_fuel/inside_day_snow.png": "bridgehead_store_day_winter",
    "bridge_head_fuel/inside_night.png": "bridgehead_store_night",
    "bridge_head_fuel/inside_night_rain.png": "bridgehead_store_night_rain",
    "bridge_head_fuel/inside_night_snow.png": "bridgehead_store_night_winter",
    "bridge_head_fuel/outside_day.png": "bridgehead_forecourt_day",
    "bridge_head_fuel/outside_day_rain.png": "bridgehead_forecourt_day_rain",
    "bridge_head_fuel/outside_day_snow.png": "bridgehead_forecourt_day_winter",
    "bridge_head_fuel/outside_night.png": "bridgehead_forecourt_night",
    "bridge_head_fuel/outside_night_rain.png": "bridgehead_forecourt_night_rain",
    "bridge_head_fuel/outside_night_snow.png": "bridgehead_forecourt_night_winter",
    "kasias_tap/back_room_day.png": "kasia_backroom_day",
    "kasias_tap/back_room_night.png": "kasia_backroom_night",
    # The bar has no windows, so it's drawn by how busy it is, not the weather (Mike, 2026-12-12):
    # 1-2 by day, 2-4 on weeknights, 5-6 on Friday and Saturday nights. Picture 2 serves both.
    "kasias_tap/inside_1.png": "kasia_bar_day",
    "kasias_tap/inside_2.png": ["kasia_bar_day_2", "kasia_bar_night"],
    "kasias_tap/inside_3.png": "kasia_bar_night_2",
    "kasias_tap/inside_4.png": "kasia_bar_night_3",
    "kasias_tap/inside_5.png": "kasia_bar_night_weekend",
    "kasias_tap/inside_6.png": "kasia_bar_night_weekend_2",
    # After close, chairs up: the end of a shift (Mike, 2026-12-18). Scenes name it; the bar never picks it.
    "kasias_tap/inside_closed.png": "kasia_bar_night_closed",
    "kasias_tap/outside_day.png": "kasia_front_day",
    "kasias_tap/outside_day_rain.png": "kasia_front_day_rain",
    "kasias_tap/outside_day_snow.png": "kasia_front_day_winter",
    "kasias_tap/outside_night.png": "kasia_front_night",
    "kasias_tap/outside_night_rain.png": "kasia_front_night_rain",
    "kasias_tap/outside_night_snow.png": "kasia_front_night_winter",
    "kasias_tap/upstairs_wedding_day.png": "kasia_wedding_day",
    "kasias_tap/upstairs_wedding_night.png": "kasia_wedding_night",
    "prairie-queen/inside_bar.png": "pq_bar_night",
    "prairie-queen/inside_blackjack_table.png": "pq_table4_night",
    "prairie-queen/inside_day.png": "pq_salon_day",
    "prairie-queen/inside_day_rain.png": "pq_salon_day_rain",
    "prairie-queen/inside_floor_night.png": "pq_salon_night",
    "prairie-queen/inside_floor_rain.png": "pq_salon_night_rain",
    "prairie-queen/inside_night_snow.png": "pq_salon_night_winter",
    "prairie-queen/outside_day.png": "pq_landing_day",
    "prairie-queen/outside_day_rain.png": "pq_landing_day_rain",
    "prairie-queen/outside_day_snow.png": "pq_landing_day_winter",
    "prairie-queen/outside_deck_night.png": "pq_deck_night",
    "prairie-queen/outside_night.png": "pq_landing_night",
    "prairie-queen/outside_rain.png": "pq_landing_night_rain",
    "prairie-queen/outside_snow.png": "pq_landing_night_winter",
    "slackwater_motel/inside_office_day.png": "motel_office_day",
    "slackwater_motel/inside_office_day_rain.png": "motel_office_day_rain",
    "slackwater_motel/inside_office_day_snow.png": "motel_office_day_winter",
    "slackwater_motel/inside_office_night.png": "motel_office_night",
    "slackwater_motel/inside_office_night_rain.png": "motel_office_night_rain",
    "slackwater_motel/inside_office_night_snow.png": "motel_office_night_winter",
    "slackwater_motel/outside_day.png": "motel_lot_day",
    "slackwater_motel/outside_day_rain.png": "motel_lot_day_rain",
    "slackwater_motel/outside_day_snow.png": "motel_lot_day_winter",
    "slackwater_motel/outside_night.png": "motel_lot_night",
    "slackwater_motel/outside_night_rain.png": "motel_lot_night_rain",
    "slackwater_motel/outside_night_snow.png": "motel_lot_night_winter",
    "slackwater_motel/room_day.png": "motel_room_day",
    "slackwater_motel/room_day_rain.png": "motel_room_day_rain",
    "slackwater_motel/room_day_snow.png": "motel_room_day_winter",
    "slackwater_motel/room_night.png": "motel_room_night",
    "slackwater_motel/room_night_rain.png": "motel_room_night_rain",
    "slackwater_motel/room_night_snow.png": "motel_room_night_winter",
}


# Views the game shows in layers (Mike, 2026-12-24), and when: with the weather moving (RoomWindow.cs;
# a clear day outdoors has nothing to move, so that's still a plate), or the crowd in pieces (RoomCrowd.cs).
WEATHER = ["day_rain", "day_winter", "night_rain", "night_winter"]
LAYERS = {
    "motel_office": ["day", "night"] + WEATHER,
    "motel_room": ["day", "night"] + WEATHER,
    "bridgehead_store": ["day", "night"] + WEATHER,
    "bridgehead_forecourt": WEATHER,
    "motel_lot": WEATHER,
    "pq_landing": WEATHER,
    "kasia_front": WEATHER,
    "flare_front": WEATHER,
    "lanes_front": WEATHER,
    "lanes_backlot": WEATHER,
    "kasia_bar": ["day", "day_2", "night", "night_2", "night_3", "night_weekend", "night_weekend_2", "night_closed"],
}
IN_LAYERS = {f"{view}_{when}" for view, whens in LAYERS.items() for when in whens}


def painting(tag):
    """The picture in Images/ that a plate tag is drawn in."""
    for key, tags in SOURCES.items():
        if tag == tags or isinstance(tags, list) and tag in tags:
            return ROOT / "Images/Locations" / key
    raise KeyError(tag)


def folders(style):
    resources = ROOT / "game/Assets/Resources"
    if style == "base":
        return ROOT / "Images/Locations", resources / "Plates"
    return ROOT / f"Images{style.capitalize()}/Locations", resources / f"Styles/{style}/Plates"


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--style", default="base", help="art style: base (Images/) or e.g. alt (ImagesAlt/)")
    parser.add_argument("--dry-run", action="store_true", help="say what would change without copying")
    args = parser.parse_args()

    source, target = folders(args.style)
    if not source.is_dir():
        raise SystemExit(f"No drop folder at {source.relative_to(ROOT)}")

    copied = unchanged = layered = 0
    unmapped = []
    for path in sorted(source.rglob("*.png")):
        key = path.relative_to(source).as_posix()
        tags = SOURCES.get(key)
        if tags is None:
            unmapped.append(key)
            continue
        for tag in [tags] if isinstance(tags, str) else tags:
            if tag in IN_LAYERS:
                layered += 1
                continue
            dest = target / f"{tag}.png"
            if dest.exists() and filecmp.cmp(path, dest, shallow=False):
                unchanged += 1
                continue
            print(f"{'would copy' if args.dry_run else 'copied'}  {key}  ->  {dest.relative_to(ROOT)}")
            if not args.dry_run:
                dest.parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(path, dest)
            copied += 1

    print(f"{copied} {'to copy' if args.dry_run else 'copied'}, {unchanged} already up to date.")
    if layered:
        print(f"{layered} are shown in layers: if you redrew one, run tools/make_window_views.py, or tools/make_crowd.py for Kasia's bar.")
    if unmapped:
        print("No plate tag in SOURCES for (add one to bring it in):")
        for key in unmapped:
            print(f"  Locations/{key}")


if __name__ == "__main__":
    main()
