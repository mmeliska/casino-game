## About

Juan's struggling bowling alley. He bought it from the old owner on a handshake payment plan (Mike, 2026-10-30), keeps the ancient pinsetters running with spare parts and stubbornness, and runs dice out back after the last frame; the dice money pays for the parts. Inside, by the bar, a few licensed slots and video poker machines pay real money, like Kasia's (Mike, 2026-11-20; Backwater bars can run licensed terminals). It refuses Revaris cameras (Juan's dice and his regulars). Ed talks straight here.

| District | Games | Bets | Getting in | Who you'll find |
| --- | --- | --- | --- | --- |
| Backwater | Street craps in the back lot; inside, licensed bowling-themed slots and video poker, and the lanes themselves: open bowling for a fee, a league regular may challenge you to a game for money between games, and some Tuesdays a short team asks you to sub; otherwise league night is watch only. The counter sells balls and shoes (spec on [Bowling](#bowling); Mike, 2026-11-23), run by Jeff or Kristi, whoever's on shift (Mike, 2026-12-02). Built in the prototype (2026-11-23): a lane from the desk (Bowling, under its Games; out on the lanes there's no "Bowl", Mike, 2026-12-03 and 2026-12-17), the back button to Jeff or Kristi at the counter, what they sell, and the 8/5 poker machine and the bowling slot (since 2 Dec 2026; Lucky Lanes since 8 Dec) | $1–$20 | Anyone; the late game runs late night, till about 4:00 a.m. (Mike, 2026-12-13), and the back lot is open any time (Mike, 2026-11-20); sweeps likelier when your heat is high | Juan, league regulars; Jeff or Kristi at the front desk; Raffy hiding out later |

**Hours** (Mike, 2026-12-13; starting values, to tune). The Lanes open at 9:00 a.m., the one opening time inside a slot, and stay open through the afternoon and evening until midnight; Tuesday evening is league night, which ends at 10; the lanes are then open to everyone until midnight, the last frame. Late night the front is locked and Juan's dice run in the back lot, from midnight until the game breaks up about 4:00 a.m. (proposed, Claude, 2026-12-13, to tune). The coupon run (A1.3) is an afternoon or evening errand: it works whenever both Kasia's (from noon) and the Lanes are open, and on a Tuesday it lands on league night, when Chuy's team never asks you to sub (Mike, 2026-12-13). Between 6:00 and 9:00 a wait elsewhere can offer "until 9:00, when the Lanes open". Closed, you get the outside plate, a line saying when it opens, and no "Go inside"; the back lot stays open any time. Waiting here is watching the lanes, free, and the wait ends on something from the Lanes: league gossip, Juan's dice, Chuy's team, Jeff's and Kristi's news (see "Time and pacing" in the [GDD](#gdd)).

**The lane shift** (built 2026-12-18). On Tuesdays, Fridays and Saturdays Juan takes someone on from noon to 2:00 (proposed, Claude, 2026-12-18, to tune): "Work the lane shift", out on the lanes, $50 for four hours. Details under "Jobs in the game" in the [GDD](#gdd).

## Schedule

Starting values, to tune, from the game's `Hours.cs`; change both together. The two clerks swap every day, so whoever closed last night opens. Juan takes you on for the lane shift any time from noon to 2:00 p.m., and it runs four hours. His Thursday game is at 8:00 p.m.; he's ready from 7:30 and holds the lane until 9:00.

```schedule
Front doors · every day | 9-24 Open
Front desk · every day | 9-16 Jeff or Kristi; 16-24 The other one
Lane shift · Tue, Fri, Sat | 12-14 Sign on
League · Tuesday | 19-22 League
Juan's game · some Thursdays | 19:30-21 Game
Back lot · every night | 24-28 Dice
```

## The front desk

Two clerks, [Jeff](#jeff) and [Kristi](#kristi), never on together (Mike, 2026-12-02). The day is two back-to-back shifts, morning and night, and they swap every day: whoever closed last night opens this morning. Whoever's on runs the counter (lane fees, rental shoes, the balls and shoes for sale); Juan is under a pinsetter or out on the floor. At the last frame the night clerk locks the front and goes home; the back lot is Juan's.

Whoever's on greets you and asks what they can do for you (Mike, 2026-12-02). Every answer is a line you say to the clerk, since it's a conversation (Mike, 2026-12-02): "I need some information" (first), "Games", "I'd like to buy some equipment", "I'm just here to watch the lanes" and "Nothing, I'm heading back outside". Games (Mike, 2026-12-17; replaces "I'd like a lane" and "I'd like to play the betting games", each a line to the clerk) is the place's games as tiles, as everywhere: Bowling, Video Poker and Slots, the clerk out of the picture while you choose; "I need some information" opens a second menu: "Tell me about bowling", "Tell me about the betting games", "Heard any good gossip?" and "That's all, thanks". The equipment is "I'll take the urethane ball, $40" and so on. A choice that opens another menu carries a right-pointing arrow (Mike, 2026-12-02). The clerk stays standing at the desk while you choose, chat and shop (Mike, 2026-12-02).

The machines by the counter (Mike, 2026-12-02): 8/5 Jacks or Better video poker, about 97% back, between Kasia's 9/6 and Bridgehead's 6/5; and a bowling slot about 90% back. That slot is **Lucky Lanes** (Mike, 2026-12-08, from his mock-ups, `Images/Slots/_lucky_lanes_mockup_tall.png` and `_wide.png`), which replaced the three-reel Ten Pin of 2026-12-02 (strikes, spares, pins and balls with blanks between them, one payline; its cutout cabinet was drawn and is set aside in `Images/Slots/tenpin_cabinet.png`).

**Lucky Lanes** (strips and pays proposed, Claude, 2026-12-08): five reels, three rows showing, no blanks. Eight symbols: a 7, STRIKE!, SPARE, a lane (seen down the lane to its pins), a rack of pins, a pair of bowling shoes, a red ball and a blue ball. Five lines: the three rows, a V and an upside-down V. $1 a credit, 1 to 3 credits a line. You pick how many lines you play (Mike, 2026-12-08): the Lines button on the bar steps 1, 2, 3, 4, 5 and round to 1, switching them on in that order (the middle row first, then the top, the bottom, the V and the upside-down V), so a spin costs $1 to $15. Every line pays back the same, so fewer lines is cheaper at the same odds. Numbered tabs at each end of each line, in a strip of glass each side of the reels so they never cover a symbol (Mike, 2026-12-09), are lit in the line's colour while you play it; when you change lines, the live ones are drawn across the reels for two seconds, and a win draws the lines that won while it lights up. Max plays every line you can cover, then every credit. Every sitting starts on the cheapest bet, one credit on one line, as an old reel machine waits for your first coin (Mike, 2026-12-08). A line pays three, four or five of a kind from the left reel; the red and blue balls count as one ("any ball"). Each line pays its best match. Per credit on a line:

| In a row | 5 | 4 | 3 |
| --- | --- | --- | --- |
| 7 | 1,000 (2,000 at max bet) | 200 | 50 |
| STRIKE! | 400 | 120 | 30 |
| SPARE | 200 | 60 | 20 |
| Lane | 150 | 50 | 15 |
| Pins | 80 | 30 | 12 |
| Shoes | 60 | 25 | 8 |
| Any ball | 40 | 12 | 4 |

Each reel has 20 stops: one 7, one strike, two spares, two lanes, three pins, three shoes, four red and four blue balls, in a different order on each reel. That's 89.6% back, about the Ten Pin's 90%; some line pays about one spin in three, and five 7s come up on a given line once in 3.2 million. The paytable is a row a symbol, a column for each count, at your bet (Pays on the bar), since 21 pays a row each wouldn't fit on a phone; with five lines, no payline stays drawn across the reels: they show only when you change lines or win.

**The screen** (Mike, 2026-12-08, the mock-ups): the machine in front of the alley's brick wall fills the screen, the bars over its topper and base; in landscape the header sits in the top-right corner, as at blackjack. The bar is the slots' own (the caption, −, the bet, +, Max, Pays, Spin; see [Bridgehead](#bridgehead)), not the mock-ups' chips. The picture is `luckylanes_cabinet`, a full scene, with `luckylanes_cabinet_wide` for landscape, and the symbols `luckylanes_symbols` (prompts under **Lucky Lanes** below). All three are drawn (Mike, 2026-12-08); without them the game would paint a red cabinet with LUCKY LANES on the marquee and letter the symbols. The counter plate is redrawn to match (**The shoe counter and the machines** below).

Built in the prototype (Claude, 2026-12-02): "Go inside" plays the greeting of whoever's on shift, ending on "What can I do for you?", and opens on the counter with those answers. Bowling, under Games (asking for a lane; Mike, 2026-12-02 and 2026-12-17): the clerk tells you what the first game costs ($2, plus $2 rental shoes until you own a pair), and you answer "Sounds good." or "Actually, never mind.", which takes you back to the desk; short of the cost, the clerk says so and there's nothing to take. Taking it, you're out on the lanes (Raffy's scenes or the league's ask first, if one's due), and the clerk tells you your lane, 1 to 20 at random, and the game starts. Lane six plays its own oil. On a sub night the clerk sends you to Chuy's team on lane four and the match starts. While the league has the lanes and you're not subbing, it's still there, but the clerk tells you the league has every lane till ten and you can watch, and there's nothing to take (Mike, 2026-12-06; lines proposed, Claude). It used to be left off the menu, which read as missing. Getting up from a machine is a break point, with a line about how it went, and back to the desk. Under "I need some information", each answer is the clerk on shift (bowling: the lane fee and shoes, the regulars' challenges, league night and subbing; the games: the two machines; the gossip: a small Lanes story, a different one each time), never the back lot, then back to the questions (lines proposed, Claude). "I'd like to buy some equipment" lists the balls and shoes you can pay for, and isn't offered when there's none. "I'm just here to watch the lanes" takes you out to the lanes. From the lanes the back button is "Go to the counter" (Mike, 2026-12-17; it used to step outside), back to the same answers without a second greeting; leaving the building is the desk's "Nothing, I'm heading back outside". The desk is the only way to a lane: out on the lanes there's no "Bowl" (Mike, 2026-12-03), except "Bowl for Chuy's team" on a sub night, when the team is waiting out there. Out on the lanes Juan leaves you be: you call him over with "Find and talk to Juan" (Mike, 2026-12-17; he used to come over once a visit, Mike, 2026-12-02). He comes over on his own only with news: after Kasia's wedding, to tell you about the Starflare (A1.6), once, unless Raffy's scene or the league's ask already has him in it that visit, or he's out back running the late game. Out to bowl, he never interrupts your game. Your first game ever, the clerk fetches him to walk you through a shot; after that you can ask him for advice while you bowl ("Ask Juan for advice": the game waits while you step off the lane and ask him about each step of a throw or scoring; see [Bowling](#bowling)), and when you're done bowling you're watching the lanes (Mike, 2026-12-02). Leaving his questions with the back button, a casual gets "Have a good one. Holler if you need me." (Mike, 2026-12-17; it was "Anytime.", the answer to a "Thanks, Juan." that the back button replaced). He gives you his name when you first meet him, taking Kasia's coupons ("Tell her thanks. I'm Juan, by the way. This is my place."), and doesn't introduce himself again (Mike, 2026-12-17; it used to wait for the first time he came over, "We never did names"). While you're watching the lanes there's always "Find and talk to Juan", the same questions, except during the late game, when he's out back (Mike, 2026-12-02). The shifts change at 4 p.m. (proposed); the night clerk locks up at midnight (Mike, 2026-12-13). If the shift changes while you're out on the lanes and the clerk now on has never met you, they introduce themselves when you come back to the desk, once (Mike, 2026-12-02); one you've met just asks what you need. The coupons night (A1.3) starts at the desk too (Mike, 2026-12-03): the clerk on shift greets you, sees Kasia's box, sends you out to Juan on the lanes, and says to come back to the counter if you need anything after. Juan takes the box out on the lanes, and then you're watching the lanes, with the back button to the clerk's menu (no second greeting). Chuy's team never asks you to sub on the coupons night, even when it's a short Tuesday (Mike, 2026-12-03); the next short Tuesday, they can.

## Look and mood

The bowling-alley sign is one of Backwater's key lights. Inside: league night, worn lanes, old pinsetters. Out back: asphalt, a bare bulb, dice. If Umbra's push succeeds (R3), lane six goes dark; if a raid is traced to you, a sign about the pinsetters appears in the window.

## Plate prompts

For ChatGPT. A plate is a background with no people; an insert is a close-up of one of the place's props. The how-to, the avoid lists and the settings are on [Plate prompts](#plates). Each tag is also the image's file name and the scene's `# plate:` or `# insert:` tag.

Twenty lanes (Mike, 2026-12-02). **Proposed, not settled:** the alley's sign as a big blank bowling-pin shape; the shoe counter beside the machines; the back lot's chalk circle under a bulb. The late game is street craps on the asphalt, never a felt table (Mike, 2026-11-20).

**The back lot as drawn** (Mike, 2026-11-20): the chalk circle sits on a concrete pad under a lean-to roof on steel posts, by the steel back door and its bulb; the dice go off the alley's own brick wall. A dumpster, a drain grate, a chain-link fence and the lit mill beyond. Six plates: `lanes_backlot_day`, `_night`, each with `_rain` and `_winter`.

### Outside, the sign

Arriving at the Lanes; the coupons delivery (A1.3). Day and night, each in clear weather, rain and snow (`_rain`, `_winter`). Make the others from the night front.

`lanes_front_night` (plate, landscape 16:9)

```
Background plate, no people. A low old bowling alley building on a Backwater street, a tall vintage sign shaped like a bowling pin glowing above it, a small parking lot with puddles, a mill chimney in the distance. Timeless retro details. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The lanes

League night, Juan at work, Raffy hiding out (A1.5, R3). Generate this first as the base for the lane-six variant.

`lanes_lanes_night` (plate, portrait 9:16)

```
Background plate, no people. Inside an old bowling alley: worn wooden lanes running away from the viewer, pins lit at the far end, retro scoring consoles and moulded seats in the foreground, a low ceiling with long light boxes. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The lanes on league night

Tuesdays 7 to 10, while the league has the lanes: bowlers on the approaches, teammates on the seats, every scoreboard lit. Drawn for the alt style (Mike, 2026-12-02); in the game the inside screen shows it while the league is on, and the everyday lanes in a style that hasn't drawn it. Make it from the lanes plate (proposed prompt, Claude).

`lanes_league_night` (plate, landscape 16:9)

```
Background plate. Inside an old bowling alley on league night: worn wooden lanes running away from the viewer, pins lit at the far end, every scoreboard lit, a few bowlers mid-delivery on the approaches and teammates sitting in the moulded seats around the retro scoring consoles in the foreground, bags at their feet. Night: cool blue shadows, warm light boxes overhead, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height. No text, no lettering; scoreboards show only blurred numbers.
```

### The lanes, lane six dark

After Umbra wins at the Lanes (R3): one lane's lights out. Make it from the lanes plate.

`lanes_lanes_night_lane6` (plate, portrait 9:16)

```
Background plate, no people. Inside an old bowling alley: worn wooden lanes running away from the viewer, pins lit at the far end except one lane that is completely dark, retro scoring consoles and moulded seats in the foreground. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The shoe counter and the machines

Playing the machines; Jeff or Kristi at the counter; Ed talking straight. Drawn (Mike, 2026-11-24), landscape 16:9 rather than portrait: the counter with the shoe cubbies behind it, the machines at the left and the lanes off to the right; a portrait screen centres on the counter (focus 0.55). In the game as the counter screen ("Go to the counter").

**Redrawn** (Mike, 2026-12-09): the machines at the left are now the Lanes' own, the navy video poker machine and three Lucky Lanes, as they look up close. It was made as an edit of the first drawing, with `luckylanes_cabinet` attached, and saved over `Images/Locations/millstone_lanes/inside_counter.png` (then `python3 tools/import_plates.py`):

```
Edit the attached bowling alley counter picture. Keep everything exactly as it is (the counter, the shoe cubbies, the sign, the lamps, the carpet, the stools, the video poker machine, the light) and change only the three slot machines to the left of the counter: make them three copies of the attached Lucky Lanes slot machine, a red cabinet with brass trim, "Lucky Lanes" in cream script on its arched navy marquee with a red ball and pins, glowing amber columns either side of its reels. Same size, place and angle as the machines they replace, side by side along the wall, their reel windows lit, showing bowling balls, pins and shoes. No people.
```
`lanes_counter_night` (plate, portrait 9:16)

```
Background plate, no people. An old bowling alley's front counter with cubbyholes of rental shoes behind it, a short row of glowing slot and video poker machines along the left wall, a worn carpet with a geometric pattern. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### Lucky Lanes

The Lanes' slot machine (Mike, 2026-12-08): three pictures, all made from Mike's mock-ups, in one ChatGPT chat. **Drawn** (Mike, 2026-12-08) and in the game: the tall scene's window is 51% of its width, the wide copy's 27%, and the sheet cut into its eight symbols. Save each in `Images/Slots/` under its name and run `python3 tools/import_slots.py` after each; it says "full scene" when it reads one, and how big the window is. Each prompt is complete; paste the whole thing. The game draws the reels, so the window is left empty: if reels creep back in, send "Fill the reel window completely with solid flat #FF00FF magenta, edge to edge inside its frame. Change nothing else."

`luckylanes_cabinet.png` (portrait 2:3): attach `Images/Slots/_lucky_lanes_mockup_tall.png`

```
Edit the attached picture, portrait 2:3. Keep the Lucky Lanes slot machine, the brick wall and the style exactly as they are, and change only these:
1. Remove the game's panels drawn over the picture: the money and date panel across the top and the buttons panel across the bottom. Continue the brick wall, the machine's topper and its base where they were, so nothing of the panels is left.
2. Make the machine a little smaller and keep it centred, about two thirds of the picture's width, with brick showing at both sides and both glowing amber side columns fully in view. Its reel window stays a little above the middle of the picture.
3. Empty the reel window: replace everything inside it (the reels and every symbol) with one flat patch of solid magenta (#FF00FF), edge to edge inside the window's frame, nothing in it at all: no reels, no symbols, no glass, no glow. The only magenta anywhere is the window.
No people, no text other than the machine's name.
```

`luckylanes_cabinet_wide.png` (landscape 3:2): in the same chat, attach `Images/Slots/_lucky_lanes_mockup_wide.png`

```
Now the same for this landscape picture, landscape 3:2: keep the machine exactly as in the picture you just made (the same design, the same empty magenta reel window), centred, its reel window a little above the middle, with the brick wall running to both edges. Remove the game's panels drawn over it (the money panel in the top-right corner and the buttons panel along the bottom) and continue the wall and the machine where they were. The reel window is one flat patch of solid magenta (#FF00FF) with nothing in it; the only magenta anywhere is the window. No people, no text other than the machine's name.
```

`luckylanes_symbols.png` (square 1:1): tags `luckylanes_seven`, `luckylanes_strike`, `luckylanes_spare`, `luckylanes_lane`, `luckylanes_pins`, `luckylanes_shoes`, `luckylanes_redball`, `luckylanes_blueball`. In the same chat, with the tall mock-up attached:

```
A sheet of the slot machine reel symbols from the attached picture, each a separate illustration, laid out in a grid of three rows (three, three and two) with wide empty space between them, none touching. Solid flat magenta background (#FF00FF), the same everywhere: no tiles, no reel strip, no frames, no shadows, no gradient. Each symbol centred in its own cell, all the same size, filling most of the cell, drawn exactly in the style of the attached picture's symbols. Nothing magenta or pink in the symbols. Eight symbols, in this order: a red 7 on a navy starburst; the word STRIKE! in a yellow and red starburst; the word SPARE on a red and navy oval badge with a small star; a bowling lane seen straight down the lane to its lit pins; a rack of ten white pins with red neck stripes; a pair of red and cream bowling shoes; a glossy red bowling ball; a glossy blue bowling ball. The only lettering is the 7, STRIKE! and SPARE.
```

### The video poker machine

The 8/5 machine by the counter (Mike, 2026-12-09): one picture, made like Bridgehead's (**The video poker machine** on [Bridgehead](#bridgehead), for the tool and the checks), and framed like Lucky Lanes so the two machines sit the same on screen. Saved in `Images/VideoPoker/` and brought in with `python3 tools/import_slots.py`. Drawn and in the game (Mike, 2026-12-09); without the picture the game paints a dark cabinet with brass trim round the screen.

`lanes_cabinet.png` (full scene, portrait 2:3): attach two pictures, `Images/Locations/millstone_lanes/inside_counter.png` first (the video poker machine at the far left is the design; its drawing is the style) and `Images/Slots/luckylanes_cabinet.png` second (the framing and the brick wall).

```
A video poker machine standing against the red brick wall of an old bowling alley at night, seen perfectly straight on from directly in front at standing height, in a portrait 2:3 picture. No perspective, no angle, no side panels showing; the machine's left and right halves are mirror images of each other.

The machine is the video poker machine at the far left of the first attached picture; copy its design. A near-black cabinet with polished brass trim, worn at the edges. A lit topper of deep navy framed in brass, with the words "VIDEO POKER" in bold white capitals and a small row of card suits (spade, heart, diamond, club) under them, and a small brass lamp on top. Under the topper the screen in a thick black bezel with a thin brass line round it. Below the screen a brass-edged button deck that juts out a little, with a row of five square lit buttons (cream, and one blue at the right end); then the tall black lower cabinet with a brass edge and a scuffed metal kick plate. No stool, no stickers.

Framing: match the second attached picture (the Lucky Lanes machine and its wall), using it for how the machine sits in the picture and for the wall behind, not for the machine's design. The machine centred and about two thirds of the picture's width, with brick showing at both sides. The lamp about one eighth of the way down. The screen about half the picture's width and a little wider than it is tall, its top edge about a quarter of the way down and its bottom edge just above the middle. The button deck just below the middle, the lower cabinet ending about four fifths of the way down, and only its plain dark base below that, running off the bottom edge.

Behind the machine: the alley's old red brick wall, as in the second picture. At the far right edge, the red side of the Lucky Lanes slot machine standing beside it, cut off by the picture's edge. Night: warm lamplight, the topper and the buttons glowing. Palette: brick red, navy, brass, warm amber.

The screen is an empty cut-out: a plain rectangle of solid flat magenta (#FF00FF) filling the whole opening inside the bezel. Nothing inside it at all: no paytable, no cards, no words, no glass, no reflections, no shading, no glow. The only magenta anywhere is the screen; nothing else is magenta or pink.

Style: match the first attached picture's drawing exactly: bold black ink outlines, flat colour fills with hard-edged cel-shaded shadows, muted colours. Not a 3D render: no soft airbrushed shading, no bloom, no photographic texture. No people, no text other than the words "VIDEO POKER".
```

`lanes_cabinet_wide.png` (full scene, landscape 3:2): in the same chat, with no new attachment

```
Now the same scene as a landscape 3:2 picture. Keep the machine exactly as in the picture you just made: the same design, the same empty magenta screen, perfectly straight on, centred. Show the whole machine from its lamp down to its lower cabinet, its screen's top edge about a quarter of the way down and its bottom edge at the middle. Extend the brick wall to both edges: the whole red Lucky Lanes slot machine beside it to the right with its reel window dark, and a wall lamp and the edge of a framed picture to the left. The screen is one flat patch of solid magenta (#FF00FF) with nothing in it; the only magenta anywhere is the screen. No people, no text other than the words "VIDEO POKER" and the slot machine's name.
```

### Bowling: the lane

Not a plate: the lane is built as geometry and drawn with four repeating textures, `lane_boards`, `lane_approach`, `lane_gutter` and `lane_masking`, whose prompts are on [Bowling](#bowling) (Mike, 2026-11-24). This replaces `lanes_lane_pov`.

### Bowling: the deck from above

The close-up for the hit, looking straight down.

`lanes_deck_top` (square 1:1; drawn as `Images/Bowling/lanes_pin_deck.png` and brought in as the bowling game's `deck_top`, Mike, 2026-11-24)

```
Close-up insert panel, looking straight down from above onto the empty pin deck at the end of a bowling lane: polished pale wood with the ten pin spots marked as small dark dots in a triangle, point toward the bottom of the frame, the gutters down both sides, the dark steel kickback walls beyond them, and the black pit across the top edge. Flat top-down view, no perspective, the deck filling the square. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, No people, no pins, no ball, no text, no lettering.
```

### Behind the pinsetters

Juan's machine room behind the pins: where he fixes the pinsetters and where Raffy hides (R3), and where he shows you a weighted die.

`lanes_pinsetters_night` (plate, portrait 9:16)

```
Background plate, no people. A cramped machine room behind bowling pins: big old mechanical pinsetters with chains and gears, a workbench with tools and spare parts, a single caged work light. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The back lot

The real-money dice after the last frame (A1.3, S1, R3).

`lanes_backlot_night` (plate, portrait 9:16)

```
Background plate, no people. A back lot behind a bowling alley: wet asphalt, a chalk circle on the ground against the foot of a low brick wall, a steel back door with a bare bulb above it, a dumpster, steam rising from a grate, a mill chimney beyond the fence. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel background art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours, realistic perspective. Eye-level view from standing height, open floor in the lower middle of the frame. No people, no text, no lettering; signs blank.
```

### The loaded die

Juan shows you how to spot a weighted die (R3).

`lanes_dice` (insert, square 1:1)

```
Close-up insert panel. Two dice resting on wet asphalt by a chalk line, one slightly worn on a corner, lit by a bare bulb. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```
