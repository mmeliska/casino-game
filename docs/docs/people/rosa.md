*Core · Backwater · Kasia's back room (also near the Prairie Queen landing)*

## Look

Late 40s, short, with warm medium-brown skin, full, rounded cheeks and lines around her eyes and mouth (Mike, 2026-10-30), hair pinned up with a pencil, her old dealer's vest with the casino patch torn off. Fast, precise hands are description only.

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). Every pose is full body and standing, facing the viewer or turned toward the viewer's left (the character's own right), with nothing in the hands; anything a character holds is an insert (Mike, 2026-10-30). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Proposed, not settled:** slim build; the exact height; the vest's colour; the shirt, trousers and shoes.

**Sheet prompt** (16:9, dealer outfit):

```
Full-body expression sheet: 4 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Rosa: a short, slim Puerto Rican woman in her late 40s, about 5'1", warm medium-brown skin, full, rounded cheeks, lines around her eyes and mouth, dark hair in a bun with a pencil through it, sharp watchful eyes. A white shirt, an old black dealer's vest with a frayed spot on the chest where a patch was torn off, black trousers, flat black shoes.
Panels: 1) hands loosely clasped in front of her, calm, watchful; 2) one finger raised, a quiet warning look; 3) one hand turned palm-up, explaining, patient; 4) eyes down, hands at her sides, expressionless.
```

**Look** (paste as `[CHARACTER]` in the single-pose prompt):

```
Rosa: a short, slim Puerto Rican woman in her late 40s, about 5'1", warm medium-brown skin, full, rounded cheeks, lines around her eyes and mouth, dark hair in a bun with a pencil through it, sharp watchful eyes. A white shirt, an old black dealer's vest with a frayed spot on the chest where a patch was torn off, black trousers, flat black shoes.
```

