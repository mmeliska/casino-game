## About

Your first home: the weekly motel you start in, and one of the three places that refuse Revaris cameras (Dot's guests' privacy). Dot works the desk and asks what brings you to Northlight. The rocket sign is visible across the river from the lot. The motel sits on the north bank where the river bends west for a short stretch, facing the First Levee Bank on the south bank (Mike, 2026-11-02).

**Room 9.** Richard, Bennett's father, lives here. Bennett pays the bill weekly and never visits the room, but most Tuesdays he sits in his car in the lot. Umbra watches the door in person, since the motel refuses cameras. Key details: the weekly envelope drop Dot sees, Richard's key on a lanyard, and War with Richard at the picnic table in the lot.

**The picnic table.** Gus confesses here (A4.1), the visits in O6 happen here, and Richard plays War here (A3.7). Truth is told where nothing records.

**Who has the desk** (Mike, 2026-12-19). The desk is staggered: Curtis and Doreen work about 40 hours a week each, and Dot picks up the rest, 88 hours (Mike, 2026-12-19). Dot always starts at 6:00 a.m., and stays until 10:00 p.m. Sunday to Wednesday and until 2:00 p.m. Thursday to Saturday. Tuesday to Saturday nights, 10:00 p.m. to 6:00 a.m., it's [Curtis](#curtis), in his 30s and a little worn down (Mike, 2026-12-19), who takes old radios apart. [Doreen](#doreen), a grad student paying her way (Mike, 2026-12-19), has 2:00 to 10:00 p.m. Thursday to Saturday, and Sunday and Monday nights (the two swapped, Mike, 2026-12-19). Both are walk-ons, and both portraits are in the game (drawn by Mike, 2026-12-19) (names, traits, lines and the change-over times proposed, Claude, 2026-12-19). Dot's questions and hints wait for Dot, but she's up at any hour on night one, or when she has a scene for you.

**Hours, waiting and sleep** (Mike, 2026-12-13). The motel never closes. On night one Dot points you to Kasia's with "That's Kasia's Tap. Open till midnight, later on weekends." (Mike, 2026-12-13; it was "She keeps late hours", true now only on Friday and Saturday). In your room you can watch TV or browse the internet for an hour, or until the next slot or until a place you know opens; each wait ends on a short piece: on the TV, local news, the Field, Opening Day, tomorrow's weather, ballgames, ads for the casinos over the bridge; on the internet, the classifieds (jobs), forums, old stories about the Flare and the mills (pool contents proposed, Claude, 2026-12-13). Your room's one other action is Sleep: 8 hours, never waking before 6:00 a.m., so stay out till 3:00 a.m. and you're up at 11:00. There's no stash in the room; your money is one bankroll (see "Time and pacing" in the [GDD](#gdd)).

## Schedule

Who has the desk: about 40 hours a week each for Curtis and Doreen, and 88 for Dot. The motel never closes. A late night goes with the evening before it, so Saturday's runs into Sunday morning. Dot is also in whenever she has a scene for you, and at any hour until you've met Kasia. Starting values, to tune, from the game's `Hours.cs`; change both together.

```schedule
Monday | 6-22 Dot; 22-30 Doreen
Tuesday | 6-22 Dot; 22-30 Curtis
Wednesday | 6-22 Dot; 22-30 Curtis
Thursday | 6-14 Dot; 14-22 Doreen; 22-30 Curtis
Friday | 6-14 Dot; 14-22 Doreen; 22-30 Curtis
Saturday | 6-14 Dot; 14-22 Doreen; 22-30 Curtis
Sunday | 6-22 Dot; 22-30 Doreen
```

## Look and mood

Backwater's key light: sodium streetlamps and the motel's own sign. The lot looks across the river at the Levee, so the Starflare's rocket sign is a small coral glow on the far bank until the Flare is demolished at the ground-breaking (A3.5); plates for act 4 on leave it out. This framing is one of the game's two big compositions: the yacht deck later shows the same city from the other side of the climb.

## Plate prompts

For ChatGPT. A plate is a background with no people; an insert is a close-up of one of the place's props. The how-to, the avoid lists and the settings are on [Plate prompts](#plates). Each tag is also the image's file name and the scene's `# plate:` or `# insert:` tag.

**Proposed, not settled:** a one-storey L-shaped row of rooms with doors onto the lot; the picnic table at the river edge of the lot; the office's wood-panelled desk, key board and bell.

### The lot at night

The game's first image (A1.1): you pull in, and across the river the rocket sign glows. Also any night scene in the lot. Generate this one first; the yacht deck copies its framing.

`motel_lot_night` (plate, portrait 9:16)

```
Background plate, no people. A cracked asphalt motel parking lot at the edge of a wide river, a low row of motel room doors along the right, one tall blank motel sign glowing. Across the black river in the upper left, a distant downtown with mill chimneys trailing smoke and one small glowing coral rocket-shaped neon sign. Puddles reflect the light. Timeless retro details. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The lot before dawn

You drive Gus over the Long Bridge to Dot's lot (A4.2), where Dot says "Two ten." Make it from the night lot as the reference, so it's the same lot. The rocket sign is left out: this is act 4, after the Flare has closed.

`motel_lot_dawn` (plate, portrait 9:16)

```
Background plate, no people. A cracked asphalt motel parking lot at the edge of a wide river, a low row of motel room doors along the right, the office door lit. Across the river in the upper left, a distant downtown with mill chimneys trailing smoke against the paling sky. Before dawn: cold blue-grey light, the last sodium lamps still on. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The picnic table by day

