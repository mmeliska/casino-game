## About

Kasia's dad's old tavern at the mill gate (he was a businessman, not a mill man). Licensed video machines at the bar (Backwater allows those and no other gambling), pull tabs from under the counter, and cards in the back room. It refuses Revaris cameras (her back room). Your first credit is her ledger.

| District | Games | Bets | Getting in | Who you'll find |
| --- | --- | --- | --- | --- |
| Backwater | Poker, blackjack, licensed reel slots and video poker, pull tabs | $1–$50 | Bar open to all (the machines are licensed; the pull tabs are illegal but too small for Ed to care); back room by Kasia's invitation, once you've done her two jobs (the bar-back shift and the coupons to Juan; A1.3) | Kasia, Rosa dealing the back room, Raffy on night one |

**Hours** (Mike, 2026-12-13; starting values, to tune). The bar opens at noon and is open through the afternoon and evening; on Friday and Saturday it stays open late, with last call at 2:00 a.m. (proposed, Claude, 2026-12-13, to tune). It's closed in the morning, while the bar-back stocks it. Rosa deals the back room five nights, Wednesday to Sunday evenings and late on Friday and Saturday; Monday and Tuesday are her nights off, so Tuesday is a Lanes night. Closing time is taught once as a story moment on night one (Mike, 2026-12-13): it's a Monday, you arrive in the city at 8:00 p.m. and are at the bar by about 8:30, and at midnight she closes; you finish your hand and she sends you home, which ends the first evening and leads into the walk back and sleep. Her pierogi line becomes "Kitchen closes at ten, but there's pierogi left if you're not fussy." (it was "closed at ten", which a 6:00 p.m. start made wrong). A Monday is also Rosa's night off. Closed, you get the front plate, a line saying when it opens, and no "Go inside"; at closing time you finish your hand and you're outside. Waiting here is nursing a beer ($3), and the wait ends on something from the bar: the regulars talking, Kasia's asides, Rosa's nights, who's in trouble (see "Time and pacing" in the [GDD](#gdd)).

**The bar-back shift is booked** (Mike, 2026-12-13). When Kasia offers the A1.3 shift she books you for the next night, eight o'clock till close, $60 cash. That night the bar has "Tie on the apron" from 7:30 to 9:00 (to tune); later than that, the night is missed. Walking in after a missed night, she has a word ("You were due at eight, and the ice didn't fill itself.") and books you for the next night again; each miss leans flaky, and the job is never taken away, as the back room waits on it.

**The steady job** (Mike, 2026-12-13). After her two jobs (A1.3), Kasia offers regular mornings as bar-back, a different job from the A1.3 shift on purpose (Mike, 2026-12-13): that one stays a busy evening behind the bar until close, her tryout; this is the quiet stocking before the doors open, and her offer says so ("I can handle the nights myself. Mornings, I need another pair of hands.", line proposed, Claude, 2026-12-13). The mornings: stocking the bar before she opens, about 8:00 to noon (proposed, Claude, 2026-12-13, to tune), so you finish as she opens and can stay. You choose up to three mornings a week and can change them by asking her. $60 a shift, $40 if you turn up tired. Miss a shift and you lose that day's pay; she remarks after the first and the second, and after three in a row the mornings go to someone else until you ask for them back. Details in "Jobs, the phone and inventory" in the [GDD](#gdd).

## Look and mood

Bar neon and warm wood. By day it's pierogi and regulars; by night the back room is lit by one lamp over the card table. Props carry the history: the local's old meeting sign is still on the back-room door, and Kasia grew up on the stool at the end of the bar. The bar TV is where the city's news arrives (A2.8, the mayor's race in R6, the ground-breaking in A3.5).

## Plate prompts

For ChatGPT. A plate is a background with no people; an insert is a close-up of one of the place's props. The how-to, the avoid lists and the settings are on [Plate prompts](#plates). Each tag is also the image's file name and the scene's `# plate:` or `# insert:` tag.

**Proposed, not settled:** dark wood bar with brass rail; the machines along the wall; green-shaded lamp over the back-room table.

### The front

