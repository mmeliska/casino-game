## The look pass

A plan to give the lane the look of Mike's mock-up (2026-12-06): a glossy lane in a dark, warm room, lit pins under the mural, lamps hanging over the lanes, a ball return in the foreground, and the HUD over a full-screen lane. Asked for by Mike, 2026-12-06. Its six decisions are settled (Mike, 2026-12-06); the rest is proposed (Claude, 2026-12-06). Phases 1 to 6 are built; a second look against the mock-up (2026-12-07) found what's still different, and phase 7 closes it.

**Not in it:** the bowler. Still no avatar (Mike, 2026-12-06, as on 2026-11-23); the ball sits on the approach as now. The mock-up's title, place name, player name and mouse prompts are placeholders, not ours. The rules, the sim, the four taps and the scoring don't change.

### Where it stands and what's missing

| | Now | The mock-up | Size of the gap |
| --- | --- | --- | --- |
| Camera | Eye 60 ft back, a long lens: the lane barely narrows, the pins near the top of the frame | A low eye close behind the approach: the lane narrows hard to a horizon about 40% down the screen | Constants in `LaneProjection`, tried on a phone (decision 1) |
| Lane surface | Matte, light yellow maple, darkened down the lane by vertex colour | Deep amber varnish with light streaks down each lane from the deck lights and the lamps | The biggest piece: new board art and a glow layer |
| Gutters | Grey | Glossy black, with one hard highlight | Art |
| Far end | A flat brown pit, cream-and-green masking panels, a flat dark ceiling | Each deck lit under its hood, the skyline-and-bridge mural (the one in `lanes_lanes_night`), the dark brick wall above | Art and a little code |
| Lanes either side | Fall off fast (0.5, 0.34, 0.26, 0.2) | Lit almost as brightly as yours | One line |
| Room | Nothing outside the lanes | Pendant lamps over the lanes, a ball return bottom right (and a booth, arcade and neon sign at the left, which we're not doing: decision 6) | New sprites, placed through the projection |
| Aim | A short gold arrow and a gold dot | A row of glowing teal chevrons down the aim line | Code (decision 2) |
| HUD | Near-solid dark blocks (94%), a column in portrait, a right-hand column wider than the lane in landscape; a cream paper score sheet | A full-screen lane, the scoreboard (dark, light figures) at the top, the meters in one strip along the foot | Layout and the score sheet (decisions 3 to 5) |

### In line with the rest of the game

The mock-up is the brief for the look, but the game's own style wins wherever the two differ (Mike, 2026-12-06). Most of the gap is bowling catching up: its HUD was built on 2026-11-24 and its art drawn the same day, before blackjack's redesign set the HUD (2026-12-01) and the alt style became the only style (2026-12-02). The mock-up's panels look like ours because they nearly are ours.

**The HUD speaks the kit's language**, as blackjack does (see [Tables](#tables)):

- Panels from `UiKit.MakePanel`: rounded dark glass, a thin teal edge (`UiKit.Panel`, `UiKit.Edge`). Nothing bowling-only.
- Gold marks what's in play: the frame being bowled, as blackjack's playing hand is edged in gold. Text in `UiKit.Paper`; boxes in `UiKit.ChoiceFill`, as blackjack's totals are.
- Teal is the kit's accent (`UiKit.Teal`), so the aim chevrons and the speed bar's cool end are that teal, not a new one.
- In landscape, the header in the top-right corner and one control bar along the bottom with a thin rule under its title line, as at blackjack; each control an icon before its name; the main action (Bowl again, between games) edged in coral, like Deal; controls you can't press fade.
- What just happened (a strike, a spare, a challenge settled) pops up big over the lane and fades, as blackjack's results do. Bowling's `Callout` already does this; it takes the popup's type and colours.
- Buttons at least 120 canvas units tall in landscape, about 44 pt on an iPhone (Mike, 2026-12-03).
- Games never reference each other, so blackjack's `TableBar` can't be borrowed as it is. Whatever both bars share (the glass bar, its rule, the fit to the safe area, the popup) moves down to `Ui`, the lowest folder both use, and blackjack is changed over to it in the same step, its tests still passing.

**The art is in the alt style**, like every redrawn place:

- Every bowling picture is redrawn with the redrawn `lanes_lanes_night` attached as the style reference: the lane textures and the new pictures (phases 1 and 3), and also the sprite sheet (balls, pins, shoes) and the deck from above, which are still the old style's flat, pale look. Both have new prompts below.
- The light follows the Lanes' plate and the city's rules: warm amber pools from the lamps and the decks, dark between them, never a scene-wide orange (see [Northlight](#city)). Soft halos round lamps are in keeping, as the alt plates have them.
- The palette is the Backwater's, from the districts table: amber, brick red, tired green, navy. Any neon in a reflection is red or green bar neon. No pink or magenta: that's the mock-up's, not the district's.
- The game's ink stays: the lane's edges, the board joints, the foul line and arrows, the ball and pins all keep their black outlines over the glossier boards, so the lane still reads as drawn, not rendered.

There's no post-processing to lean on: the bowling canvas is Screen Space Overlay (`UiKit.MakeCanvas`), so URP bloom never touches it. Every glow is drawn, either painted into a sprite or added on by an additive UI shader.

### Decisions (Mike, 2026-12-06)

Gone through with Mike the day the plan was written. Several change what was settled on 2026-11-24; the Bowling spec above still describes the game as built, and changes as each phase lands.

1. **The camera: a slider, picked on a phone.** The eye distance becomes a setting with a debug slider, starting at 30 ft, and the number is chosen on a phone. A shorter eye squeezes the last 20 ft of the lane, so the trace and the deck close-up carry the hook; the old 60 ft (Mike, 2026-11-24) stays the default until then. **Picked: 20 ft** (Mike, 2026-12-06), with the lane drawn closer, its foul line about a third of a landscape screen's width, like the mock-up.
2. **The aim: teal chevrons.** Four or five glowing teal chevrons from your ball to where the aim crosses the arrows, replacing the short gold arrow and dot (Mike, 2026-11-24).
3. **The score sheet: dark, like the mock-up.** Dark boxes with light figures and a big total box, replacing the cream paper sheet (Mike, 2026-11-24). The frame being bowled still stands out. No face on it: the player has no portrait.
4. **Landscape: the lane full width, the throw along the foot.** The lane across the whole screen, centred; the cash and the way out in the top bar as now; the scores and the message floating at the top; stand, aim, hook and speed in one strip along the foot. Portrait keeps its column.
5. **The panels: the game's own.** Bowling's flat, square 94% panels give way to the game's standard panel (`UiKit.MakePanel`: rounded dark glass with a thin teal edge), the one the header, blackjack's bar and hand windows, craps and the story screens already use. At first Mike kept the solid panels; changed once it was clear bowling's are the odd ones out, not the glass (Mike, 2026-12-06).
6. **No room at the left.** No booth, arcade or neon sign piece; in landscape the lanes run out to both edges.

### Second look: the game against the mock-up (2026-12-07)

Phases 1 to 6 are built. Mike set a landscape phone screenshot of the game beside the mock-up (2026-12-07) and asked what's still different. Measured on both, as shares of the screen (the game's inside the phone's safe area):

| | The game now | The mock-up | What to do |
| --- | --- | --- | --- |
| **Ball return** | About 35% of the screen wide, its top about 17% down: it covers the lanes to the right, the mural's end and the trace | About 24% wide in the bottom-right corner, its top about 57% down, its foot behind the bar | Smaller and lower (7a) |
| **Lamps** | None on screen: at 40 ft and 3 m up they land above the mural, under the header and scores or off the top | Five or so hanging in front of the mural's top edge, the nearest big, just over the scores | Hang them where they show (7a) |
| **Far end** | The pins about 35% down | About 42% down | A little more headroom (7a) |
| **Near end** | The foul line about 72% down, a strip of plain approach under the ball, then the bar | The lane runs on down behind the bar; no foul line or approach in sight | Run the lane on under the bar (7a) |
| **Mural** | A band about 10% of the screen tall, the skyline small, the stripes bright | About 15% tall, the skyline and bridge big, the colours faded | Taller, and calmer in the tuning (7a, 7d) |
| **Trace** | A strip down the right edge from the header to the bar, over the ball return and the header's corner | None | Shorter, between the header and the ball return (7a) |
| **The bar** | "Hook" and "Speed" wrap a letter a line ("H / o / ok"); the stand's arrows are big boxes with the board number high above the middle; the aim reads "Board 12.7"; the speed bar is empty boxes until it runs | Each part a title line (icon and name) over a wide, low meter; small nudge arrows; no decimals | Rebuilt part by part (7b) |
| **Score sheet** | Small boxes, the balls' marks crowded into the top corner, no frame numbers, empty frames blank | A row of frame numbers, the marks big, the running score under each frame, the total in its own box; a box beside it shows which pins stand | Bigger and clearer (7c) |
| **Message** | A full-width panel under the scores, mostly empty ("Strike!") | None: what happened shows big on the lane | A slim line sized to its words (7c) |
| **Lane surface** | Dark orange, nearly matte; the deck's reflection faint; board joints hard to see | Pale amber maple, glossy: the pins and the lamps mirrored down the lane, light streaks to about the arrows, the board lines clear | The light tuning, now with targets (7d) |
| **Gutters and capping** | Wide flat black bands | Glossy black with one hard highlight down each | 7d |
| **Decks** | A bright gold line across each rack, the pins on the lanes either side dim | A dark hood over each deck, the pins white under it, the light seen by what it lights | 7d |
| **Ball** | Flat red, no shine | A glossy shine on its upper side | 7d |
| **Colour** | Orange across the whole room | Warm pools and dark between, with cool highlights | 7d, in the Backwater's palette |

**Kept as ours, not the mock-up's** (by the decisions above, or the game's own rules): no bowler, and the ball sits on the approach; no booth, arcade or neon at the left; no pink or magenta; the game's header in the top-right corner rather than the mock-up's strip across the top; no place-name tag or portrait; no Release button, since the throw is four taps and the last stops the speed bar; the hook was kept a dial (Mike, 2026-11-24), not the mock-up's spin bar, until Mike made it a flat bar in its own colours (2026-12-07); the chevrons stop where the aim crosses the arrows, because past there the ball hooks and a straight row would point the wrong way (Mike, 2026-12-07).

### Build order

Each phase stands on its own and leaves the game working; the art and the code inside a phase can go in either order, because anything missing falls back to what's drawn now (as `LaneArt.Complete` already does).

**Phase 1. Redrawn surfaces** (art only; no decisions needed)

- Redraw `lane_boards`, `lane_approach`, `lane_gutter` and `lane_masking` (prompts below), save them in `Images/Bowling/` and run `python3 tools/import_bowling.py`. The importer's handling doesn't change: the mural is still a band on black that repeats across.
- Redraw `bowling_sprites` and `lanes_pin_deck` in the alt style from their new prompts below, each with the redrawn `lanes_lanes_night` attached. The deck's spots move when it's redrawn: run the import, and put the numbers it prints into `DeckView` (`HeadX`, `HeadY`, `InchAcross`, `InchDown`). The balls' surfaces are flat colour and can stay unless they clash with the new sprites.
- `LaneProjection.Dim`: the lanes either side to 0.85, 0.7, 0.55, 0.45.
- `LaneProjection.Light`: less fall-off down the middle (0.75 rather than 0.62), so the darker boards don't go muddy.

**Phase 2. Light** (code; the core of the look)

- **An additive UI shader**, `Starflare/UI Additive` in `Scripts/Ui/` beside `ScenePicture.shader`: `Blend One One`, the usual UI stencil and `_ClipRect` so the lane area's `RectMask2D` still clips it. Added to the always-included shaders in `ProjectSetup` like the scene picture's, then Rebuild Project Setup.
- **The lights, listed once** (`LaneLights`, new): each deck's light strip and each pendant lamp; where it is (metres across, feet down, metres up), its colour and strength. The glow layer, the lamp sprites and the deck hoods all read it, so a lamp and its reflection always agree.
- **The glow layer** (`LaneGlow`, new, a `MaskableGraphic` with the additive material), between the lane's ink and the pins:
  - each deck light's reflection: soft streaks down the lane from the pit toward the foul line, bright near the pins, gone by the arrows;
  - each lamp's reflection: a streak on the lane below and in front of it;
  - a broad, faint sheen down the middle of every lane;
  - halos round the deck lights, the lamps and the pins' heads;
  - the aim chevrons' glow (phase 4).
  Its soft-edged textures (a round falloff, a streak that falls off across) are made in code like the placeholder textures, so no art is needed. Keep it to a few dozen quads: additive overdraw is what costs on a phone.
- **The deck hoods** (`LaneView`): the flat brown `PitLit` gradient becomes, for each lane, a dark hood at the foot of the mural with a warm strip of light along its underside; the pins stand bright under it.
- **The ball and pins** get a small warm rim from the deck lights as the ball nears the pins (a tint on the sprite, nothing more).

**Phase 3. The room** (art and code)

- **New art** (prompts below): `lane_wall` (the brick and beams above the mural, a band that repeats across) and `bowling_room_sprites` (a pendant lamp and a ball return).
- **`LaneArt`**: `Wall`, `Lamp`, `BallReturn`; missing ones are simply not drawn.
- **`LaneSurface`**: a `Wall` kind, from the top of the mural to the top of the screen, replacing the flat `Ceiling` colour.
- **Lamps**: a `SpriteQuads` layer, one lamp over every lane at about 40 ft and 3 m up, each placed by the projection (its foot on the lane, raised by `Px(height, ft)`), farthest first, dimmer on the lanes either side.
- **The ball return**: one sprite between your lane and the next to the right, anchored to the foot of the screen and scaled by the projection there. The balls in it are painted in; the table doesn't show what you own (it doesn't know).
- **`MillstoneLanes`** hands the new art over through `Art`, as it does the rest; the table loads nothing itself.
- **`tools/import_bowling.py`**: `lane_wall` in `TEXTURES` (repeats across, a band on black like the mural, so also in `BANDS`); a second sheet, `bowling_room_sprites.png` → `lamp_pendant`, `ball_return`.

**Phase 4. The aim** (code)

- `LaneView.AimArrow` becomes a row of teal chevrons from your ball to the crossing over the arrows, each a little smaller and fainter down the lane, ink under them as now, a teal glow on the additive layer. It still swings from the board your ball is on. The teal is the speed bar's cool end (`Meter.Cool`), so the two match.

**Phase 5. The camera** (code)

- `LaneProjection` takes the eye distance rather than a constant; `LaneView` holds it (no static state) with today's 60 ft as the default. A debug-panel slider sets it on the lane at run time.
- With the shorter eye, the far end needs re-placing: `Headroom` and how far up the frame the pins sit, so the horizon lands about 40% down in landscape and the mural and lamps fill the space above. The deck close-up and the trace don't change.

**Phase 6. The HUD** (code)

Everything here follows "In line with the rest of the game" above.

- **The panels**: `BowlingLane.Panel` and its own colours go; every block is a `UiKit.MakePanel`.
- **The score sheet** (`ScoreSheetView`): `ChoiceFill` boxes with `Paper` figures, the frame being bowled edged in gold, and the game's total in a bigger box at the end of the row, as blackjack's hand windows hold their totals. The same strip in portrait and landscape. A test that it reads: light on dark at a contrast of at least 4.5 to 1.
- **Landscape**: the lane full width and centred; the header in the top-right corner; the scores and the message floating at the top left; the throw controls in one glass bar along the foot (stand arrows and board, the hook dial, the speed bar), and the between-turns buttons in the same bar at the same height, so the lane holds still, as `ThrowAreaHeight` does now. The lane's frame is the space between them. The bar's shared parts move to `Ui` first, and blackjack moves onto them (see above).
- **Portrait**: the same column as now, in the kit's panels.
- The meters keep their shapes (the dial, the cool-to-hot bar), the cool end `UiKit.Teal`; each control gets its icon before its name.

**Phase 7. Closing the gap** (from the second look above; proposed, Claude, 2026-12-07)

7a. **Where things sit, in landscape** (code; portrait checked after each step)

- **The ball return**: about a quarter of the screen wide, in the bottom-right corner, its top no higher than about 55% down, its foot behind the bar. Sized from the screen, not the projection: at 20 ft the projection makes it huge, and it's a foreground prop, not something the ball reaches.
- **The lamps**: hang where they show, in front of the mural's top edge and below the HUD's panels, the nearest one over your lane biggest. Bring them nearer (about 25 ft) and lower (about 2.4 m) and check the lamp halos and reflections in `LaneLights` move with them, since everything reads the one list.
- **The far end**: the pins about 42% down (`HeadroomFor` at 20 ft).
- **The near end**: the lane's frame runs on down behind the bar, so the foul line and the ball sit at or just under the bar's top edge and the boards run on under the glass, as in the mock-up. The ball stays in sight above the bar's edge, and the stand drag still lands on it.
- **The mural**: about 15% of a landscape screen tall (a taller masking panel), which leaves the wall less room above it.
- **The trace** stays on the right in landscape, always shown, but shorter: from under the header's corner down to the top of the smaller ball return, so it covers neither (Mike, 2026-12-07).
- **Built** (2026-12-07; measured on a 2556 by 1179 render with an iPhone 15 Pro's safe area): the ball return 24% wide, its top 58% down; the pins 42% down (the headroom at 20 ft 0.47, then 0.49 with 7b's taller bar); the mural 15% tall; the lamps' bulbs about 25% down. The lamps hang at 25 ft but only 1 m up, not 2.4 m: at this low, close eye, 2.4 m put them off the top of the screen. Then the ball return was dropped altogether (Mike, 2026-12-07), after a redraw to match the view; the trace keeps its length, ending about halfway down. The room's sheet now holds only the lamp.

7b. **The bar** (code, `GlassBar` and `Meter`)

- Each part of the bar is a title line (its icon and its name, in `GlassBar.Label`) over its meter, as blackjack's bar titles its bet; no label ever wraps (one line, a test for it).
- **Stand**: "‹ Board 11 ›" on one line, the arrows small glass buttons beside the number, still thumb size.
- **Aim**: the reading in whole boards ("Board 13"), or the arrow when it's on one ("2nd arrow").
- **Hook**: the dial bigger in its part, its reading beside it. Then flattened (Mike, 2026-12-07): a low bar in the dial's colours, gold at the ends, teal toward the middle, grey for straight, a white marker; its reading on the title line like the speed's, and the bar back to one thumb tall (each part's title inside it), so the 20 ft headroom went back to 0.47.
- **Speed**: a wide, low bar, its fill teal at the cool end to coral at the hot end, with a white marker where it stands; drawn at rest, not empty boxes.
- Between turns, the answers and Bowl in the same bar at the same height, Bowl in coral, as now.
- Icons before each name: four new glyphs (stand, aim, hook, speed) in the kit's icon style; until they're drawn the names stand alone.
- **Built** (2026-12-07): the bar's parts are a title line (40) over a thumb-tall control (120), so the bar is 40 taller and the 20 ft headroom went to 0.49 to keep the pins about 42% down. The stand's arrows are kit chevrons (`Glyphs.ChevronLeft`, `ChevronRight`), 100 wide and a thumb tall. The icons aren't drawn yet.

7c. **The score sheet and the message** (code, `ScoreSheetView`)

- A row of frame numbers over the boxes; in each frame the balls' marks big along the top, the running score under them; the total in its own box at the end, as now.
- **The pins left** (Mike, 2026-12-07): a small box beside the total showing the ten pins, the ones still standing lit, like the mock-up's box beside its total, in portrait and landscape. It says what "4-7 left" says, at a glance.
- **The message**: a slim line sized to its words, under the score sheet, there only when there's something to say. Strikes and spares are already called big on the lane by the callout.
- **Built** (2026-12-07): the numbers are their own row with the sheet's columns (`ScoreSheetView.Numbers`); the pins-left box (`PinsLeft`) sits on your line only, the other keeping its space so the columns hold, and shows the rack the ball was rolled at while it's out, else the lane's. In portrait the message's line keeps its place when it's empty, so the lane doesn't jump; in landscape it goes.

7d. **The light and the surfaces** (the tuning Mike left for the end, now with targets from the mock-up; tried on a phone with Mike)

- **The lane**: paler and glossier; the deck lights' and lamps' streaks stronger, out to about the arrows; the board lines clear.
- **The pins mirrored**: each rack drawn again upside down under itself, faded and squashed down the lane, as the mock-up's lanes mirror their pins. A second pass of the pin sprites with a falling alpha, not the glow layer, so the 80-quad budget holds.
- **The gutters and capping**: glossy black with one hard highlight down each.
- **The decks**: the hood's light seen by what it lights, not as a gold line; the pins on the lanes either side nearly as bright as yours.
- **The ball**: a soft shine on its upper side (a highlight on the additive layer that follows the ball).
- **The mural**: faded to sit back, like the mock-up's.
- **The room**: warm pools and dark between them, less orange everywhere; reflections in amber, red and green bar neon only.
- **Built for tuning** (2026-12-07): everything above is in, at a first guess. The knobs are `LaneLook` (cool 0, gloss 2, pale 0.5, mirror 0.45, mural fade 0.35; cool was 0.5 until the textures themselves were recoloured to the new, less orange interior, Mike, 2026-12-07), each a row of steps in the debug panel's "Lane look", kept on the device like the camera's distance. To pick on a phone with Mike; then the numbers go into `LaneLook`'s defaults and are stamped here.

### Tests

Each phase lands with its tests, and both suites run after every change (standing rule).

- **EditMode** (`Bowling/Tests/EditMode`): the lights project inside the screen and on their own lanes; a lamp drawn 3 m up projects above its foot; at any eye distance the foul line stays at the frame's foot and the head pin at its top, and board 20 stays the middle; the glow layer's quad count stays under its budget; `LaneArt.Complete` with no new art still builds. The additive shader is found (like `TheScenePictureShader_IsThere`).
- **Blackjack's** EditMode and PlayMode tests pass unchanged after its bar moves onto the shared parts in `Ui`.
- **Phase 7** (PlayMode): in landscape the ball return sits in the bottom-right quarter, its top below the middle; the lamps are on screen and not under a HUD panel; the far end is 40 to 45% down; the trace overlaps neither the header nor the ball return; no label in the bar wraps; the score sheet shows its frame numbers. The glow's budget still holds.
- **PlayMode** (`BowlingLaneTests`): the lane builds with and without the new art; every panel is the kit's; the glow, lamp and ball-return layers are there; in landscape the throw controls sit along the foot and inside the safe area, the lane is centred, and every control is still at least thumb size; the score sheet's figures are light on dark.

### Done when

- Portrait and landscape screenshots on a phone, side by side with the mock-up, read as the same room.
- Side by side with blackjack and the Lanes' plates, the lane reads as the same game: the same panels, gold, teal and type, and the same inked alt style.
- It holds frame rate on a mid-range phone while the ball rolls (the glow layer is the one to watch).
- The eye distance is picked on a phone and stamped here.
- The Bowling page's "The view", "Controls" (the aim) and "Art" sections, the GDD row and the changelog say what was built.

### Art prompts

For ChatGPT, attaching the redrawn `lanes_lanes_night` as the style reference for each, as with the lane's other art (how-to and avoid lists on [Plate prompts](#plates)). Save each in `Images/Bowling/` under its tag and run `python3 tools/import_bowling.py`. The game draws the ball, the pins, the aim, the board joints, the arrows and dots, and every reflection and glow, so the pictures leave all of those out: a reflection painted into a repeating texture would repeat down the lane.

#### Redrawn

`lane_boards` (texture, square 1:1)

```
A seamless tileable texture, seen flat from directly above and filling the whole square edge to edge: the varnished maple surface of an old bowling lane at night, rich warm amber and honey-brown wood, deeper and darker than new maple, long straight grain running from top to bottom, a deep glassy varnish, faint scuffs and ball tracks. No board joints, no lines across, no gaps, no edges: just continuous grain. Flat even lighting: no reflections, no highlights, no light streaks, no shadows, no vignette, no perspective. Gritty graphic-novel texture art to match the attached plate: cel shading, muted colours, a few fine dark ink strokes in the grain. No text, no markings, no arrows, no dots.
```

`lane_approach` (texture, square 1:1)

```
A seamless tileable texture, seen flat from directly above and filling the whole square edge to edge: the worn wooden approach in front of a bowling lane at night, dark amber-brown maple scuffed dull by years of shoes, grain running from top to bottom, scrapes, old wax smears and a little grime. No board joints, no lines across, no gaps, no edges. Flat even lighting: no reflections, no highlights, no shadows, no vignette, no perspective. Gritty graphic-novel texture art to match the attached plate: cel shading, muted colours, a few fine dark ink strokes in the grain. No text, no markings, no dots, no foul line.
```

`lane_gutter` (texture, square 1:1)

```
A seamless texture that repeats from top to bottom, seen flat from directly above: the inside of a bowling lane's gutter running straight from the top edge to the bottom edge and filling the square from side to side, a shallow curved channel of glossy near-black composite, darkest along the bottom of the curve, one thin hard highlight running straight down the far wall on the right, faint scuffs. No perspective, nothing at the top or bottom edge that wouldn't continue. Gritty graphic-novel texture art to match the attached plate: cel shading, muted colours, fine dark ink strokes. No text, no markings.
```

`lane_masking` (texture, landscape 3:2)

The mural over the far end of the lanes, as it is in `lanes_lanes_night`. It replaces the cream-and-green panels, which don't match the redrawn plate. No rocket sign in it: the lanes are used in every act (see the plate rules).

```
A seamless texture that repeats from left to right, seen flat and straight on with no perspective: the long painted mural that hangs over the far end of the lanes in the attached picture, drawn as a band across the middle of the picture from the left edge to the right edge, about a third of the picture's height. In the band: broad diagonal stripes of brick red, cream and navy sweeping across; in the middle a dark navy silhouette of a city skyline with a steel arched bridge to its right; an eight-pointed cream star either side; the paint cracked, faded and flaking off old boards; a narrow strip of dark wood trim along the bottom edge of the band. The stripes at the left edge carry on from the right edge, so the band repeats. Above and below the band, plain flat black. Gritty graphic-novel art to match the attached plate: bold black ink outlines, cel shading, muted desaturated colours, worn and grimy. No text, no lettering, no numbers, no logos.
```

`lanes_pin_deck` (square 1:1)

The deck from straight above, for the hit, redrawn to match the new boards and gutters. It replaces the prompt under "The deck, from above" (tagged `lanes_deck_top` there, but saved and imported as `lanes_pin_deck`), whose night-street lighting line doesn't belong on a deck seen from above. The import finds the ten spots by itself and prints their numbers for `DeckView`, so the picture has to keep them easy to find. The wood stays bright, warm amber. The spots are the only small, dark, round marks on it: no dark knots, holes or ball marks. And the spots sit in the standard triangle, head pin nearest the bottom. If the import says it didn't find 10, regenerate rather than fix it by hand.

```
Close-up insert panel, looking straight down from directly above onto the empty pin deck at the far end of a bowling lane, flat top-down view with no perspective, the deck filling the square. The varnished maple deck runs from the bottom edge up to a black pit across the top fifth of the picture: warm amber and honey wood, brightly lit by the lights over the deck, long straight grain running from top to bottom, a deep glassy varnish. On the wood, the ten pin spots: small solid black round dots, all the same size, in the standard triangle pointing toward the bottom of the frame: one dot nearest the bottom, then rows of two, three and four going up, the back row of four just below the pit, evenly spaced across the lane. These ten dots are the only dark marks on the wood: no knots, no holes, no scuffs or ball marks darker than the grain. Down both sides, glossy near-black gutters with a thin hard highlight; beyond them, dark steel kickback walls. Gritty graphic-novel art to match the attached plate: bold black ink outlines, cel shading. No pins, no ball, no people, no text, no lettering, no numbers, no arrows.
```

`bowling_sprites` (sprite sheet, landscape 3:2)

The balls, the pins and the shoes, redrawn in the alt style so they sit on the new boards and deck. Same seven pictures in the same order as before: the import cuts them in reading order (`ball_house`, `ball_urethane`, `ball_reactive`, `pin_up`, `pin_down`, `pin_top`, `shoes`), so the order and the four-then-three layout matter. The ball colours stay as they were, to match the balls' surfaces, which aren't being redrawn. Each sprite is lit the same way, warm from above, because the game dims and tints them itself (the pins on the lanes either side are drawn darker).

```
A sheet of bowling game sprites, each a separate small illustration, laid out in a grid with wide empty space between them, none touching. Solid flat magenta background (#FF00FF), the same everywhere: no shadows, no gradient, no floor, no glow, no frames. Each sprite centred in its own cell, all at the same scale, filling most of the cell. Gritty graphic-novel art to match the attached plate: bold black ink outlines, cel shading, rich but worn colours, lit warm from above like the lanes in the plate, clear at a small size. Nothing magenta or pink in the sprites. No text, no letters, no numbers, no logos.

Seven sprites, four on the top row and three on the bottom, in this order: an old house bowling ball, glossy brick red with a darker red marbled swirl, three finger holes, seen from slightly above and behind; a used urethane bowling ball, matte black with grey scuffs, three finger holes, the same view; a reactive bowling ball, pearly pale lavender with soft white swirls and a faint shimmer, three finger holes, the same view; a white bowling pin standing upright with two red neck stripes, scuffed and chipped, seen from slightly above and behind; the same pin lying on its side; the same pin seen from directly above, a white circle with the red stripes as rings; a worn pair of two-tone bowling shoes, brick red and cream, side by side.
```

#### New

`lane_wall` (texture, landscape 3:2)

The wall and ceiling above the mural, in shadow. A band on black like the mural; it repeats across.

```
A seamless texture that repeats from left to right, seen flat and straight on with no perspective: the dark top of the far wall of an old bowling alley at night, drawn as a band across the middle of the picture from the left edge to the right edge, about half the picture's height. In the band: old red brick deep in shadow, a heavy dark steel beam running along the top, two thin conduit pipes running along under it, a faint warm glow rising onto the bottom of the brick from lights below. Nothing at the left or right edge that wouldn't carry on. Above and below the band, plain flat black. Gritty graphic-novel art to match the attached plate: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. No lamps, no screens, no signs, no text, no lettering.
```

`bowling_room_sprites` (sprite sheet, landscape 3:2)

The import cuts it with the scratchers' magenta cutter: `lamp_pendant` (the ball return it once held is dropped). Glows are drawn by the game, so the lamp is painted lit but with no halo (a halo on magenta would be cut away anyway). The lamp's shade is dark grey, like the redrawn interior's pendants (Mike, 2026-12-07; it was dark green).

```
A sheet of two game sprites, each a separate illustration, side by side with wide empty space between them, not touching. Solid flat magenta background (#FF00FF), the same everywhere: no shadows, no gradient, no floor, no glow, no frames. Gritty graphic-novel art to match the attached plate: bold black ink outlines, cel shading, muted desaturated colours, clear at a small size. Nothing magenta or pink in the sprites. No text, no letters, no numbers.

Left: an industrial pendant lamp hanging from a short black rod, a wide dark grey enamel shade, chipped at the rim, like the pendants in the attached plate, seen from slightly below and in front, its warm bulb lit inside the shade, the underside of the shade glowing warm; no halo or light rays around it.

Right: a bowling alley ball return seen from behind the bowler and a little to the left, as from the approach: a rounded 1970s hood in cream and brown moulded fibreglass at the back, and in front of it a short rack holding five bowling balls in deep green, brick red, navy, amber-brown and black marbled finishes, catching warm light from above.
```

`bowling_ball_return` (sprite, portrait 2:3; redrawn, then the ball return dropped from the game, Mike, 2026-12-07: kept for the record)

The first ball return is seen from in front and to its left, its rack running across the picture, so in the game's bottom-right corner it looks set across the next lane rather than beside yours. Redrawn as the lane's camera sees it: from behind and above, the rack running away up the picture to the hood. On its own sheet, cut after the room's, so it replaces the first once it's in (`tools/import_bowling.py`).

```
A single game sprite on a solid flat magenta background (#FF00FF), the same everywhere: no shadows, no gradient, no floor, no glow, no frame. A bowling alley ball return as seen by a bowler standing on the approach just to its left, from about head height, looking down the lanes toward the pins: the near end of the return at the bottom of the picture, the whole thing running straight away from the viewer up the picture in gentle perspective, narrowing toward the top. Nearest the viewer, the end of a short rack of two steel rails holding five bowling balls in a row going away from the viewer, in deep green, brick red, navy, amber-brown and black marbled finishes, the nearest ball biggest; beyond them, at the top of the picture, a rounded 1970s hood in cream and brown moulded fibreglass, its dark open mouth facing the viewer, where the balls come out. A short pedestal under the near end. Seen from above at about thirty degrees, so the tops of the balls and the top of the hood show. Warm light from lamps overhead catches the tops of the balls and the hood. Gritty graphic-novel art to match the attached plate: bold black ink outlines, cel shading, muted desaturated colours, clear at a small size. Nothing magenta or pink in the sprite. No people, no hands, no lane, no text, no letters, no numbers.
```
