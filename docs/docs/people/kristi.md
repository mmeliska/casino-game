*Minor · Backwater · Millstone Lanes front desk, mornings or nights (she and Jeff swap each day)*

## Look

Female, at the Lanes' front desk (Mike, 2026-12-02). As drawn (Mike, 2026-12-02): early 30s, Black, slim, braids up in a high bun, a pencil behind her ear, small gold hoops, a brick-red Lanes polo, black jeans, white canvas high-tops.

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). Every pose is full body and standing, facing the viewer or turned toward the viewer's left (the character's own right), with nothing in the hands; anything a character holds is an insert (Mike, 2026-10-30). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Drawn** (Mike, 2026-12-02): `Images/Characters/kristi.png`, sliced into the three poses below in `Resources/Poses` (drawn in the alt style, now the only style). Her `kristi_sizing` pose came out hands in pockets, head tilted, looking down at you. Redrawn by Mike and sliced again on 2026-12-05, the same three poses. To slice it again:

```
python3 tools/slice_sheet.py Images/Characters/kristi.png kristi_neutral kristi_sizing kristi_flat --pocket-min 10 --pocket-match 0.5 --grey-pockets 400 --slivers-below 250 --floor-shadow 90 --out game/Assets/Resources/Poses
```

**Sheet prompt** (16:9, desk outfit):

```
Full-body expression sheet: 3 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Kristi: a slim Black woman in her early 30s, dark brown skin, box braids pulled up in a high bun, small gold hoop earrings, a pen tucked behind one ear, a quick, sharp look. A brick-red polo shirt with a small bowling-pin logo, black jeans, white canvas sneakers.
Panels: 1) arms folded, a quick half-smile; 2) head tilted, glancing down toward the viewer's feet, sizing them up; 3) one hand on her hip, a flat, patient look.
```

**Look** (paste as `[CHARACTER]` in the single-pose prompt):

```
Kristi: a slim Black woman in her early 30s, dark brown skin, box braids pulled up in a high bun, small gold hoop earrings, a pen tucked behind one ear, a quick, sharp look. A brick-red polo shirt with a small bowling-pin logo, black jeans, white canvas sneakers.
```

| Pose tag | Pose line | Used for |
| --- | --- | --- |
| `kristi_neutral` | arms folded, a quick half-smile | Default, at the desk |
| `kristi_sizing` | head tilted, glancing down toward the viewer's feet (drawn: hands in her pockets) | Your first rental: guessing your shoe size |
| `kristi_flat` | one hand on her hip, a flat, patient look | "Juan's out." Casuals, and questions she won't answer |

## Role

One of the two clerks at the Millstone Lanes front desk; Jeff is the other (Mike, 2026-12-02). They are never on together. The day splits into two back-to-back shifts, morning and night, and they swap every day: whoever closed last night opens this morning (Mike, 2026-12-02). With a seven-day week, league night falls to each of them every other Tuesday.

Whoever's on shift runs the counter: the lane fee, rental shoes, and the balls and shoes for sale (Mike, 2026-12-02). Juan isn't behind it; he's under a pinsetter or out on the floor, and you go find him.

She is a functional NPC with a portrait and no story, ties or codes, like [Troy](#troy) (Mike, 2026-12-02).

**Proposed** (Claude, 2026-12-02): she keeps the desk running the way Juan keeps the machines running, and handles the casuals he can't stand. She knows people by their shoe size before their name, and remembers yours after the first rental. A textbook lives under the counter for the slow hours. At the last frame she locks the front door and goes home; what happens out back is Juan's.

## In the prototype

Built (Claude, 2026-12-02): walking in to the Lanes plays the greeting of whoever's on shift, at the counter (`desk_jeff`, `desk_kristi` in `millstone_lanes.ink`): an introduction the first time, then a line by the weather, your shoes and whether you've bowled. The shift changes at 4 p.m. (proposed).

## Voice

**Proposed** (Claude, 2026-12-02): quick and short, warm underneath. Fees, sizes, lane numbers, house rules. Never talks about the late game. Lies by saying Juan's out when he's under a pinsetter.

### Voice sheet (proposed, Claude, 2026-12-02)

| Rhythm | Says / never says | Lies by | Sample line |
| --- | --- | --- | --- |
| Quick and short; warm underneath | Fees, sizes, lane numbers, the rules; never says anything about the back lot | "Juan's out." | "Nine and a half, right? Lane two. Spray them when they come back." / Asked about out back: "That's Juan's. I lock the front at ten." |