Where you arrive, on the corner sidewalk across from the mill gate, before you go in. Day and night, each in clear weather, rain and snow (`_rain`, `_winter`). Make the others from the night front.

`kasia_front_night` (plate, landscape 16:9)

```
Background plate, no people. A small old corner tavern on a Backwater street: a two-storey brick building with a dark wood front, two front windows glowing with warm bar light and blank neon beer signs, a heavy wooden door with a small window under a short awning, a blank projecting sign on an iron bracket above the door. Across the street, the dark iron mill gate and a tall mill chimney against the night sky. Wet sidewalk, a sodium streetlamp at the kerb. Timeless retro details. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The bar at night

Night one (A1.2): pull tabs and video poker, Raffy's envelope. Most nights at the Tap.

**Drawn by how busy it is, not by the weather (Mike, 2026-12-12).** The bar was redrawn with no windows, the long bar and its machines down the left and the tables to the right, in six pictures from quiet to packed, saved as `Images/Locations/kasias_tap/inside_1.png` to `inside_6.png`, and with people in them, unlike the prompts below. By day it's 1 or 2 (`kasia_bar_day`, `kasia_bar_day_2`), on weeknights 2, 3 or 4 (`kasia_bar_night`, `_2`, `_3`), and on Friday and Saturday nights, small hours included, 5 or 6 (`kasia_bar_night_weekend`, `_2`). Each set's pictures take turns day by day, so the room isn't the same every visit. There are no rain or snow versions, and the bar is lamplit by day too. `tools/import_plates.py` maps them to their tags.

`kasia_bar_night` (plate, portrait 9:16)

```
Background plate, no people. A Great Lakes neighbourhood tavern: a long dark wood bar with a brass foot rail along the right, stools, a row of old reel machines glowing against the left wall, blank neon beer signs, a small television high in the corner. Wood-panelled walls. Timeless retro details. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The video poker machine

The bar-top machines you play on night one (Mike, 2026-12-09): one picture, made like Bridgehead's (**The video poker machine** on [Bridgehead](#bridgehead), for the tool and the checks). Saved in `Images/VideoPoker/` and brought in with `python3 tools/import_slots.py`. Drawn and in the game (Mike, 2026-12-09); without the picture the game paints a burgundy cabinet with brass trim round the screen.

`kasia_cabinet.png` (full scene, portrait 2:3): attach `Images/Locations/kasias_tap/inside_1.png` (the burgundy machines set on the bar are the design; its drawing is the style).

```
A bar-top video poker machine sitting on the long dark wood bar of a Great Lakes neighbourhood tavern at night, seen from the bar stool in front of it, perfectly straight on, looking squarely at its screen, in a portrait 2:3 picture. No perspective on the machine, no angle; its left and right halves are mirror images of each other.

The machine is one of the burgundy bar-top machines in the attached picture; copy its design: a burgundy cabinet with polished brass edges, worn at the corners, its screen in a thick burgundy bezel with a thin brass line round it. Above the screen a narrow brass-trimmed band with the words "VIDEO POKER" in small cream capitals. Below the screen a short sloped brass lip with a row of five square lit buttons (four amber and one red at the right end) and a coin slot.

Framing: the machine fills about four fifths of the picture's width, centred. The screen about two thirds of the picture's width and a little wider than it is tall, its top edge about three tenths of the way down and its bottom edge a little below the middle. The button lip under it, then the dark wood bar top running across the whole picture with a brass rail along its front edge, filling the bottom quarter. Above and behind the machine, the back bar: shelves of bottles lit warm from below, the brick wall, a pendant lamp's glow, cut off by the top edge.

Night: warm amber bar light, the buttons and the "VIDEO POKER" band glowing. Palette: brick red, burgundy, brass, warm amber, deep navy shadows.

The screen is an empty cut-out: a plain rectangle of solid flat magenta (#FF00FF) filling the whole opening inside the bezel. Nothing inside it at all: no paytable, no cards, no words, no glass, no reflections, no shading, no glow. The only magenta anywhere is the screen; nothing else is magenta or pink.

Style: match the attached picture's drawing exactly: bold black ink outlines, flat colour fills with hard-edged cel-shaded shadows, muted colours. Not a 3D render: no soft airbrushed shading, no bloom, no photographic texture. No people, no text other than the words "VIDEO POKER".
```