War with Richard (A3.7), Gus's confession while Dot watches from the office door (A4.1), Richard and Bennett's reconcile (A4.4: "You could have knocked"), and the visits with a sober Gus in O6.

`motel_picnic_day` (plate, portrait 9:16)

```
Background plate, no people. A weathered wooden picnic table on a strip of patchy grass at the river edge of a small motel lot, the motel office door in the background on the left. The river and the far bank's mill chimneys trailing smoke behind. Timeless retro details. Clear, busy daylight. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The picnic table at night

Night scenes at the table: Dot's stories, a late game of War, a talk nobody records. The far bank has no rocket sign, so it works in every act.

`motel_picnic_night` (plate, portrait 9:16)

```
Background plate, no people. A weathered wooden picnic table on patchy grass at the river edge of a small motel lot under one sodium lamp. Across the black river in the upper left, a distant downtown with mill chimneys trailing smoke and scattered lights. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The office desk at night

Checking in and signing the register (A1.1); Dot's warning about Ray (A1.5); Dot's stories over time (R10). Dot stands behind the desk.

`motel_office_night` (plate, portrait 9:16)

```
Background plate, no people. A small motel office: a worn wood-panelled front desk across the middle of the frame, a board of room keys on hooks behind it, a desk bell, a small old television, a window onto the dark lot. Timeless retro details. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The office desk by day

Daytime visits to the desk, and the weekly envelope drop Dot sees. Make it from the night office.

`motel_office_day` (plate, portrait 9:16)

```
Background plate, no people. A small motel office: a worn wood-panelled front desk across the middle of the frame, a board of room keys on hooks behind it, a desk bell, a small old television, sunlight through the window onto the lot. Timeless retro details. Clear, busy daylight. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### Room 9's door

The quiet man's door (R10, M4); Umbra's men knocking with Richard's old markers (A4.4). Night.

`motel_room9_door` (plate, portrait 9:16)

```
Background plate, no people. A motel room door on an outdoor walkway, a single bulb above it, a curtained window beside it with a faint light behind, a parked sedan in the lot behind. The door number plate is blank. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The lot in the morning

Gus's turn (act 5, after A4.2): he drives over on his own and puts Alice's mother's recipe box on Dot's desk (R1). Make it from the night lot.

`motel_lot_morning` (plate, portrait 9:16)

```
Background plate, no people. A cracked asphalt motel parking lot at the edge of a wide river in early morning, a low row of motel room doors along the right, the office door on the left, one old sedan parked. Across the river in the upper left, a distant downtown with mill chimneys trailing smoke. Clear, busy daylight. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The lot before dawn, the sedan

A dark sedan in the lot before dawn, watching room 9's door (M4); Bennett in his car most Tuesdays. Make it from the dawn lot.

`motel_lot_dawn_sedan` (plate, portrait 9:16)

```
Background plate, no people. A cracked asphalt motel parking lot before dawn, a low row of motel room doors along the right with one door lit by a bulb, a dark sedan parked facing it with its lights off, the river behind. Before dawn: cold blue-grey light, the last sodium lamps still on. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### Your room

Your weekly room: waking up, going to sleep, the phone at night.

`motel_room_night` (plate, portrait 9:16)

```
Background plate, no people. A cheap motel room: a single bed with a thin cover, a bedside lamp, a dresser with a small old television, a curtained window with sodium light leaking in. Timeless retro details. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The register

The register turned around for you to sign (A1.1). The name, the Mr./Ms. box and Dot's handwriting are added in layout.

`motel_register` (insert, square 1:1)

```
Close-up insert panel. An open guest register book on a worn wooden counter, turned to face the viewer, a ballpoint pen on a chain beside it, the lines empty. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The register, torn

If you sell Gus out (O10), Dot tears your page out of the register. Make it from the register. Never in the same act as Kasia's ledger.

`motel_register_torn` (insert, square 1:1)

```
Close-up insert panel. An open guest register book on a worn wooden counter, a page torn out at the spine leaving a ragged stub, a ballpoint pen on a chain beside it. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The recipe box

The tin recipe box on Dot's desk, set down by Gus (R1, act 5). Uncaptioned.

`motel_recipe_box` (insert, square 1:1)

```
Close-up insert panel. A small dented tin recipe box set on a worn wooden motel front desk beside a desk bell. Clear, busy daylight. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The car window

Knocking on Bennett's car window in the lot: he lowers it an inch and says "Go to bed."

`motel_sedan_window` (insert, square 1:1)

```
Close-up insert panel. The driver's window of a dark sedan at night, lowered about an inch, the inside dark, rain beads on the glass, a sodium lamp reflected in it. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```
