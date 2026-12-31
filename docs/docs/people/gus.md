*Core · the Levee · Starflare floor and office; coffee under the rocket sign*

## Look

Very heavyset (Teddy from Bob's Burgers without the beanie, as an artist reference only), silver hair combed back, his dad's old Starflare dinner jacket straining at the buttons, all dark red, lapels included, with no bow tie (Mike, 2026-10-30), a chipped coffee mug with the rocket logo.

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). Every pose is full body and standing, facing the viewer or turned toward the viewer's left (the character's own right), with nothing in the hands; anything a character holds is an insert (Mike, 2026-10-30). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Drawn** (Mike, 2026-11-09): `Images/Characters/gus.png`, sliced into the five dinner-jacket poses from the sheet. `gus_hunched` and `gus_new_jacket` aren't drawn yet.

**Proposed, not settled:** the whole new-jacket outfit (the docs say only "a jacket that fits").

**Sheet prompt** (16:9, dinner jacket outfit):

```
Full-body expression sheet: 5 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Gus: a very heavyset white man in his late 50s, a broad, round, kind face, clean-shaven, silver hair combed back. An old supper-club dinner jacket, all dark red, lapels too, straining at the buttons, a white shirt with an open collar and no tie, black trousers, worn black shoes.
Panels: 1) chin up, proud, a warm tired smile, one hand open in welcome; 2) smile gone, eyes down, hands clasped over his belly; 3) mid-story, one hand raised, gazing toward the viewer's left, nostalgic; 4) shoulders slumped, head bowed, hands hanging at his sides, ashamed; 5) standing easy, hands in his trouser pockets, a small warm smile.
```

**Outfits** (paste one as `[CHARACTER]` in the single-pose prompt):

*Dinner jacket* (default):

```
Gus: a very heavyset white man in his late 50s, a broad, round, kind face, clean-shaven, silver hair combed back. An old supper-club dinner jacket, all dark red, lapels too, straining at the buttons, a white shirt with an open collar and no tie, black trousers, worn black shoes.
```

*New jacket*:

```
Gus: a very heavyset white man in his late 50s, a broad, round, kind face, clean-shaven, silver hair combed back. A plain charcoal suit jacket that fits him well, a white shirt open at the collar, charcoal trousers, polished black shoes.
```

| Pose tag | Outfit | Pose line | Used for |
| --- | --- | --- | --- |
| `gus_neutral` | Dinner jacket | standing easy, hands in his trouser pockets, a small warm smile | Default: any ordinary line, neutral to warm (Mike, 2026-11-09) |
| `gus_welcome` | Dinner jacket | chin up, proud, a warm tired smile, one hand open in welcome | "Anyway. Coffee?"; greeting you at the Flare |
| `gus_eyes_down` | Dinner jacket | smile gone, eyes down, hands clasped over his belly | His tell, hiding the debt (the chipped mug is now an insert) |
| `gus_old_days` | Dinner jacket | mid-story, one hand raised, gazing toward the viewer's left, nostalgic | Changing the subject to the old days |
| `gus_confession` | Dinner jacket | shoulders slumped, head bowed, hands hanging at his sides, ashamed | A4.1, the confession |
| `gus_hunched` | Dinner jacket | hunched forward, jacket hanging open, hands deep in his trouser pockets, staring at the floor, exhausted | The Cinder Room, A1.9 and A4.2 |
| `gus_new_jacket` | New jacket | standing straight, hands folded in front of him, a small quiet smile | Opening night, as a guest (O1) |

## Insert prompts