`kasia_cabinet_wide.png` (full scene, landscape 3:2): in the same chat, with no new attachment

```
Now the same scene as a landscape 3:2 picture. Keep the machine exactly as in the picture you just made: the same design, the same empty magenta screen, perfectly straight on, centred, its screen's top edge about a quarter of the way down and its bottom edge a little below the middle. Extend the bar sideways: the dark wood bar top and its brass rail running to both edges, the edge of the next bar-top machine cut off at the left, a half-full beer glass on a coaster at the right, and more of the lit back bar behind. The screen is one flat patch of solid magenta (#FF00FF) with nothing in it; the only magenta anywhere is the screen. No people, no text other than the words "VIDEO POKER".
```

### The bar by day

Daytime at the Tap: pierogi, the bar-back shift (A1.3), Kasia's jobs. Also where the bar TV news lands. Now one of the two quietest crowd pictures (see **The bar at night**).

`kasia_bar_day` (plate, portrait 9:16)

```
Background plate, no people. A Great Lakes neighbourhood tavern in daytime: a long dark wood bar with a brass rail along the right, stools, plates of food on the bar, old reel machines against the left wall, sunlight through front windows onto the floor, a small television high in the corner. Clear, busy daylight. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The back room

The card game Rosa deals (A1.3), Umbra's protection offer (R3), Rosa still dealing after the scatter (A3.5), hiring the crew (A5.3). The shade is always down, so this one plate serves any time of day, with no day, rain or snow versions (Mike, 2026-11-04).

`kasia_backroom_night` (plate, portrait 9:16)

```
Background plate, no people. A tavern back room: a round card table with green felt under one green-shaded hanging lamp, folding chairs, a coat rack, stacked beer cases, and on the far wall an old wooden door with a small faded painted sign on it. Deep shadows at the edges. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The wedding reception

The Saturday wedding you work as server or busser (A1.4), and the dance offers. The reception is in the hall upstairs: plank floor, string lights and white drapes across the beams, round tables, the cake table by the far door (Mike, 2026-11-04). Kasia books you for it when you finish her second job; on that Saturday night the Tap shows the way upstairs (Mike, 2026-11-05). Say no, or miss the night, and she asks once more (or rebooks for the next Saturday); a second no or no-show and her cousin's kid works it instead. The shift runs until about 1:00 a.m. and pays $80 from Kasia plus tips, about $40 as a server and $15 as a busser; the busser overhears mill uncles on the Starflare and a grandpa on the man behind Bridgehead's counter (Mike, 2026-11-06). The maid of honor and the bride's brother have portraits; their prompts are on [Portrait prompts](#portraits).

`kasia_wedding_night` (plate, portrait 9:16)

```
Background plate, no people. The hall upstairs over a neighbourhood tavern, dressed for a wedding reception: string lights and white drapes across the ceiling beams, round tables with white tablecloths and centrepieces, a cake table, a small cleared dance floor in the middle, chairs pushed back. Warm and festive. Timeless retro details. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The old meeting sign

The local's old meeting sign on the back-room door: city history without a paragraph. Any lettering goes in layout.

`kasia_meeting_sign` (insert, square 1:1)

```
Close-up insert panel. An old painted wooden sign with a chipped border, screwed to a worn wooden door, brass hinges, scuffs from decades of hands. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The dropped wallet

The fat wallet a regular drops under the rail on your bar-back shift (A1.3).

`kasia_wallet` (insert, square 1:1)

```
Close-up insert panel. A fat, worn brown leather wallet lying half under a brass foot rail on a scuffed wooden floor, the edge of a barstool leg beside it. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The bar TV

The bar TV high in the corner, screen blank so the news is laid in: Starflare Field announced (A2.8), the mayor's race (R6), the ground-breaking date (A3.5).

`kasia_bar_tv` (insert, square 1:1)

```
Close-up insert panel. An old television mounted high in the corner of a tavern, its screen glowing blank grey-blue, bottles on a shelf beneath it. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```
