*Minor · Backwater · Kasia's Tap, some shifts Kasia's off, and Saturday nights with her*

## Look

A white woman in her late 20s, average build, neither thin nor heavy, long dark-blonde hair going light brown, worn loose, full round cheeks, lively eyes. A charcoal button-up shirt, collar open, sleeves rolled to the elbow, a brown leather bib apron, a white bar towel over one shoulder, dark jeans, brown work boots.

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Drawn** (Mike, 2026-12-19): `Images/Characters/sam.png`, sliced into the three poses below in `Resources/Poses`. To slice it again (`--keep-pale` protects the white towel):

```
python3 tools/slice_sheet.py Images/Characters/sam.png sam_neutral sam_jab sam_soft --pocket-match 0.6 --pocket-min 10 --grey-pockets 400 --keep-pale --out game/Assets/Resources/Poses
```

Her clothes are the bar's, the same as [Chris](#chris)'s and like [Kasia](#kasia)'s (Mike, 2026-12-19). Attach `Images/Characters/chris.png` along with the style reference, and start the message with: "The new character wears the same shirt, apron, towel, jeans and boots as the man in the attached sheet, cut to fit her. Don't copy his face or build."

**Settled** (Mike, 2026-12-19): her name (Samantha, called Sam), age, build, hair, cheeks, clothes and manner. **Proposed, not settled:** the poses.

**Sheet prompt** (16:9):

```
Full-body expression sheet: 3 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Sam: a white woman in her late 20s, average build, neither thin nor heavy, long dark-blonde hair going light brown, worn loose, full round cheeks, lively eyes. A charcoal button-up shirt, collar open, sleeves rolled to the elbow, a brown leather bib apron, a white bar towel over one shoulder, dark jeans, brown work boots.
Panels: 1) one hand on her hip, a crooked smirk, one eyebrow up; 2) leaning forward a little, one finger pointed at the viewer, a wide teasing grin; 3) arms loosely folded, looking off to one side with a small, real smile she's trying to hide.
```

**Look** (paste as `[CHARACTER]` in the single-pose prompt):

```
Sam: a white woman in her late 20s, average build, neither thin nor heavy, long dark-blonde hair going light brown, worn loose, full round cheeks, lively eyes. A charcoal button-up shirt, collar open, sleeves rolled to the elbow, a brown leather bib apron, a white bar towel over one shoulder, dark jeans, brown work boots.
```

| Pose tag | Pose line | Used for |
| --- | --- | --- |
| `sam_neutral` | one hand on her hip, a crooked smirk, one eyebrow up | Default; her hello and her stool |
| `sam_jab` | leaning forward a little, one finger pointed at the viewer, a wide teasing grin | A jab that lands; "Oh good, it's you." |
| `sam_soft` | arms loosely folded, looking off to one side with a small, real smile she's trying to hide | When she lets slip she likes you; when you come in tired |

## Role

Samantha, Sam to everyone (Mike, 2026-12-19). The third behind the bar at [Kasia's Tap](#kasias-tap) (Mike, 2026-12-19). She and [Chris](#chris) share the shifts [Kasia](#kasia) is off. Hers are the afternoons of Tuesday, Friday and Sunday (noon to 6:00 p.m.) and the evenings of Monday and Wednesday (6:00 p.m. to midnight). On Saturday night she works alongside Kasia until close: either might greet you, and you can ask for the other (Mike, 2026-12-19; which shifts proposed, Claude). She takes what you owe Kasia and writes it in her book, but only Kasia lends. She has no story, ties or codes.

She's spunky and always poking jabs at you, but deep down she likes you (Mike, 2026-12-19). It shows when she forgets to hide it: she tells you to get home safe, and then tells you not to laugh. The jabs are about your coat, your hair and your card playing, never about being broke or losing (Claude, 2026-12-19, proposed).

## In the prototype

Built (2026-12-19) in `kasias_tap.ink`: her hello (`sam_walk_in`), her stool (`sam_stool`), her goodbye and closing time. The lines are drafts.