For ChatGPT. An insert is a square close-up panel. Portraits keep their hands empty, so whatever this character holds or hands over gets one. The how-to, the avoid lists (including the one for inserts with a hand in frame) and the settings are on [Plate prompts](#plates). Each prompt carries the light of the place where its scene happens. Each tag is also the image's file name and the scene's `# insert:` tag.

**Proposed, not settled:** what the IOU is written on; the Flare's chip design (coral and cream clay, a rocket inlay).

### The chipped mug

One of Alice's three touches, never captioned: he chipped it the night she died and has drunk from the chip since. It's also his tell when he's hiding the debt (`gus_eyes_down`). His office and the floor, acts 1 and 2.

`gus_mug` (insert, square 1:1)

```
Close-up insert panel. A white diner coffee mug with a small coral rocket logo, a chip broken out of its rim, a little coffee left inside, on a cluttered walnut office desk. Glowing gold light from old bulbs and lamps, heavy black shadows. Palette: maroon, brass, cream, dark wood and dark blue-green, with coral accents. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The IOU

S6, the Cinder Room: lend him cash and he signs you an IOU. It's the only paper on him that survives the sale, and at A4.5 it can go into Wren's pile. The amount and his signature are added in layout.

`gus_iou` (insert, square 1:1)

```
Close-up insert panel. A small sheet torn from a notepad, folded once and opened again, a few blank handwritten lines and a signature line, lying on green card-table felt beside a few casino chips. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The IOU, torn up

Tearing it up in front of him (S6). Make it from the IOU.

`gus_iou_torn` (insert, square 1:1)

```
Close-up insert panel. The same small notepad sheet torn in two, the halves lying apart on green card-table felt beside a few casino chips. Night: teal and coral neon, chrome highlights. Palette: teal, coral, chrome, rust. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no people, no text, no lettering; labels blank.
```

### The lucky chip

The Flare's last night (A3.3): he presses one of the Flare's own chips into your hand. His hand is in frame; use the hand avoid list. Afterwards it sits in Items: Troy buys it for almost nothing, and it's first on the rival's list (A4.8).

`gus_lucky_chip` (insert, square 1:1)

```
Close-up insert panel. A heavyset older white man's hand, the cuff of a dark red dinner jacket over a white shirt cuff at the wrist, holding out a single coral-and-cream clay casino chip with a small rocket inlay between thumb and forefinger. Glowing gold light from old bulbs and lamps, heavy black shadows. Palette: maroon, brass, cream, dark wood and dark blue-green, with coral accents. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, one hand only, no face, no text, no lettering; labels blank.
```

## Backstory

Late 50s, the son of the founder, Mr. Hamilton, who created the Starflare in an old office building on the Levee's waterfront and opened it as a rocket-age supper club (Mike, 2026-12-28). Gus was nearly born there: his mother went into labor at a supper-club table, and his dad finished the set before he drove her. He grew up under the planetarium ceiling, doing homework at the bar while Pete, three years older and already busing, taught him to count a rack by eye. He was the owner's boy, so everyone was kind and nobody was straight with him, and he learned to fill a silence with a story about the old days. When the license came, his dad ran the floor and Gus ran the room: comps, birthdays, the band's bar tab. He always dreamed of expanding the place into a proper hotel and casino, but he could never quite get the funds or the investors (Mike, 2026-12-28).

He married Alice, Dot's younger sister, the winter the piano arrived (Mike, 2026-10-27). She picked the piano, repainted the lounge's star ceiling with one constellation wrong on purpose, and told him he was a host, not a gambler, and should stay one. His dad died about fifteen years before the game, when Stella was ten, and left him the Flare, the dinner jacket and a stack of markers nobody had ever called in, because Mr. Hamilton believed a debt between friends wasn't one (Mike, 2026-10-28).

He started going under the Stacks to the Cinder Room after a bad year. Casino war suited him: no choices, nothing to be good at. The night Alice died he was at a war table with his phone silenced in his coat. Dot called the Flare, and Pete said he'd left after closing; she called his phone from two until four, and Alice died in the ambulance with Dot holding her hand (Mike 2026-10-27). He chipped the rocket mug that night when he finally looked at the phone, and has drunk from the chip ever since. Stella, who was twelve, was told he was doing the books; he has never told her otherwise. After the funeral Dot asked him, through Pete, for one thing, her mother's recipe box, which had gone to Alice when she married. He said no, because a box on his shelf meant Alice hadn't finished leaving, and the silence became a break (Mike 2026-10-28).

About six years before the game, drunk, he lost the staff payroll at Rosa's table; she dealt him back to even, the overhead camera saw her hands and not his face, and he let her take the fall. He kept the only wide-angle tape, and he has not said her name since. The commission's penalty ordered a modern camera system he couldn't afford. About four years before the game Wren offered hers for a fraction of the cost; when he refused, her people showed him Cinder Room footage of himself at a war table and threatened to send it to Stella and the commission, so he signed knowing it was Umbra. The cameras cost him far less than they were worth because the real payment is the data. When Bennett found out, Gus had to wipe out Richard's remaining markers; he recorded the squeeze on a desk recorder, put it with the contract in a box rented in Richard's name, gave Richard the key (M4), the closest he could get to an apology without making one (Mike, 2026-10-28), and arranged room 9 through Pete. He borrows from Ray personally, off the Flare's books, and has quietly remortgaged his house.

By the time you arrive he is the kindest man in the Levee and hasn't finished a sentence in years. Every true thing about him is held by someone else: the footage by Wren, the key by Richard, Alice's name by Dot, the numbers by Stella, and after the fall, the tape by Bennett.

## Personality

Proud, sentimental, stubborn, bad with money. He always dreamed of making the Flare a proper hotel and casino and never got the money together (Mike, 2026-12-28). What he has is the place as his father left it and his wife decorated it, and he wants to keep it. What he needs is to stop being the keeper of the dead: the jacket was his dad's, the piano and the ceiling were Alice's, the pin is his dad's gift to Pete. Nothing in the Flare is his except the habit that's killing it. He gives you coffee because it's the only thing in the building that's his to give. His phone sits face-up on the office desk in every scene; nobody explains it.

## Story

You meet him on your first Flare visit (coffee, rubbing the spaceman's boot) and care builds slowly from small things. The photo of the two sisters is on his office shelf, with a tin recipe box under it (an insert, no caption). Alice's three touches are inserts you can find in acts 1 and 2, never captioned: the piano, covered as the Flare declines; the wrong constellation in the lounge's star ceiling, which Stella points out while telling a story about her dad; and the chip in the mug (Mike, 2026-10-27). At A1.9 you see him in the Cinder Room, the only player with his phone on the felt. Ray's first visit to his office is a warning that the markers are due (A1.10); the collection comes later, in act 2 (A2.1). A "friend of Ray's" buys the Flare and clears his debt (really Revaris Technologies; Gus signs knowing it's the mob and, ashamed, keeps the buyer secret. Umbra, through Revaris, then puts the land into the Levee Stadium District, with Bennett pushing it through). The sale clears all his old debts to Ray; your S6 IOU, if you hold it, is the only paper that survives, because he owes it to you (Mike, 2026-10-29).

He doesn't believe their promise to keep the Flare open and keep him on; he tells himself he does, and says it out loud to the regulars ("nothing's changing, they gave me their word"), because the alternative is admitting he sold his dad's place to the people who blackmailed him. Pressed, he changes the subject. A3.1 breaks the lie (audit 3.11).

On the Flare's last night (A3.3) he is in the office boxing the photo of the sisters, and the recipe box goes in the same carton. Ask about the box and he changes the subject; or help him tape the carton shut. That night he presses one of the Flare's own chips into your hand, his lucky chip. After the closing it can't be cashed anywhere; it's worth nothing except to him, and Troy buys it for almost nothing (Mike, 2026-10-30).

At A4.1 he crosses the river for the first time in the game and confesses at the Slack Water picnic table, where nothing records: he sold his dad's place to the people who blackmailed him. Dot watches from the office door and doesn't come out. You forgive him, hold it over him, or tell Stella (Mike, 2026-10-27). At A4.2 he is gambling harder than ever; you get him out of the Cinder Room (Ray walks him up the stairs himself if you gave Ray the drive back) and drive him over the Long Bridge before dawn to Dot's lot, where she says "Two ten," her first words to him since the funeral (Mike, 2026-10-28). If you told Stella, she is there too.

At A4.5 Wren offers the opposite of A4.2: "Bring him to the Cinder Room. Keep him playing. I'll hold the paper." At his lowest, Gus signs new markers to Umbra against his remortgaged house, and you are the one who put him at the table; your S6 IOU goes into the pile if you hold it. If he has already quit, her offer is the drive only. She needs him silent because he signed the camera deal and the sale knowing who she was, her old leash on him is spent (he holds no license after the sale, and Stella may already know), and solving M1 would put him in front of the commission (Mike, 2026-10-29). On the clean Ed route the sale is undone only if Gus testifies that he was blackmailed, admitting in public that he gambled and signed knowing; that needs his A4.1 confession and his trust. If Wren returns the name early to stop the case, he is spared the testimony (Mike, 2026-10-30).

Winning the Starflare name back for him by leverage, clean or dirty, is act 4. His trust is ordinary NPC standing plus a few flag checks.

**His turn is the recipe box** (Mike, 2026-10-28). In act 5, once he has quit (A4.2) and R1 has progress, he drives over the water on his own and puts the box on Dot's desk: "It was always half yours. I should have said so at the funeral." Plate: the lot, morning. Insert: the box on her desk. A two-shot across the desk, a pose swap for Dot, then a black panel. It's the first scene where he finishes a sentence.

**Act 5 and the endings.** Gus never owns the new Starflare and is never its licensed host; he retires (Mike, 2026-10-27). In O1, when act 5 opens, he signs the name he got back over to you in one short scene (Mike, 2026-10-30). At the hearing (A5.7) he sits beside you as the man who signed the camera contract, called to attend, not to apply, and the hard question is about him: did he know what he was signing, and when did you find out. Telling the truth names him in the record and bars him from ever running or hosting a licensed floor; dressing it up is a lie told for him while he says nothing; "take it" (only if you heard his confession) keeps him out of the record. He never thanks you out loud. On opening night he is a guest: he cuts the ribbon in a jacket that fits and doesn't play, and the old jacket hangs in the new lounge by the piano. He still says "my dad's place" about the Field over in the Levee, and means it kindly (Mike, 2026-10-28). When Rosa stops at the door, he says "Rosa." Nothing else. He says "Alice" once, at the end. In O4 he hosts the regulars' floor; in O5 he greets at the Aurelian. In O6 he quits, makes up with Dot and Stella and stops fighting for the name; the visits are at the Slack Water picnic table, and later a sober Gus can ask you to reopen (Mike, 2026-10-29). In O10 you sold him to Wren.

**The bad ending inside the good one.** If you never did A4.2 and he never turned, O1 still happens, but Gus is unchanged: a proud man in a dead man's jacket at somebody else's opening, who goes back to the Cinder Room within a season. The post-game has one scene of Gus "out for a walk" at 2am, with the recipe box still on the seat of his car; you can follow him or not, and following him can start the help-him-quit thread late. The Flare got its name back; Gus didn't.

## Voice

Long, warm, nostalgic sentences that trail off. Talks about "my dad's place"; never says the word "debt". Says "she" and "my wife," and says "Alice" exactly once, at the end. Never says Rosa's name until the door. Nobody calls him Mr. Hamilton; if anyone tries, he says "That was my dad." Lies by changing the subject to the old days. *"You should've seen this floor when the band played. Anyway. Coffee?"*

### Voice sheet (settled 2026-10-18; write every line of dialogue to this)

| Rhythm | Says / never says | Lies by | Sample line |
| --- | --- | --- | --- |
| Long, warm, nostalgic sentences that trail off | Talks about "my dad's place"; never says the word "debt"; "she" and "my wife," never "Alice" until the end (Mike, 2026-10-27); never "Rosa" until the door; "That was my dad" if anyone calls him Mr. Hamilton (Mike, 2026-10-29) | Changing the subject to the old days | "You should've seen this floor when the band played. Anyway. Coffee?" / "She made a pot roast you'd cross the river for. Anyway. Coffee?" / "She picked the piano. Did you know that? Anyway." / To Dot, act 5: "It was always half yours. I should have said so at the funeral." (Mike, 2026-10-28) |

## Related

Dot, Stella, Pete, Rosa, Ray, Bennett, Wren, Tae, Jalen, Richard (the key), Mr. Hamilton (his dad, the founder).

## Planning record

*From the cast table in task 6, with the date each detail was settled.*

- **Listed as:** Gus (Core)
- **Role:** Owner of the Starflare Club. The founder's son (settled 2026-10-17; the founder is Mr. Hamilton, named by Mike 2026-10-22, so the family surname is Hamilton if a story needs it): his father created the Starflare in the rocket age, in an old office building (Mike, 2026-12-28); Gus grew up in the place and inherited it with its debts and secrets; late 50s, proud, sentimental, stubborn, bad with money. He secretly signed Wren's camera deal knowing it was Umbra: the commission ordered new cameras after Rosa's payroll night, Wren offered hers for a fraction of the cost, and when he refused she blackmailed him with Cinder Room footage of his gambling (2026-10-22; see task 8). Look (Mike, 2026-10-17; final 2026-10-23): very heavyset, very much like Teddy from Bob's Burgers but without the beanie (a reference for the artist only; the portrait must be original); silver hair combed back; his dad's old Starflare dinner jacket, straining at the buttons; a chipped coffee mug with the rocket logo. Family (settled 2026-10-17): a late wife whose touches are all over the Flare, which is why he can't let go; she was Dot's sister, so Dot is his sister-in-law (Mike, 2026-10-17). It's a reveal, not an intro: Dot never mentions it, and you find out later (for example, a framed photo of the two sisters in Gus's office). They haven't really spoken since the funeral, and each quietly asks you how the other is doing; bringing them back together is a small feel-good thread. Keep family links like this rare so Northlight feels big; and a grown daughter who loves him, thinks the Flare is killing him, and quietly takes meetings with the Aurelian (Superseded 2026-10-30: "Hamilton" is only for the founder; Gus and Stella have no surname in the game.)
- **Ties to:** The Flare
- **Hangouts:** Starflare floor and office; coffee under the rocket sign
- **Hook:** You meet him on your first Flare visit; his fate is the Flare's

## Proposals from the review

*From the 18 Oct 2026 Story and Character Review, not yet settled.*

- **Tell (proposal):** pose: Proud chin-up swaps to looking at the mug; prop: Chipped rocket mug, empty; means: He's hiding the debt or has been gambling
