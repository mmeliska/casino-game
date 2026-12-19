*Minor · Backwater · Millstone Lanes front desk, mornings or nights (he and Kristi swap each day)*

## Look

Male, at the Lanes' front desk (Mike, 2026-12-02). As drawn (Mike, 2026-12-02): early 60s, white, heavyset, bald, a grey horseshoe moustache, reading glasses on a cord, a brick-red Lanes polo under an open grey cardigan, tan slacks, his own two-tone bowling shoes.

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). Every pose is full body and standing, facing the viewer or turned toward the viewer's left (the character's own right), with nothing in the hands; anything a character holds is an insert (Mike, 2026-10-30). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Drawn** (Mike, 2026-12-02): `Images/Characters/jeff.png`, sliced into the three poses below in `Resources/Poses` (drawn in the alt style, now the only style). The drawing gave him a bald head and a grey horseshoe moustache rather than the prompt's horseshoe of hair. Redrawn by Mike and sliced again on 2026-12-05; the cardigan came out a dark brown-grey. To slice it again (the last four options clear the gaps by his arms and the floor shadow):

```
python3 tools/slice_sheet.py Images/Characters/jeff.png jeff_neutral jeff_story jeff_wince --pocket-min 40 --pocket-match 0.5 --floor-shadow 60 --slivers-below 285 --out game/Assets/Resources/Poses
```

**Sheet prompt** (16:9, desk outfit):

```
Full-body expression sheet: 3 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Jeff: a heavyset white man in his early 60s, a grey horseshoe of hair around a bald crown, a ruddy round face, reading glasses hanging on a cord at his chest. A brick-red polo shirt with a small bowling-pin logo, an open grey cardigan over it, tan slacks, worn brown bowling shoes.
Panels: 1) hands on his hips, a big friendly grin; 2) one open hand raised mid-story, eyebrows up, telling you something at length; 3) a wince, one hand rubbing the back of his neck.
```

**Look** (paste as `[CHARACTER]` in the single-pose prompt):

```
Jeff: a heavyset white man in his early 60s, a grey horseshoe of hair around a bald crown, a ruddy round face, reading glasses hanging on a cord at his chest. A brick-red polo shirt with a small bowling-pin logo, an open grey cardigan over it, tan slacks, worn brown bowling shoes.
```

| Pose tag | Pose line | Used for |
| --- | --- | --- |
| `jeff_neutral` | hands on his hips, a big friendly grin | Default, at the desk |
| `jeff_story` | one open hand raised mid-story, eyebrows up | Averages, the lanes' history, anything to change the subject |
| `jeff_wince` | a wince, one hand rubbing the back of his neck | "Ope." Bad news, or a question he won't answer |

## Role

One of the two clerks at the Millstone Lanes front desk; Kristi is the other (Mike, 2026-12-02). They are never on together. The day splits into two back-to-back shifts, morning and night, and they swap every day: whoever closed last night opens this morning (Mike, 2026-12-02). With a seven-day week, league night falls to each of them every other Tuesday.

Whoever's on shift runs the counter: the lane fee, rental shoes, and the balls and shoes for sale (Mike, 2026-12-02). Juan isn't behind it; he's under a pinsetter or out on the floor, and you go find him.

He is a functional NPC with a portrait and no story, ties or codes, like [Troy](#troy) (Mike, 2026-12-02).

**Proposed** (Claude, 2026-12-02): a retired city bus driver who bowled in the Tuesday league for thirty years until his knee gave out; he works the desk for the company and free lane time. He knows every league average and how the lanes are running, and wants to tell you. He knows the late game is out back and has never once said so.

## In the prototype

Built (Claude, 2026-12-02): walking in to the Lanes plays the greeting of whoever's on shift, at the counter (`desk_jeff`, `desk_kristi` in `millstone_lanes.ink`): an introduction the first time, then a line by the weather, your shoes and whether you've bowled. The shift changes at 4 p.m. (proposed).

## Voice

**Proposed** (Claude, 2026-12-02): chatty and warm, long sentences, a story for everything. Averages, oil, which lane is running how, who bowled what in some year you weren't alive. Never mentions the late game or the back lot. Lies by changing the subject to bowling.

### Voice sheet (proposed, Claude, 2026-12-02)

| Rhythm | Says / never says | Lies by | Sample line |
| --- | --- | --- | --- |
| Chatty and warm; runs long; "ope" when caught out | Averages, the oil, lane history; never says anything about the back lot | Changing the subject to bowling | "Ope, size ten? Here. Lane four's running nice tonight." / Asked about out back: "Out back? Just the dumpster. Now, lane two, there's a story." |
