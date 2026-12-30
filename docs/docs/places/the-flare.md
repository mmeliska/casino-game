## About

Gus's rocket-age casino, the Starflare Club, called "the Flare": once the best in the city, now slowly fading. Gus's father, Mr. Hamilton, created it in an old office building, first as a supper club; the casino license came later. Gus always dreamed of expanding it into a proper hotel and casino, but he could never quite get the funds or the investors, so it has no hotel (Mike, 2026-12-28). It stands on the Levee's waterfront where the river bends and meets the canal, across the water from the Slack Water Motel (Mike, 2026-11-02).

| District | Games | Bets | Getting in | Who you'll find |
| --- | --- | --- | --- | --- |
| The Levee | Rocket-themed slots, video poker, blackjack, craps, roulette, poker, keno, the Rocket Wheel | $5–$100 | Anyone | Gus, Pete, Jalen, Stella, the regulars (Walt, Lorraine, Augie), Miles/Audrey in the lounge, Ray at the bar (from A1.5 on) |

**Hours** (Mike, 2026-12-13). Never closes, like every casino: when everything on the dry side is shut, the casino is still there. Waiting here is nursing a coffee, and the wait ends on floor talk, big players or the staff (pool contents proposed, Claude, 2026-12-13; see "Time and pacing" in the [GDD](#gdd)).

**The slots** (planned, not built): a rocket machine on the order of the slot proof-of-concept screens' Rocket Jackpot (Mike, 2026-12-08: `Images/Slots/_concepts.png`), a chrome-finned cabinet with rockets, atoms and ringed planets on its reels. Its reels, odds and name wait until the Flare's floor is built; its cabinet and symbols will be made like Bridgehead's (**The slot machine** on [Bridgehead](#bridgehead)).

**At the doors.** Any arrival with no story beat opens with whoever's out front saying hello, by the hour and the weather, out of the staff you've met: Gus by day with his coffee and whenever it storms or bites; Gus or Pete in the afternoon; any of the three in the evening; Pete or Jalen after midnight and in the rain and snow after dark; Jalen with ice water on a hot night. A few shuffled lines each (Mike, 2026-11-26; proposed, to tune).

**Gus's office.** Where Gus's secrets live: the tape of Rosa's table and the framed photo of Dot and her sister Alice.

**The lounge.** A half-empty piano lounge; Miles or Audrey plays nightly and overhears everything. The piano is covered as the Flare declines. Alice picked the piano and repainted the lounge's star ceiling with one constellation wrong on purpose.

**The rocket sign** stays on the empty Flare until demolition, which comes right before the stadium's construction starts at the ground-breaking (A3.5; Mike, 2026-10-31). Then it goes into the District's storage until the District restores it and hangs it over the Starflare Field gate as a heritage piece. It's lost if the Flare burns first (O9). In outcome 5 Tae takes it from storage or the gate (Mike, 2026-10-29). The new Starflare always gets a brand-new sign.

**The spaceman.** A life-size chrome astronaut statue by the front doors, waving. Regulars rub his boot toe for luck, worn shiny. If you helped the trucker (S3), he's saved on the last night: he leaves before dawn strapped down on the trucker's flatbed, and later stands in the new Starflare's lobby. If you didn't, the District's crew bolts a cover over him that night and hauls him away with the rest before the doors are chained, and he's gone for good (proposed, Claude, 2026-12-30). Either way his plinth is empty from then on, on the condemned front and the burned shell (Mike, 2026-12-30).

**The condemned notice.** One blank white notice taped inside the chained doors; the game lays the words over it, so nothing is painted into the art (Mike, 2026-12-30): "CONDEMNED. Do not enter. City of Northlight." (wording proposed, Claude, 2026-12-30).

**The burned shell.** If Umbra torches the empty Flare before demolition (O9), it's a setback you play through, not an ending: the Field is built on the burned site on its normal schedule (Mike, 2026-10-29).

## Schedule

Never closes. Nobody has set shifts yet. Who says hello at the doors goes by the hour, out of the staff you've met (proposed, to tune):

```schedule
Gus | 6-24 Gus
Pete | 12-30 Pete
Jalen | 17-30 Jalen
```

The weather changes it, too: see **At the doors** above.

## Look and mood

The Levee's key light is this sign, flickering. Teal, coral, chrome and rust; the Stacks outside every window. **Let decline show:** the floor plate gets darker over time (more lights out, a roped-off table, the bucket under the roof leak, the piano covered) without anyone saying so. Each stage is its own plate, generated from the first so it stays the same room.

## Plate prompts

For ChatGPT. A plate is a background with no people; an insert is a close-up of one of the place's props. The how-to, the avoid lists and the settings are on [Plate prompts](#plates). Each tag is also the image's file name and the scene's `# plate:` or `# insert:` tag.

**Drawn** (Mike, 2026-11-09; the front redrawn 2026-12-29): the source images are in `Images/Locations/starflare`; each is in the game under the tag below, as a wide 16:9 plate. The Flare is a two-storey red-brick office building with a railing round its flat roof, and the coral rocket sign stands on an open frame up there, as you see it across the river from the Slack Water. Added on below are low wings with curtained windows and a wide canopy edged in bulbs and a thin line of teal, on two columns. On the left a pylon carries a gold starburst over a bulb-lit sign that says "Starflare", the one place the name is painted into the art. The chrome spaceman waves to the left of the glass doors. The river is behind the building, so the Stacks aren't in this view: they are what you see coming out of the doors (Mike, 2026-12-28). Every front is redrawn (Mike, 2026-12-30). **Still the old sign** until it's redrawn: the close-up of the rocket, `flare_rocket_sign`. Inside, a deep navy carpet with coral starbursts, starburst chandeliers, neon cove lighting and rocket-themed slots. Gus's office (redrawn, Mike, 2026-11-25) has dark panelled walls, shelves with a model rocket, an old radio and a photo of two girls, a red tufted leather chair behind a wooden desk trimmed in chrome, and a window across the water to the Slack Water Motel's sign and the city. The nine inserts below, from the spaceman's boot to the tape, are drawn too (Mike, 2026-11-25), in `Images/Objects/` under their tags; the four that A1.6 and A1.7 use are in the game.

| Source | Tag |
| --- | --- |
| `outside_day`, `_day_rain`, `_day_snow` | `flare_front_day`, `_day_rain`, `_day_winter` |
| `outside_night`, `_night_rain`, `_night_snow` | `flare_front_night`, `_night_rain`, `_night_winter` |
| `outside_night_banner` | `flare_front_night_banner` |
| `outside_predawn_covered` | `flare_front_dawn_covered` |
| `outside_predawn_truck` | `flare_front_dawn_flatbed` |
| `outside_condemned` | `flare_front_condemned` |
| `outside_day_burned` | `flare_burned_day` |
| `floor`, `floor_closed` | `flare_floor_night`, `flare_floor_night_decline` |
| `bar`, `bar_closed` | `flare_bar_night`, `flare_bar_night_decline` |
| `lounge`, `lounge_closed` | `flare_lounge_night`, `flare_lounge_night_covered` |
| `inside_gus_office_day`, `_night`, each with `_rain` and `_snow` | `flare_office_day`, `flare_office_night`, each with `_rain` and `_winter` |

The `_closed` sources are the decline stage (Mike, 2026-11-09). `outside_day_snow` came out a different size; it's scaled and cropped to match the other fronts. Not drawn yet: the floor's last season and last night, the dark pit, the boxed-up office, the count room, the basement and every insert.

**Proposed, not settled:** the count room and basement.

### Out front at night

Arriving at the Flare (A1.6): coffee with Gus under the rocket sign, rubbing the spaceman's boot. Generate first; every front variant comes from it. Day and night, each in clear weather, rain and snow (`_rain`, `_winter`).

`flare_front_night` (plate, landscape 16:9)

```
Background plate, no people. The front of an old red-brick office building turned rocket-age supper-club casino: plain rows of office windows upstairs, a flat roof with a railing and a coral neon rocket sign on an open metal frame, a wide entrance canopy edged with bulbs and a thin line of teal neon on two columns, glass doors, a pylon in the upper left with a large gold starburst above a blank bulb-lit sign, a life-size chrome astronaut statue waving beside the doors. Timeless retro details. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### Out front by day

Daytime visits. Make it from the night front.

`flare_front_day` (plate, landscape 16:9)

```
Background plate, no people. The front of an old red-brick office building turned rocket-age supper-club casino in daylight: plain rows of office windows upstairs, a flat roof with a railing and a neon rocket sign on an open metal frame, a wide entrance canopy on two columns, its bulbs off, glass doors, a pylon in the upper left with a large gold starburst above a blank sign, a chrome astronaut statue waving beside the doors, paint faded. Clear, neutral afternoon daylight. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The floor, the last season

Act 3 before the closing (A3.1): the stadium drawing taped to the cage glass, the Rocket Wheel roped off, the floor emptier. Make it from the declining floor.

`flare_floor_night_lastseason` (plate, portrait 9:16)

```
Background plate, no people. Inside a fading rocket-age casino floor: a deep teal carpet with coral starbursts, half the starburst lights dark, the big Rocket Wheel on the far wall roped off with a velvet rope, a cashier's cage with a large architectural drawing taped to its glass, a bucket under a ceiling stain. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### Out front, the banner

Act 3 (A3.1): a banner hung on the rocket sign by Bennett's people, under the rocket and over the roof's edge (drawn, Mike, 2026-12-30); a phone held upright opens on it. The banner is blank; its words (FOR THE LEVEE) go in layout. Attach `outside_night.png` and edit it, wide like the other fronts; save it as `outside_night_banner.png` (Mike, 2026-12-30).

`flare_front_night_banner` (plate, landscape 16:9)

```
Edit this image. Add one long, plain white cloth banner on the roof, tied with yellow rope to the legs of the coral rocket sign's metal frame. It hangs below the rocket, down over the roof railing to just above the upstairs windows, half as wide again as the rocket, reaching across the three middle windows without covering them, with a few creases and a slight sag. The banner is clean, bright white, completely blank and faces the viewer. It doesn't cover the rocket. The coral neon above throws a faint glow along its top edge. Keep the night sky, the lit signs, the bulbs and the lamps as they are, and keep the teal line on the canopy thin and faint. The chrome astronaut statue still waves beside the doors. Keep everything else exactly the same: the framing and image size, the two-storey red-brick building and its roof railing, the canopy and its two columns, the low wings, the planters and the dry paving. Same style as the original: gritty graphic-novel background art, bold clean black ink outlines, heavy shadows, cel shading, muted colours, with no added grain, specks or texture. No people, no smoke stacks or chimneys. The only lettering is the "Starflare" already on the sign.
```

### Out front, the spaceman covered

The last night without the trucker (A3.3): the District's crew has bolted a cover over the spaceman. Attach `outside_night.png` and edit it (Mike, 2026-12-30).

`flare_front_dawn_covered` (plate, landscape 16:9)

```
Edit this image to show the same casino just before dawn on its last night. Change the sky to deep grey-blue, with a thin band of paler light low down on the left, no stars, and let a little of that cold light fall on the brick and the paving. Keep the coral rocket sign, the gold starburst, the bulbs and the lamps lit, but slightly fainter against the paler sky, and keep the teal line on the canopy thin and faint. Cover the chrome astronaut statue completely with a heavy grey tarp, roped round the middle and bolted down to its round plinth, so only his shape shows, one arm still raised under the cloth. Dry paving. Palette: brick red, coral, maroon, brass and cream under grey-blue. Keep everything else exactly the same: the framing and image size, the two-storey red-brick building and its roof railing, the canopy and its two columns, the low wings, the planters and the paving. Same style as the original: gritty graphic-novel background art, bold clean black ink outlines, heavy shadows, cel shading, muted colours, with no added grain, specks or texture. No people, no smoke stacks or chimneys. The only lettering is the "Starflare" already on the sign.
```

### Out front, the flatbed

The last night with the trucker (S3): the spaceman is strapped down on his flatbed, ready to go. As drawn (Mike, 2026-12-30), the blankets cover all of him but his chrome boots. Attach `outside_night.png` and edit it (Mike, 2026-12-30).

`flare_front_dawn_flatbed` (plate, landscape 16:9)

```
Edit this image to show the same casino just before dawn on its last night. Change the sky to deep grey-blue, with a thin band of paler light low down on the left, no stars, and let a little of that cold light fall on the brick and the paving. Keep the coral rocket sign, the gold starburst, the bulbs and the lamps lit, but slightly fainter against the paler sky, and keep the teal line on the canopy thin and faint. Take the chrome astronaut statue off its round plinth, leaving the plinth empty beside the doors. Add an old, well-kept dark green flatbed truck parked side-on across the right half of the paving, in front of the right-hand column, facing left, with nobody in it and no markings on its doors. The same statue lies on his back on the flatbed, wrapped in grey moving blankets and held by yellow straps, with his helmet and his raised, waving hand showing. Keep the empty plinth and the glass doors in clear view to the left of the truck. The truck's wheels stand on the paving in the same perspective, with a soft shadow under it. Dry paving. Palette: brick red, coral, maroon, brass and cream under grey-blue. Keep everything else exactly the same: the framing and image size, the two-storey red-brick building and its roof railing, the canopy and its two columns, the low wings, the planters and the paving. Same style as the original: gritty graphic-novel background art, bold clean black ink outlines, heavy shadows, cel shading, muted colours, with no added grain, specks or texture. No people, no smoke stacks or chimneys. The only lettering is the "Starflare" already on the sign.
```

### Out front, condemned

After the last night (A3.5): the empty Flare waiting for demolition, the rocket sign still on. The spaceman is gone whichever way the last night went, so his plinth is empty, and the notice is blank, with its words in layout (Mike, 2026-12-30). Attach `outside_night.png` and edit it (Mike, 2026-12-30).

`flare_front_condemned` (plate, landscape 16:9)

```
Edit this image to show the same casino at night, closed, empty and condemned. The coral rocket sign on the roof is the only thing still lit, and it throws a faint coral glow on the roof railing and the top of the brick. Turn off everything else: the gold starburst, the bulbs round the sign and the canopy, the teal line on the canopy, the ceiling lights, the strips on the columns, the wall lamps, the upstairs windows and every lamp inside. The rooms behind the glass are dark and empty, with no tables, chairs or slot machines. Chain and padlock the brass door handles, and tape a plain blank white notice to the inside of the glass. Remove the chrome astronaut statue, leaving its round plinth empty. Add a low chain-link construction fence along the front of the building, open in the middle so the doors are in clear view. The planters are overgrown and going brown, with a few weeds in the joints of the paving and dead leaves against the wall. Dim, cold moonlight so the building still reads clearly. Dry paving. Palette: brick red, faded maroon, dull brass and grey under navy, with coral only on the rocket. Keep everything else exactly the same: the framing and image size, the two-storey red-brick building and its roof railing, the canopy and its two columns, the low wings, the shape of the planters and the paving. Same style as the original: gritty graphic-novel background art, bold clean black ink outlines, heavy shadows, cel shading, muted colours, with no added grain, specks or texture. No people, no smoke stacks or chimneys. The only lettering is the "Starflare" already on the sign, unlit; the notice is blank.
```

### The burned shell

Outcome O9: the empty Flare torched by Umbra. The rocket sign is gone with it, and the spaceman's plinth is already empty. Attach `outside_day.png` and edit it (Mike, 2026-12-30).

`flare_burned_day` (plate, landscape 16:9)

```
Edit this image to show the burned-out shell of the same building, days after a fire, under a flat grey overcast sky. The brick walls still stand but are blackened with soot above every window. The roof has fallen in, with charred beams showing over the broken top of the walls, and the roof railing is bent and partly gone. Remove the coral rocket completely, leaving only its charred, twisted, empty frame. The canopy sags and has broken in the middle, with its bulbs smashed and its edge scorched and no teal line left; its two columns still stand. All the glass is gone, and through the doors and windows there is only black, burned wreckage. The pylon on the left is scorched, its gold starburst gone but for a bare broken stub, and the sign panel is burned black and blank. Remove the chrome astronaut statue, leaving its round plinth empty and sooty. The planters are burned bare. Fallen brick, charred wood and ash lie along the foot of the building, with the paving clear in the foreground. Add a low chain-link construction fence along the front, open in the middle. No flames, no smoke, no lights on. Flat, cold, neutral daylight. Palette: soot black, brick red, ash grey and tarnished brass. Keep the framing and image size, the angle of view, and the position and outline of the building, the canopy, the pylon, the planters and the paving exactly the same, so it is plainly the same place. Same style as the original: gritty graphic-novel background art, bold clean black ink outlines, heavy shadows, cel shading, muted colours, with no added grain, specks or texture. No people, no smoke stacks or chimneys. No lettering anywhere.
```

### The floor

The Flare in act 1: half-empty but lit (A1.6, A1.7). The base for every floor stage.

`flare_floor_night` (plate, landscape 16:9)

```
Background plate, no people. Inside a rocket-age casino floor: a deep teal carpet with coral starbursts, blackjack and roulette tables, rows of rocket-themed slot machines on the left, starburst chandeliers, a bar along the far wall, half the stools empty. Timeless retro details. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The floor, declining

The decline shows (A1.7 on, act 2): dark floor lights, a bucket under the roof leak, a roped-off table. Make it from the floor plate.

`flare_floor_night_decline` (plate, landscape 16:9)

```
Background plate, no people. Inside a fading rocket-age casino floor: a deep teal carpet with coral starbursts, half the starburst lights dark, one table roped off with a velvet rope, a plastic bucket on the carpet under a ceiling stain, slot machines on the left with some screens dark. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The floor, the last night

The last night on the floor (A3.3): a wake, every game open, every light on one last time, the band photo off the wall.

`flare_floor_lastnight` (plate, portrait 9:16)

```
Background plate, no people. Inside a rocket-age casino floor on its last night: every starburst light on, every table uncovered, the Rocket Wheel big-wheel game lit on the far wall, glasses and chips left on tables, a pale rectangle on the wall where a photo hung, cardboard boxes by the bar. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The dark pit

Pete alone at the dark pit after closing (A3.4). Make it from the floor plate.

`flare_pit_dark` (plate, portrait 9:16)

```
Background plate, no people. A casino pit after closing: blackjack tables with their covers on in a ring, the floor lights off, one work light left on over the pit stand, the rest of the room in deep shadow, far windows showing mill chimneys trailing smoke and a coral glow from the sign. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The bar

Ray at the bar (from A1.5 on). Make it from the floor plate.

`flare_bar_night` (plate, landscape 16:9)

```
Background plate, no people. A rocket-age casino bar: a long curved bar with chrome stools and a mirrored back bar of bottles under a round neon-ringed ceiling, rocket-themed slot machines down the left, a roulette table and a blackjack table in the foreground, a deep navy carpet with coral starbursts, starburst chandeliers. Timeless retro details. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The bar, declining

The bar as the Flare declines: the slot screens dark, the back bar dimmer. Make it from the bar plate.

`flare_bar_night_decline` (plate, landscape 16:9)

```
Background plate, no people. A fading rocket-age casino bar: a long curved bar with chrome stools and a dim back bar of bottles under a round neon-ringed ceiling, rocket-themed slot machines down the left with their screens dark, a roulette table and a blackjack table in the foreground, a deep navy carpet with coral starbursts. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The lounge

The half-empty piano lounge where Miles or Audrey plays (R7); the band photo by the lounge (S4).

`flare_lounge_night` (plate, landscape 16:9)

```
Background plate, no people. A small rocket-age piano lounge: a baby grand piano on a low stage, a painted midnight-blue ceiling of stars and constellations, curved booths, small round tables with candle lamps, mostly empty. Timeless retro details. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The lounge, piano covered

The lounge as the Flare declines: the piano under a cloth. Make it from the lounge plate.

`flare_lounge_night_covered` (plate, landscape 16:9)

```
Background plate, no people. A small rocket-age piano lounge gone quiet: a baby grand piano under a dust cloth on a low stage, a painted midnight-blue star ceiling, empty curved booths, chairs up on some tables. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### Gus's office

Ray's first visit (A1.10), Ray collecting (A2.1), the photo of the two sisters (R1). Day and night, each in clear weather, rain and snow (`_rain`, `_winter`), the weather showing through the window.

`flare_office_night` (plate, landscape 16:9)

```
Background plate, no people. A casino owner's office: a heavy old desk, a leather chair, framed old photographs on wood-panelled walls, a shelf of old videotapes, a window with mill chimneys trailing smoke outside, a lamp. Timeless retro details. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### Gus's office, boxed up

Gus boxing up his office on the last night (A3.3). Make it from the office plate.

`flare_office_boxed` (plate, portrait 9:16)

```
Background plate, no people. A casino owner's office being emptied: a heavy old desk, cardboard boxes half packed on the floor, pale rectangles on the wood-panelled walls where photographs hung, an shelf of old videotapes still in place, a lamp, mill chimneys trailing smoke outside the window. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The count room

Stella counting the last drop (A3.3).

`flare_countroom_night` (plate, portrait 9:16)

```
Background plate, no people. A small casino count room: a steel counting table under a hard overhead light, a money-counting machine, empty cash boxes stacked, a barred cage window in the far wall. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The basement

Tae's father's drum kit in the Flare's basement (S4, A3.3).

`flare_basement` (plate, portrait 9:16)

```
Background plate, no people. A casino basement storeroom: stacked chairs and old slot machine cabinets, and an old drum kit under a dusty sheet with one cymbal showing, one bare bulb. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The spaceman's boot

Rubbing the spaceman's boot for luck (A1.6).

`flare_spaceman_boot` (insert, square 1:1)

```
Close-up insert panel. The boot of a chrome astronaut statue, the toe rubbed bright and shiny, the rest of the chrome dull, neon light glinting on it. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The bucket

The bucket under the roof leak: the Levee's recurring image of decline.

`flare_bucket` (insert, square 1:1)

```
Close-up insert panel. A plastic bucket on a teal casino carpet patterned with coral starbursts, a drip falling into it from above. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The sign, flickering

The rocket sign flickering: half its tubes dark.

`flare_rocket_sign` (insert, square 1:1)

```
Close-up insert panel. Close on a coral-and-teal neon rocket sign against the night sky, half its tubes dark and flickering. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The power notice

Gus's secret (A1.7, Mike 2026-11-25): a past-due notice from the power company on his office desk, a shutoff date on it; he sets his chipped mug down on top of it. What it says goes in the caption, not the art.

`flare_notice` (insert, square 1:1)

```
Close-up insert panel. A utility bill lying on a heavy wooden office desk under lamplight, a large red rubber-stamp mark across the top and one date box circled, the edge of a white coffee mug with a small coral rocket logo at the side of the frame. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The star ceiling

Alice's touch: one constellation wrong on purpose (Stella points it out). Uncaptioned.

`flare_star_ceiling` (insert, square 1:1)

```
Close-up insert panel. A hand-painted midnight-blue lounge ceiling of gold stars and constellation lines. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The covered piano

Alice's touch: the piano, covered as the Flare declines. Uncaptioned.

`flare_piano_covered` (insert, square 1:1)

```
Close-up insert panel. The curve of a baby grand piano under a pale dust cloth, a candle lamp on a table in the foreground. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The band photo

The faded photo of the house band by the lounge (S4); the drummer is Tae's father. It comes off the wall on the last night. Uses the photo avoid list (see the how-to).

`flare_band_photo` (insert, square 1:1)

```
Close-up insert panel. A faded old framed photograph on a wall: a five-piece supper-club house band in matching jackets on a small stage, a drummer at the back, everyone smiling. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no text, no lettering.
```

### The sisters' photo

The framed photo of Dot and her younger sister Alice on Gus's office shelf, with a tin recipe box under it (R1). Use Dot's approved sheet as a reference; Alice's look isn't settled. Uses the photo avoid list.

`flare_sisters_photo` (insert, square 1:1)

```
Close-up insert panel. A framed old photograph on a wooden shelf, a small tin recipe box beneath it: two sisters laughing on a beach, one in each of two bright shirts. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no text, no lettering.
```

### The tape

Gus's old surveillance tape of Rosa's table (M1), on the office shelf.

`flare_tape` (insert, square 1:1)

```
Close-up insert panel. An old videotape in a plain case with a blank label, on a wooden shelf among others, lamplight. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```
