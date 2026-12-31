## The table screen

You sit at blackjack in the seat, looking across the felt at the dealer (Mike, 2026-11-30). Each table is **one picture**: the room and the table together, seen from your seat, with no people, so the light and the perspective agree (Mike, 2026-11-30; it replaced a separate felt keyed over the place's plate, which never matched the room). On top of it:

1. **The dealer**: their pose, standing in the picture and cut off at the far rail's line, so they read as standing behind the table; or painted into the picture itself, as Rosa is (see "A dealer painted in" below). Rosa deals her own table. A table with no dealer drawn yet has an empty rail.
2. **The game's pieces**: the cards, lying on the felt (see "The cards" below), each hand's total beside it, your chip and stake in the betting circle, what just happened in a box on the far rail, the header, and the buttons.

**The far rail is straight.** The dealer's side of a blackjack table is its straight edge and the players sit round the curve, so from your seat the far rail runs level across the middle of the picture, and the dealer is cut off along that line. Rosa's round card table keeps a curve, flattest where she stands.

**Pictures swap without moving a card.** Every table's picture is drawn to one template, and the game deals to the template's spots, measured as fractions of the picture's bottom 16:9: the dealer's cards just in front of the far rail, the printed arc across the middle, your cards below it, the betting circle in front of you. A picture that comes out a little off can have a spot, or the far rail's line, nudged for that table alone.

**Landscape** shows the picture's whole width, with the header in the top-right corner, clear of the dealer, and a **bar of controls** along the bottom, a rounded glass panel with a teal edge like the header (Mike, 2026-12-01): on the left, a button for each of the table's chips (+$1, +$5, +$25) and Clear, which takes the bet back to the minimum; in the middle, your bet after a chip-stack icon; on the right, centred, Deal, or Hit, Stand, Double and Split, each an icon before its name; while the dealer offers insurance, Insurance and No insurance take the chip buttons' place on the left (the chips do nothing during a hand) and the actions fade until you've answered (Mike, 2026-12-01); at a $1 bet, whose insurance can't be halved in whole dollars, the Insurance button shows faded, reading "Insurance needs $2 bet", until you first act (Mike, 2026-12-01); and across the top of all three, the table's limits (and Rosa's rules, since her felt has none). Deal and Hit are edged in coral. Controls you can't press fade. What just happened (a win, a loss, a fresh shoe, insurance offered) pops up over the felt just above the bar (in landscape at its left, clear of your cards) and fades after a few seconds; being broke stays up. Each hand's total is on the felt beside its cards and in its window, so the bar doesn't repeat them. A thin rule runs across the bar under the limits, above the three parts (Mike, 2026-12-01). A screen too narrow for the row (portrait, or an iPad) stacks the bar: the limits, the bet, the chips, the play. Portrait's buttons, bet and type are bigger, for a thumb, and the table gives up the height (Mike, 2026-12-01). The picture runs down under the bar, which hides only the near rail; the betting circle sits just above it. No chips are drawn on the felt: your bet is in the middle of the bar (Mike, 2026-12-01). The dealer's cards are dealt on the felt in front of them, and shown again, flat and easy to read, in a **dealer's hand window** in the top-left corner (under the header in portrait), as in the reference, and your hand in a **your hand window** right below it (Mike, 2026-12-01). A window shows each card once it's out of the shoe, turns the hole card as it turns on the felt, and holds the hand's total, counting only what's face up (the dealer's upcard alone while the hole card is down; yours say "soft"), as well as beside the cards on the felt; at Rosa's table both totals sit in a column just past her hand, clear of it (Mike, 2026-12-01). After a split yours has a row per hand, titled "Your hands", the one you're playing edged in gold. Both are hidden until the first deal. **Portrait** shows the picture's centre column, bigger, above a band of controls along the bottom, with the header across the top; the shoe and the discard tray outside the column are cut off (Mike, 2026-11-30). On a screen too short for both, the table drops (losing only the near rail, never the betting circle) or shrinks, so the dealer always has at least a fifth of the screen above the rail. ChatGPT's 3:2 picture has more room above the 16:9, which tall phones show; above that it fades to dark behind the header.

**The rules are lettered by the game, not drawn.** The pictures are drawn with the printed arc blank (no lettering in art; see [Plate prompts](#plates)), and the game letters "Blackjack pays 3 to 2" and "Dealer must stand on soft 17" along it from the rules the table actually plays, in the table's print colour. Rosa's card table is a home game with no printing, so her rules sit under your bet instead.

**Variants are their own pictures.** The room no longer follows the hour or the story on its own, so a table that changes gets another picture, made from its base picture as a reference like a plate's variants: the Flare after the notice is `table_flare_decline`. A table missing its variant shows its base picture.

**Until a picture is drawn** the table shows the place's own plate behind a plain felt in its colour, with wooden rails and a faint betting circle, so a table can be built before its art.

Proposed, to tune by eye: the spots, sizes and colours, the dealer's scale (the felt's height, cut at 42% of the pose), and the portrait band.

## The cards

The cards are one deck, the same at every table and anywhere else a card is shown (Mike, 2026-12-01): traditional casino cards on warm ivory stock with a soft paper grain and a little wear at the edges, deep crimson hearts and diamonds, near-black clubs and spades, large serif indices in opposite corners so they read on a phone, the standard pip layouts, woodcut-coloured double-ended courts, a fancier ace of spades, and a burgundy and ivory back with a fine lattice and a medallion. 2.5 by 3.5, corners only slightly rounded. They're drawn by `tools/make_deck.py` into one atlas (`Resources/Cards/deck.png`), with no light or shadow painted in.

**They lie on the felt.** Each card is drawn as a four-sided shape in the picture's perspective, not a flat rectangle: smaller and flatter further off, its far edge a touch narrower than its near one, its face, edge and shadows all projected together. The perspective comes from the table's spots: how much smaller the dealer's cards are than yours fixes how fast the felt recedes, and how squashed a ring painted on the felt looks (measured on the picture) fixes how steeply it tilts. The real tilt of a painted felt squashes a card too flat to read, so each table says how much of it a card takes (Rosa's: a little over half), and no card is drawn flatter than 60% of its height. The dealer's cards are a little smaller and flatter than yours.

**They're lit by the room.** Each table gives the cards its light: a tint and brightness (Rosa's lamp is warm and dim), a pool that falls off towards the felt's edges, a tight contact shadow right along each card's edge and a soft one cast a little away from the lamp, and the card's edge showing as a thin darker line along its near side. Nothing glows or floats.

**They're dealt.** Cards slide out of the shoe one after another, yours and the dealer's in turn, turning face up as they land, and settle on their spot a little off true, as a dealer's hand leaves them. The hole card turns over where it lies, rolled low along the felt, before the dealer draws. A hand re-centres as it grows, sliding its cards along; past three cards they overlap, each corner still showing. After a split the second card slides to its own hand, and split hands spread apart if they'd crowd each other's totals. When the next round is dealt, the last one's cards are swept into the discard tray. On a phone set to reduce motion the cards are simply there. Every movement is a quarter to a third of a second, eased to a stop, with no bounce or spin.

The shoe's mouth and the tray are spots on each table, like the cards' (on Rosa's, her wooden shoe and her glass box). Proposed, to tune by eye: Rosa's light, the share of the tilt, the sizes and the timings.

## Dealers at the table

A dealer gets a **table pose** of their own (Mike, 2026-11-30), drawn for the table the way the reference shows it: from the waist up, leaning in a little, forearms forward and hands resting on the table's edge. The picture's bottom edge *is* the table's edge: the game stands it on the far rail, over the felt, with the hands just past the rail, at about the height of the room above the table, so the dealer looks close and the right size. Their scene poses stay full-length for scenes; a dealer with no table pose yet stands in the picture in their scene pose, cut off at the rail, which looks smaller and farther away.

It's an exception to the portrait rule that every pose is full-body and standing: the table pose is game art, used only at the table. Tag: `<character>_table` (`rosa_table`).

**Four expressions** (Mike, 2026-11-30), drawn on one sheet so they share a canvas and the hands stay put when they swap. The table picks one from what it knows, never the story; any not drawn shows the first.

| Tag | Expression | When |
| --- | --- | --- |
| `<character>_table` | calm, watching you | While you bet |
| `<character>_table_cards` | eyes down on the table | While a hand is played |
| `<character>_table_teaching` | one hand turned palm-up, explaining | While a teacher coaches over the table |
| `<character>_table_nod` | the faintest approving look | After you win a hand, until the next deal |

**Making one.** In ChatGPT, attach the character's approved pose sheet (in the art style it's for) and the Dot proof of concept, paste the sheet prompt with the character's look line from their page in place of `[CHARACTER]`, and ask for a **landscape** picture. Cut it out with the slicer, tags left to right; Rosa's alt sheet needed these options (its panels sit on a white page, and the shade between her arms and her vest is darker than the panels' grey):

`python3 tools/slice_sheet.py Images/Characters/rosa_table.png rosa_table rosa_table_cards rosa_table_teaching rosa_table_nod --out game/Assets/Resources/Poses --white-border --pocket-match 0.55 --grey-pockets 400 --pocket-min 10 --wisp 20 --tolerance 54`

(The alt style is now the only one, so its sheets live in `Images/` and its poses in `Resources/Poses`; Mike, 2026-12-02.)

```
Waist-up expression sheet: 4 poses of one person side by side, each in its own evenly spaced panel with clear gaps, no overlap, all the same size and framing. In every panel they stand behind a card table, seen from a seated player's eye level: leaning in a little, shoulders square, forearms forward, both hands resting flat on the table's edge. The bottom edge of the picture is the table's edge: every body is cut off there at the waist, hands right on it. Don't draw the table, cards or chips. [CHARACTER]
Panels: 1) calm, watching the viewer; 2) eyes down on the table; 3) one hand turned palm-up, explaining, patient; 4) the faintest approving look, one eyebrow up.
Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic proportions. Flat light-grey background. No text.
```

**Checking one:** the face and outfit match the pose sheet; the hands sit at the same height in every panel; the bodies are cut straight across the bottom, with no table, cards or legs drawn; both hands whole (generators add fingers); the background flat grey all round.

**Drawn:** Rosa's alt sheet (Mike, 2026-11-30). Two slivers of shade stay beside her right arm in the last two poses; at the table they read as shadow. Superseded the same day: laid over the table she still looked too small, so she's painted into her table instead (below), and the sheet isn't used.

### A dealer painted in

A dealer can be painted into the table's picture instead (Mike, 2026-11-30): Rosa, who looked too small as a pose laid over her table however it was scaled. One picture per expression, the same four as above: `table_rosa` (watching), `table_rosa_cards`, `table_rosa_teaching` and `table_rosa_nod`. The game swaps the whole picture as the moment changes, and there's no separate dealer.

**Making them**, in one ChatGPT chat, so the first picture stays the reference:

1. **The table with the dealer in it.** Attach the table's picture and the dealer's pose sheet, and paste:

```
Put the woman from the second picture into the first picture, standing behind the middle of the card table as its dealer. Keep the first picture exactly as it is, the same size and shape: the same table, felt, far edge, near rail, worn ring, burn, coffee ring, tray, shoe, room, light and camera. Change nothing but adding her.
Use her first pose: calm, watching the viewer, leaning in a little, shoulders square, forearms forward, both hands resting flat on the felt just in front of the table's far edge. Her body is hidden below the waist by the table. She is centred left to right and big in the picture, close to the viewer: the top of her hair near the top edge of the picture, her shoulders spanning about a quarter of the picture's width. The room's light falls on her the way it falls on the table, with her hands casting soft shadows on the felt.
Same face, hair with the pencil, white shirt and black vest with the frayed patch as the second picture, in the first picture's art style. No other people, no cards, no chips, no text.
```

2. **Each other expression**, as an edit of that picture (attach it):

```
Keep this picture exactly as it is. Change only her face: eyes down on the felt in front of her, reading the table, expressionless. Same pose, same hands, same position and size; nothing else moves.
```

```
Keep this picture exactly as it is. Change only her right hand (on the viewer's left) and her face: that hand lifts off the felt and turns palm-up toward the viewer, explaining, patient, her eyes on the viewer. Her other hand stays flat on the felt. Same position and size; nothing else moves.
```

```
Keep this picture exactly as it is. Change only her face: the faintest approving look at the viewer, one eyebrow up, the corner of her mouth just lifting. Same pose, same hands, same position and size; nothing else moves.
```

3. Save them as `<tag>.png` and `<tag>_cards.png`, `<tag>_teaching.png`, `<tag>_nod.png` in the tables folder and run `tools/import_tables.py`. An edit redraws the whole picture a little differently, so the import takes only the box round the dealer from each (its `DEALERS` table) and feathers it into the first picture: the room and the felt never shift when she changes.

**In portrait the screen never cuts off her head.** A table with a dealer painted in carries the top of her hair as a spot (`TableSpots.HeadTop`), and portrait shrinks the table rather than cut it. **Landscape is always full width** (Mike, 2026-12-01): the picture runs down behind the bar as far as your cards allow. A picture wider than the screen is drawn big enough to show all of her and loses its sides, which is why Rosa's is 2.25:1; only on a screen wider than the picture does the top of her hair go off the top. Her face always shows.

## Making a table's picture

1. In ChatGPT, attach the **layout guide** above and the Dot proof of concept (the style reference), and paste the table's prompt. Ask for a **landscape** picture: ChatGPT makes 3:2, which is the guide's shape.
2. Save the result as `Images/Tables/<tag>.png` (`table_flare.png`).
3. Run `python3 tools/import_tables.py`. It writes `game/Assets/Resources/Tables/<tag>.png`; a 3:2 picture goes in as it is.

The guide is drawn from the game's own numbers (`python3 tools/import_tables.py --template`; `TableSpots.cs`). If ChatGPT copies its boxes or labels, say again that the guide is for layout only, or paint them out. For a variant, attach the base picture too and ask for the same table and room with only the light or the props changed.

**Checking a result:**

- **On the guide.** The far rail straight and level across the middle (the dealer's side of a blackjack table is the straight one; generators like to curve it), the arc between the two card spots, the betting circle low in the middle. Lay the result over the guide at half opacity to check.
- **The dealer's place is open.** Behind the middle of the far rail: a plain stretch of wall or the far room, nothing tall right behind where the dealer's head and shoulders go, and no chair or stand on the dealer's side. Lay Rosa's pose over it, cut at the rail.
- **No people**, no hands, no cards, no chips: the game deals those, and the dealer is laid in.
- **No lettering, no numbers** on the felt, the arc, the shoe or the room's signs.
- **The betting circle above the controls.** The bottom twelfth or so of the picture, the near rail, is under the controls in landscape; nothing that matters goes there.

## The tables

Seven tables (Mike, 2026-11-30), plus the Flare's decline. Each prompt carries its district's light and palette from [Northlight](#city), and its room from the place's own plates.

| Tag | Table | Dealer | Printed |
| --- | --- | --- | --- |
| `table_rosa` | Rosa's card table, [Kasia's back room](#kasias-tap) | Rosa | no |
| `table_flare` | [The Flare](#the-flare)'s floor | not drawn yet | yes |
| `table_flare_decline` | The Flare after the notice (A1.7) | not drawn yet | yes |
| `table_queen` | Table four on the [Prairie Queen](#prairie-queen) | Kiran | yes |
| `table_railyard` | [The Railyard](#railyard) | not settled | yes |
| `table_cinder` | [The Cinder Room](#cinder-room) | not settled | yes |
| `table_aurelian` | [The Aurelian](#aurelian) | not settled | yes |
| `table_obsidian` | [Obsidian](#obsidian)'s card room | not settled | yes |

Only Rosa's table and the Flare's are in the prototype; the rest wait for their places.

**Drawn:** `table_rosa` in the alt style, with Rosa painted in, and her three other expressions (Mike, 2026-11-30). **Redrawn wide** (Mike, 2026-12-01): 2.25:1 (1882 × 836) rather than 16:9, so a wide phone shows all of her at full width without zooming in; narrower screens lose its sides. The table now shows its rounded corners and a keg stands by the crates. Its spots: the far edge at 0.62, her cards at 0.72 between her hands, yours at 0.84, the worn ring at 0.92 (under the bar in landscape), her hair at 0.02, and portrait's column from 0.325 to 0.675, which keeps her teaching hand. The import takes each expression's box round her (from 0.3 to 0.67 across, the top down to 0.81) into the first picture. The room still differs from the back room's plate (a window with blinds, beer cases and a keg behind her, no hanging lamp or door).

### Rosa's card table

`table_rosa` (game art, landscape 3:2)

```
Game background, no people. Seen from the player's chair at a round card table in a tavern back room, at a seated player's eye level, looking slightly down across the felt: a scuffed padded vinyl near rail along the bottom edge, worn tired-green felt with a cigarette burn and a faint coffee ring, a faint worn ring on the felt in front of the player where bets go, a battered plastic card shoe on the far right and a cheap plastic discard tray on the far left by the far edge, the table's far wooden edge level across the middle of the picture, flattest in the middle where the dealer stands, falling away only toward the left and right edges. No printed lines or markings on the felt. Beyond the table, the back room: a coat rack, stacked beer cases, folding chairs pushed against the walls, and on the far wall an old wooden door with a small faded painted sign on it, left of centre; behind the middle of the far edge, open space and a plain stretch of dark wall where the dealer stands. Follow the attached layout guide exactly for where the table's edges, the ring, the shoe and the tray go, but don't copy its labels, boxes or dashed lines. No cards, no chips, no hands. One green-shaded hanging lamp throws a warm pool on the felt, deep shadow at the room's edges. Palette: amber, brick red, tired green. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. No people, no text, no lettering, no numbers; signs blank.
```

### The Flare

`table_flare` (game art, landscape 3:2)

```
Game background, no people. Seen from the player's seat at a rocket-age casino blackjack table, at a seated player's eye level, looking slightly down across the felt: a maroon padded leather near rail with brass trim along the bottom edge, dark green felt, a blank printed arc of two thin gold lines with small gold starbursts and no lettering across the middle, one gold betting circle in front of the player, a brass-trimmed card shoe on the far right and a brass-trimmed discard tray on the far left by the far rail, the padded far rail on the dealer's side running straight and level across the middle of the picture, the curved players' side of the table sweeping round toward the viewer at the left and right edges. Beyond the table, the casino floor: a maroon block-patterned carpet, dark blue-green panelled walls with brass trim, banks of rocket-topped slot machines on the left, gold starburst chandeliers and ring lights under a near-black ceiling, a curved dark wood bar at the back with half its stools empty; behind the middle of the far rail, open floor and the distant bar where the dealer stands. Timeless retro details. Follow the attached layout guide exactly for where the table's edges, the arc, the circle, the shoe and the tray go, but don't copy its labels, boxes or dashed lines. No cards, no chips, no hands. Glowing gold light from old bulbs and lamps, heavy black shadows. Palette: maroon, brass, cream, dark wood and dark blue-green, with coral accents. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. No people, no text, no lettering, no numbers; signs blank.
```

### The Flare after the notice

`table_flare_decline` (game art, landscape 3:2). Make it from `table_flare` as the reference picture: the same table and room, fading, as on the floor's decline plate.

```
Game background, no people. The same casino blackjack table and floor as the attached picture, from the same seat, now fading: the felt worn shiny in places, a small tear in the near rail patched with tape, the brass dulled; beyond the table, half the slot machines' screens dark, a chandelier with dead bulbs, fewer lights on, the bar dimmer. Keep the table, the shoe, the tray, the arc and the room exactly where they are. No cards, no chips, no hands. Weaker gold light from old bulbs and lamps, heavy black shadows. Palette: maroon, brass, cream, dark wood and dark blue-green, with coral accents. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. No people, no text, no lettering, no numbers; signs blank.
```

### The Prairie Queen, table four

`table_queen` (game art, landscape 3:2). Table four's felt is navy, like the salon's (the Queen's page).

```
Game background, no people. Seen from the player's seat at an old riverboat casino's blackjack table, at a seated player's eye level, looking slightly down across the felt: a crimson padded near rail with a brass edge along the bottom, navy felt, a blank printed arc of two thin brass-gold lines with small stars and no lettering across the middle, one brass-gold betting circle in front of the player, a dark wood card shoe with brass corners on the far right and a brass discard tray on the far left by the far rail, the carved dark wood far rail on the dealer's side running straight and level across the middle of the picture, the curved players' side of the table sweeping round toward the viewer at the left and right edges. Beyond the table, the riverboat's gaming salon: dark wood panelling, brass rails, crimson curtains, round brass portholes showing the dark river, brass chandeliers, a roulette table and paddlewheel-themed slot machines on the left; behind the middle of the far rail, open floor and a panelled wall where the dealer stands. Follow the attached layout guide exactly for where the table's edges, the arc, the circle, the shoe and the tray go, but don't copy its labels, boxes or dashed lines. No cards, no chips, no hands. Night: warm brass lamplight on the felt, teal and coral neon glints, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. No people, no text, no lettering, no numbers; signs blank.
```

### The Railyard

`table_railyard` (game art, landscape 3:2)

```
Game background, no people. Seen from the player's seat at a clean, plain locals' casino blackjack table, at a seated player's eye level, looking slightly down across the felt: a black padded near rail along the bottom edge, fresh green felt, a blank printed arc of two thin white lines with small stars and no lettering across the middle, one white betting circle in front of the player, a black plastic card shoe on the far right and a black discard tray on the far left by the far rail, the padded far rail on the dealer's side running straight and level across the middle of the picture, the curved players' side of the table sweeping round toward the viewer at the left and right edges. Beyond the table, the casino floor inside an old rail depot hall: a high arched ceiling with iron trusses, a big lit station clock with no numerals high on the far wall, rows of glowing rail-themed slot machines on the left, clean tables; behind the middle of the far rail, open floor and the far wall where the dealer stands. Follow the attached layout guide exactly for where the table's edges, the arc, the circle, the shoe and the tray go, but don't copy its labels, boxes or dashed lines. No cards, no chips, no hands. Night: clean white LED light, lit evenly, teal and coral accents, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. No people, no text, no lettering, no numbers; signs blank.
```

### The Cinder Room

`table_cinder` (game art, landscape 3:2). The Cinder Room's page lists casino war, not blackjack; a war table deals to the same two spots, so this picture can serve either.

```
Game background, no people. Seen from the player's seat at an after-hours basement card table, at a seated player's eye level, looking slightly down across the felt: a cracked oxblood leather near rail with an iron edge along the bottom, worn rust-brown felt with brick dust in the nap, a blank printed arc of two thin faded copper lines with no lettering across the middle, one faded copper betting circle in front of the player, a dented steel card shoe on the far right and a steel discard tray on the far left by the far rail, the iron-edged far rail on the dealer's side running straight and level across the middle of the picture, the curved players' side of the table sweeping round toward the viewer at the left and right edges. Beyond the table, an old mill basement: a brick vaulted ceiling, iron columns, a craps table under a hanging lamp, old one-armed bandits along the left wall, smoke haze; behind the middle of the far rail, open floor and a bare brick wall where the dealer stands. Follow the attached layout guide exactly for where the table's edges, the arc, the circle, the shoe and the tray go, but don't copy its labels, boxes or dashed lines. No cards, no chips, no hands. Night: one hanging caged bulb's ember-warm pool on the felt, deep shadows, teal and coral neon glints, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. No people, no text, no lettering, no numbers; signs blank.
```

### The Aurelian

`table_aurelian` (game art, landscape 3:2)

```
Game background, no people. Seen from the player's seat at a glossy corporate casino blackjack table, at a seated player's eye level, looking slightly down across the felt: a black lacquer padded near rail with a thin gold inlay along the bottom edge, deep lake-blue felt, a blank printed arc of two thin gold lines with small diamonds and no lettering across the middle, one gold betting circle in front of the player, a sleek black automatic card shoe on the far right and a black discard tray on the far left by the far rail, the lacquered far rail on the dealer's side running straight and level across the middle of the picture, the curved players' side of the table sweeping round toward the viewer at the left and right edges. Beyond the table, a huge corporate casino floor: big-screen video slots with progressive jackpot displays showing only light, LED walls of abstract gold light, black camera domes in the ceiling; behind the middle of the far rail, open floor and a dark LED wall where the dealer stands. Follow the attached layout guide exactly for where the table's edges, the arc, the circle, the shoe and the tray go, but don't copy its labels, boxes or dashed lines. No cards, no chips, no hands. Night: crisp white LED light from overhead, a magenta glint along the rail, cool blue shadows. Palette: magenta, gold, lake blue. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. No people, no text, no lettering, no numbers; screens blank.
```

### Obsidian

`table_obsidian` (game art, landscape 3:2)

```
Game background, no people. Seen from the player's seat at an old-money private club's blackjack table, at a seated player's eye level, looking slightly down across the felt: a deep brown leather near rail with a brass edge along the bottom, deep green felt, a blank printed arc of two thin ivory lines with no lettering across the middle, one ivory betting circle in front of the player, a polished walnut card shoe with brass fittings on the far right and a brass discard tray on the far left by the far rail, the walnut far rail on the dealer's side running straight and level across the middle of the picture, the curved players' side of the table sweeping round toward the viewer at the left and right edges. Beyond the table, a private card room: wood-panelled walls, a fireplace on the left, other green felt tables under brass lamps, leather chairs; behind the middle of the far rail, a plain stretch of panelled wall where the dealer stands. Follow the attached layout guide exactly for where the table's edges, the arc, the circle, the shoe and the tray go, but don't copy its labels, boxes or dashed lines. No cards, no chips, no hands. Soft lamplight and candlelight in small pools on the felt, cool blue shadows, no neon. Palette: ivory, deep green, brass. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. No people, no text, no lettering, no numbers.
```

If something keeps creeping in, add a last line: `Avoid: people, person, figure, silhouette, dealer, hands, cards, chips, text, letters, numbers, logo, watermark, photorealistic, 3D render, anime, fisheye, bird's-eye view.`

## Not settled yet

| What | Not settled |
| --- | --- |
| The Flare's dealer | The Flare's page names no dealer, so its rail stands empty. A dealer needs a pose (a walk-on, or one of the staff). |
| The other dealers | Kiran deals table four on the Queen; who deals at the Railyard, the Cinder Room, the Aurelian and Obsidian isn't settled. |
| The Cinder Room | Its page lists casino war, craps and poker. Whether it also deals blackjack, or this picture is for its war table, isn't settled. |
| Day and weather | The tables are drawn at night, with no windows in view. A table whose room shows the hour or the weather would need a picture for each. |
| Expressions | The dealer stands in one pose for now. Changing it mid-game (Rosa's teaching pose while she coaches) would be a small addition. |
