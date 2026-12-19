*Minor · Backwater · the Slack Water Motel desk, Thursday to Saturday afternoons and evenings, Sunday and Monday nights*

## Look

A Black woman in her mid-20s, tall and slim, natural curls in a loose puff on top of her head, bright, tired eyes, round wire glasses. An oversized plum cardigan over a plain cream T-shirt, faded black jeans, worn white sneakers.

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Drawn** (Mike, 2026-12-19): `Images/Characters/doreen.png`, sliced into the three poses below in `Resources/Poses`. To slice it again:

```
python3 tools/slice_sheet.py Images/Characters/doreen.png doreen_neutral doreen_reciting doreen_tired --wisp 20 --grey-pockets 400 --pocket-min 10 --out game/Assets/Resources/Poses
```

Her flash cards are never in her hands here; they're a prop on the desk.

**Settled** (Mike, 2026-12-19): she's young, a grad student. **Proposed, not settled:** everything else.

**Sheet prompt** (16:9):

```
Full-body expression sheet: 3 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Doreen: a Black woman in her mid-20s, tall and slim, natural curls in a loose puff on top of her head, bright, tired eyes, round wire glasses. An oversized plum cardigan over a plain cream T-shirt, faded black jeans, worn white sneakers.
Panels: 1) hands clasped in front of her, a small, wry smile; 2) one finger raised, eyes up, reciting from memory; 3) stifling a yawn behind one hand, eyes half closed.
```

**Look** (paste as `[CHARACTER]` in the single-pose prompt):

```
Doreen: a Black woman in her mid-20s, tall and slim, natural curls in a loose puff on top of her head, bright, tired eyes, round wire glasses. An oversized plum cardigan over a plain cream T-shirt, faded black jeans, worn white sneakers.
```

| Pose tag | Pose line | Used for |
| --- | --- | --- |
| `doreen_neutral` | hands clasped in front of her, a small, wry smile | Default; her hello |
| `doreen_reciting` | one finger raised, eyes up, reciting from memory | The flash cards |
| `doreen_tired` | stifling a yawn behind one hand, eyes half closed | When you come in tired; what's new |

## Role

One of the desk clerks at the [Slack Water](#slack-water) (Mike, 2026-12-19), about 40 hours a week (Mike, 2026-12-19): 2:00 to 10:00 p.m. Thursday to Saturday, after [Dot](#dot), and Sunday and Monday nights, 10:00 p.m. to 6:00 a.m. (swapped with [Curtis](#curtis)'s, Mike, 2026-12-19; the times proposed, Claude). Her hello and good night change with the hour. Dot's questions and hints wait for Dot. She's a student who works the desk while she goes through grad school (Mike, 2026-12-19). She has no story, ties or codes.

**Proposed** (Claude, 2026-12-19): her field is freshwater biology, and she tries her flash cards on you. Everything on them is a real lake fact.

## In the prototype

Built (2026-12-19) in `slack_water.ink` (`office.night_desk`). The lines are drafts.
