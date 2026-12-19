*Minor · Backwater · Kasia's Tap, some shifts Kasia's off, and Friday nights with her*

## Look

A white man in his mid-30s, broad-shouldered, thick dark brown hair swept back, a full, neat dark beard. A charcoal button-up shirt, collar open, sleeves rolled to the elbow, a brown leather bib apron, a white bar towel over one shoulder, dark jeans, brown work boots.

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Drawn** (Mike, 2026-12-19): `Images/Characters/chris.png`, sliced into the three poses below in `Resources/Poses`. To slice it again (`--keep-pale` protects the white towel):

```
python3 tools/slice_sheet.py Images/Characters/chris.png chris_neutral chris_stuck chris_laugh --pocket-match 0.6 --pocket-min 10 --grey-pockets 400 --keep-pale --out game/Assets/Resources/Poses
```

He began as the bearded bartender painted into the three busiest pictures of the bar; they've been redrawn without him, so he's never in the background and the foreground at once (Mike, 2026-12-19). To draw him again, attach `Images/Characters/chris.png` along with the style reference, and start the message with: "The man in the attached sheet is this character. Keep his face, hair, beard and clothes."

**Sheet prompt** (16:9):

```
Full-body expression sheet: 3 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Chris: a white man in his mid-30s, broad-shouldered, thick dark brown hair swept back, a full, neat dark beard. A charcoal button-up shirt, collar open, sleeves rolled to the elbow, a brown leather bib apron, a white bar towel over one shoulder, dark jeans, brown work boots.
Panels: 1) arms relaxed at his sides, an easy, friendly smile; 2) one hand rubbing his beard, eyes up, trying to think of a word; 3) arms folded, laughing at his own joke.
```

**Look** (paste as `[CHARACTER]` in the single-pose prompt):

```
Chris: a white man in his mid-30s, broad-shouldered, thick dark brown hair swept back, a full, neat dark beard. A charcoal button-up shirt, collar open, sleeves rolled to the elbow, a brown leather bib apron, a white bar towel over one shoulder, dark jeans, brown work boots.
```

| Pose tag | Pose line | Used for |
| --- | --- | --- |
| `chris_neutral` | arms relaxed at his sides, an easy, friendly smile | Default; his hello and his stool |
| `chris_stuck` | one hand rubbing his beard, eyes up, trying to think of a word | The crossword |
| `chris_laugh` | arms folded, laughing at his own joke | The regulars; seeing you out |

## Role

A bartender at [Kasia's Tap](#kasias-tap) (Mike, 2026-12-19). He and [Sam](#sam) share the shifts [Kasia](#kasia) is off. His are the afternoons of Wednesday and Saturday (noon to 6:00 p.m.) and the evenings of Thursday and Sunday (6:00 p.m. to midnight). On Friday night he works alongside Kasia until close: either might greet you, and you can ask for the other (Mike, 2026-12-19; which shifts proposed, Claude). He takes what you owe her and writes it in her book, but only Kasia lends. He has no story, ties or codes.

**Proposed** (Claude, 2026-12-19): he does the newspaper crossword and is always stuck on nine down.

## In the prototype

Built (2026-12-19) in `kasias_tap.ink`: his hello (`chris_walk_in`), his stool (`chris_stool`), his goodbye and closing time. The lines are drafts.