| Pose tag | Pose line | Used for |
| --- | --- | --- |
| `rosa_neutral` | hands loosely clasped in front of her, calm, watchful | Default: dealing Kasia's back room (cards are an insert) |
| `rosa_one_finger` | one finger raised, a quiet warning look | Warning you off a hand |
| `rosa_teaching` | one hand turned palm-up, explaining, patient | The five lessons |
| `rosa_eyes_down` | eyes down, hands at her sides, expressionless | The bad route: the Harborlight dealer who doesn't look up |
| `table_rosa` | her table with her painted in, calm, watching you; and `table_rosa_cards` (eyes down), `table_rosa_teaching` (one hand palm-up, explaining), `table_rosa_nod` (the faintest approving look). Table pictures, not poses ([Table felts](#tables); Mike, 2026-11-30; they replaced the `rosa_table` sheet, which looked too small over the table) | Her table: while you bet, a hand is played, she coaches you, after you win |
| `rosa_at_door` | one hand raised to shoulder height as if resting on a door frame, hesitating | Opening night, the door |
| `rosa_landing` | arms folded, looking off toward the viewer's left, distant | The Prairie Queen landing |

## Insert prompts

For ChatGPT. An insert is a square close-up panel. Portraits keep their hands empty, so whatever this character holds or hands over gets one. The how-to, the avoid lists (including the one for inserts with a hand in frame) and the settings are on [Plate prompts](#plates). Each prompt carries the light of the place where its scene happens. Each tag is also the image's file name and the scene's `# insert:` tag.

**Proposed, not settled:** how she deals (one hand, face down).

### The cards

Dealing Kasia's back room. Her hand is in frame; use the hand avoid list.

`rosa_cards` (insert, square 1:1)

```
Close-up insert panel. A small woman's hand with warm medium-brown skin, a white shirt cuff and the edge of a black vest, dealing a playing card face down across green felt with a quick flick. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, one hand only, no face, no text, no lettering; labels blank.
```

### The torn patch

The frayed spot on her vest where the Starflare patch was (M1): for the moment someone looks at it. Her chest is in frame, not her face; use the hand avoid list.

`rosa_vest_patch` (insert, square 1:1)

```
Close-up insert panel. The chest of an old black dealer's vest over a white shirt, close on a frayed rectangle of loose threads and darker cloth where a sewn-on patch was torn away. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, no face, no text, no lettering; labels blank.
```

## Backstory

Puerto Rican. Her mother ran a sewing machine at the uniform plant on the Levee's south end and her father fed a furnace; both came up from Ponce in the last decade the mills were hiring, before the machines came in. She grew up two streets from the Stacks and learned cards from the men on her father's stoop, who played for cigarettes and taught her that a cheat's hands are quieter than an honest man's. She could deal a clean game at twelve and spot a dirty one at fourteen (Mike 2026-10-28).

The Flare hired her at twenty-two, already fading, because Pete watched her shuffle at a dealer-school audition and said nothing, which from Pete is a recommendation. She dealt blackjack on its floor for twenty years and organized the dealers' local in its break room. Then payroll night, about six years before the game: Gus, drunk, sat down at her table with the staff's money and started losing it, so she dealt him back to even. It took forty minutes. Pete was at the pit and didn't look up. The commission only ever saw the overhead dealer camera: Rosa's hands and a strange run of cards, no faces. She said nothing, because saying something meant saying his name, and because the men on the stoop had taught her that the hand that isn't busy doesn't talk. She was blacklisted. She really was guilty, but for a good reason (M1). Gus kept the only wide-angle tape, which shows him in the seat (audit 3.7). The commission's penalty for that night ordered new cameras at the Flare, which opened the door to Wren's deal (M4).

She tore the Starflare patch off the vest the day the letter came and kept wearing the vest: she won't throw away what she's lost, and she won't pretend it's still hers. She was never a Flare regular, and she won't step inside it now. She deals Kasia's back room for cash, and the union pays her dues. She stands at the Prairie Queen landing because the river is the closest she'll get to a licensed floor. She has not seen Gus since. She doesn't hate him; she has put him where she puts everything she can't fix, behind the rules. She teaches the rules to anyone who'll listen, because teaching is the one way to keep her hands in the game. When she tells you faces are for amateurs, she is telling you how she survived (Mike 2026-10-28). The mill local's old sign on Kasia's back-room door is something she looks at once.

## Role

Teaches the player the rules of the games and sharpens their read of tells, never giving certainty. You meet her dealing Kasia's back room, where she quietly warns you off a hand or flags a cheat. The first time is your first hand at her blackjack table, a practice hand on the house that she coaches over the table (Mike, 2026-11-04): her ace showing, she explains insurance and has you take it, the side bet loses, and she says it's your call every time. She teaches the rule, not the answer. You press the buttons she points at (Mike, 2026-11-05). Tied to the dealers' union. If you skip out on Kasia's book, Rosa still deals you but stops warning you off hands. If Kasia takes Umbra's protection, Rosa stops dealing there.

She wants to deal again, licensed, where people can see her hands. What she needs is to stop paying for Gus: his silence has become her rule, and the rule is a cell with the door open.

## Lessons

Her lessons are her confession (Mike 2026-10-28). Five lessons, one per act or trust step, dialogue only, with no hints in the results strip. Each is a true rule and a true memory of payroll night:

| # | The lesson | What it teaches you to look for | What it really is |
| --- | --- | --- | --- |
| 1 | "Watch his hands, not his face. Faces are for amateurs." | Dealer tells on a flagged table | The overhead camera: hands, no faces |
| 2 | "A drunk bets the same whether he's winning or losing. That's how you know." | Opponent tilt in poker | Gus at her table, betting the payroll flat |
| 3 | "A run of cards isn't luck. Count how many hands it took." | The results strip's pattern, only on a table a story moment has flagged | Forty minutes to deal him back to even |
| 4 | "The dealer who's helping you is the one who stops talking." | Kiran's quiet hand (M3) and any dealer a story moment has flagged | Herself, that night |
| 5 | "When the pit comes over, look at who doesn't look up." | Who at a table knows something | Pete, at the pit, who didn't look up |

After M1 is solved, each lesson gets a one-line callback in the past tense the next time it fires, rare and optional: "It took forty minutes."

## Story

- **The hearing** (A5.7): if she is one of your witnesses, she speaks for you and not about herself. If you take the concealment onto your own record ("Take it"), she doesn't know the camera story, but she knows what taking a cost for Gus looks like, and her pose swaps once. Her "never mentions the Starflare" rule holds all game.
- **The door:** on opening night (O1, O2) or the first night of a floor you run (O3, O4), she stops at the door, one finger on the frame, the same gesture as on the felt. Next panel: she's inside. Gus, at the first table, says "Rosa." Nothing else. In O2 Pete says it. No speech; the finger on the frame is the line (Mike 2026-10-28).
- **Badly:** if you ride a crooked table she flagged, or push her into the Flare before her license, she stops teaching. Every later scene is rules only, no reads. Her payoff still fires through M1, but she never walks onto your floor: she deals at the Harborlight, and one night the dealer at your table is her, and she doesn't look up.

## Voice

Precise, quiet, teacherly; rules and odds; never mentions the Starflare. Lies by telling the truth about the wrong thing. *"Watch his hands, not his face. Faces are for amateurs."*

### Voice sheet (settled 2026-10-18; write every line of dialogue to this)

| Rhythm | Says / never says | Lies by | Sample line |
| --- | --- | --- | --- |
| Precise, quiet, teacherly | Rules and odds; never mentions the Starflare | Telling the truth about the wrong thing | "Watch his hands, not his face. Faces are for amateurs." / About Pete: "Is he still wearing the vest buttoned. Good." (Mike, 2026-10-28) / On Kiran, if you called him out: "Watch the hand that isn't busy. His aren't, anymore." (Mike, 2026-10-29) |

## Payoff

Her license, won back in any ending by solving M1. Any act 4 leverage route can trade for Gus's tape as part of its deal; the romance pair (Miles/Audrey) is only the easiest way (Mike, 2026-10-27, OQ 34). If you run a floor (O1, O2, O3, O4) she manages all casino staff; otherwise she deals at the Harborlight.

## Related

Gus (she covered for him), Pete (got her hired; goes quiet at her name), Kasia, Bennett (holds the tape after the fall), Vivian (her lawyer can pull the commission file), Kiran (she may flag his table).

## Planning record

*From the cast table in task 6, with the date each detail was settled.*

- **Listed as:** Rosa (Core)
- **Role:** Blacklisted former dealer
- **Ties to:** The Unions (dealers' local)
- **Hangouts:** Kasia's Tap back room, Prairie Queen landing (never inside the Flare; Starflare bar removed 2026-10-22)
- **Hook:** Why was she blacklisted? (mystery idea). Settled (Mike, 2026-10-17): she really was guilty, but for a noble reason; she teaches you the rules of the games; ultimately you give her a job at the reopened Starflare. Payoff (changed 2026-10-22): her real payoff is her license, won back in any ending by solving the torn patch; the Starflare job is a bonus wherever you run a floor (endings 1 and 2, the Starflare floats, the people's Starflare); at other resting points she deals at the Harborlight. You meet her dealing Kasia's back-room game once Kasia lets you in, and she quietly warns you off a hand or flags a cheat (settled 2026-10-17). Heritage (settled 2026-10-17): Puerto Rican; her parents came up for factory work and she grew up in the Levee. Look (settled 2026-10-17): early 40s, hair pinned up with a pencil, her old dealer's vest with the casino patch torn off; fast, precise hands are a description only, since characters have swapped poses, not animation; her arc and the union backing the Flare tie into the Starflare story

## Proposals from the review

*From the 18 Oct 2026 Story and Character Review, not yet settled.*

- **Companion (proposal):** edge: Teaches tells; flags a bad table; can sit in on a high-stakes hand; joins: After she warns you off a hand at Kasia's and you listen; you lose them: You ride a crooked table she flagged, or push her into the Flare before she's ready
