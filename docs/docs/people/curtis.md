*Minor · Backwater · the Slack Water Motel desk, Tuesday to Saturday nights*

## Look

A white man in his mid-30s, heavyset, with a soft belly and slightly slumped shoulders, sandy-brown hair pulled back in a low ponytail with loose strands, a short, scruffy beard, dark circles under kind eyes. A navy blue work shirt, worn open, sleeves rolled to the elbow, a small screwdriver in the chest pocket, over a dark grey T-shirt, worn grey jeans, scuffed tan work boots.

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Drawn** (Mike, 2026-12-19): `Images/Characters/curtis.png`, sliced into the three poses below in `Resources/Poses`. Redrawn by Mike and sliced again the same day, the last time with a navy blue shirt instead of mustard; the prompt below matches the drawing. To slice it again:

```
python3 tools/slice_sheet.py Images/Characters/curtis.png curtis_neutral curtis_careful curtis_puzzled --wisp 20 --grey-pockets 400 --pocket-min 10 --pocket-match 0.55 --out game/Assets/Resources/Poses
```

The radio is a prop on the desk, never in his hands.

**Settled** (Mike, 2026-12-19): he's in his 30s, heavyset and slightly worn down, with a ponytail and a navy blue shirt. **Proposed, not settled:** everything else.

**Sheet prompt** (16:9):

```
Full-body expression sheet: 3 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Curtis: a white man in his mid-30s, heavyset, with a soft belly and slightly slumped shoulders, sandy-brown hair pulled back in a low ponytail with loose strands, a short, scruffy beard, dark circles under kind eyes. A navy blue work shirt, worn open, sleeves rolled to the elbow, a small screwdriver in the chest pocket, over a dark grey T-shirt, worn grey jeans, scuffed tan work boots.
Panels: 1) hands in his front pockets, a tired, friendly half-smile; 2) both palms out, alarmed, asking for care; 3) scratching the back of his head, frowning down at the floor.
```

**Look** (paste as `[CHARACTER]` in the single-pose prompt):

```
Curtis: a white man in his mid-30s, heavyset, with a soft belly and slightly slumped shoulders, sandy-brown hair pulled back in a low ponytail with loose strands, a short, scruffy beard, dark circles under kind eyes. A navy blue work shirt, worn open, sleeves rolled to the elbow, a small screwdriver in the chest pocket, over a dark grey T-shirt, worn grey jeans, scuffed tan work boots.
```

| Pose tag | Pose line | Used for |
| --- | --- | --- |
| `curtis_neutral` | hands in his front pockets, a tired, friendly half-smile | Default; his hello |
| `curtis_careful` | both palms out, alarmed, asking for care | "Don't lean on that side, please." |
| `curtis_puzzled` | scratching the back of his head, frowning down at the floor | The spare screw; the lost spring |

## Role

The third in the desk's rotation at the [Slack Water](#slack-water) (Mike, 2026-12-19). About 40 hours a week (Mike, 2026-12-19): Tuesday to Saturday nights, 10:00 p.m. to 6:00 a.m., while [Dot](#dot) sleeps (swapped with [Doreen](#doreen)'s, Mike, 2026-12-19; the times proposed, Claude). He has no story, ties or codes.

**Proposed** (Claude, 2026-12-19): the desk is his second job. He takes old radios apart and always has one screw left over.

## In the prototype

Built (2026-12-19) in `slack_water.ink` (`office.curtis_desk`). The lines are drafts.
