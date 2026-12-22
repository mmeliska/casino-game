*Core · Backwater · Kasia's Tap*

## Look

Dark hair in a braid, a bar towel over her shoulder, a flannel shirt with the sleeves rolled up. No union pin (Mike, 2026-10-28).

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). Every pose is full body and standing, facing the viewer or turned toward the viewer's left (the character's own right), with nothing in the hands; anything a character holds is an insert (Mike, 2026-10-30). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Proposed, not settled:** sturdy build; dark eyes; the flannel's colours; the T-shirt, jeans and boots.

**Sheet prompt** (16:9, bar outfit):

```
Full-body expression sheet: 4 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Kasia: a Polish-Mexican-American woman in her mid-40s, sturdy, dark hair in a long braid, dark eyes, a no-nonsense face. A red-and-black flannel shirt with the sleeves rolled up over a dark T-shirt, a white bar towel over one shoulder, dark jeans, scuffed brown work boots. No pins or badges.
Panels: 1) hands on her hips, a brisk knowing smile; 2) laughing at her own joke, one hand waving it off; 3) arms folded, unsmiling, one eyebrow up; 4) one hand rubbing the back of her neck, worried, looking off toward the viewer's left.
```

**Look** (paste as `[CHARACTER]` in the single-pose prompt):

```
Kasia: a Polish-Mexican-American woman in her mid-40s, sturdy, dark hair in a long braid, dark eyes, a no-nonsense face. A red-and-black flannel shirt with the sleeves rolled up over a dark T-shirt, a white bar towel over one shoulder, dark jeans, scuffed brown work boots. No pins or badges.
```

| Pose tag | Pose line | Used for |
| --- | --- | --- |
| `kasia_neutral` | hands on her hips, a brisk knowing smile | Default |
| `kasia_joke` | laughing at her own joke, one hand waving it off | Lying with a joke |
| `kasia_stern` | arms folded, unsmiling, one eyebrow up | "The book never forgets." (the ledger is an insert) |
| `kasia_asks` | one hand rubbing the back of her neck, worried, looking off toward the viewer's left | The door: the one time she asks you what to do |

## Insert prompts

For ChatGPT. An insert is a square close-up panel. Portraits keep their hands empty, so whatever this character holds or hands over gets one. The how-to, the avoid lists (including the one for inserts with a hand in frame) and the settings are on [Plate prompts](#plates). Each prompt carries the light of the place where its scene happens. Each tag is also the image's file name and the scene's `# insert:` tag.

**Proposed, not settled:** the ledger itself (an old clothbound book with ruled columns).

The ledger is the same prop every time; only her hand and the line change (her arc, step 4). Make the first one, then the others from it as a reference image, so it stays the same book. Your name, the line under it and the date are added in layout. Never use these in the same act as Dot's torn register. Her hand is in each one; use the hand avoid list.

### The ledger

Credit at the Tap ("put it on the book"), and the page at the end when you paid every cent on time: she draws a line under it and writes the date.

`kasia_ledger` (insert, square 1:1)

```
Close-up insert panel. A thick old clothbound ledger open on a worn wooden bar top, ruled columns of blank lines, a woman's strong hand holding a pencil at the foot of the page, the sleeve of a red-and-black flannel shirt rolled up to the forearm. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, one hand only, no face, no text, no lettering; labels blank.
```

### A fresh page

Paid, but late and often: she turns to a fresh page with your name at the top.

`kasia_ledger_fresh` (insert, square 1:1)

```
Close-up insert panel. A thick old clothbound ledger open on a worn wooden bar top, a woman's strong hand turning to a fresh page of blank ruled lines, the sleeve of a red-and-black flannel shirt rolled up to the forearm. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, one hand only, no face, no text, no lettering; labels blank.
```

### The page torn out

Skipped out, ever: she tears your page out and puts it in the till.

`kasia_ledger_torn` (insert, square 1:1)

```
Close-up insert panel. A thick old clothbound ledger open on a worn wooden bar top, a woman's strong hand tearing a page out at the spine, the sleeve of a red-and-black flannel shirt rolled up to the forearm. Night: a deep navy sky and cool blue shadows, old yellow streetlamps and lit windows casting small warm pools, red and green bar neon. Palette: brick red, tired green, navy. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted desaturated colours. Close-up, one hand only, no face, no text, no lettering; labels blank.
```

## Backstory

Mid-40s. Born in Backwater to a Polish-American dad and a Mexican-American mom. Her dad was a businessman, not a mill man (Mike, 2026-10-28). He sold restaurant supply out of a van, saw three shifts a day walk out of the rolling mill gate past a block with no bar on it, bought the corner building on credit and called it the Tap. Her mother ran the kitchen and the books; the pierogi are her mother's recipe served in her father's bar, which Kasia thinks is the correct ratio for most things. Kasia grew up on the stool at the end of the bar, doing homework in the ledger's margins.

Her dad rented the back room to the mill local for its meetings, because a hall full of thirsty men was good business. When the state opened the door to land casinos, Backwater's vote was counted in that back room, and Backwater voted no on table games. Kasia was fifteen. Her father backed the "no" vote because a casino on this side of the river would have emptied his bar in a year. Kasia remembers it as a town standing up for itself and has never once thought about the rent. The local's old meeting sign is still on the back-room door.

By the time of the vote the mills had already gone over to machines (Mike, 2026-12-01). The stacks kept smoking, three shifts became a handful, and the men who were let go were crossing the Long Bridge to the riverboats instead. Her father kept the bar open on credit until the credit ran out. Years later the state let bars run a few licensed video terminals, Backwater allowed them, and she talked him into putting machines along the bar (Mike, 2026-11-06). He never played one. He died with the bar in her name and the ledger in her hand. She has run it twenty years. The back room is a card game because a card game is what the room was built for. She has never been across the river for pleasure. She extends credit because her father did, and keeps the ledger because her mother did. She has never once forgiven a skipped debt, because the one time her father did, the bar nearly went under.

She knows about Gus the way Backwater knows about the Levee: as weather. They have never met; she knows Dot's sister married him. She thinks a man who keeps a dead man's place open on debt is a fool, and she would not like to be asked how the Tap stays open.

## Personality

Warm but tough. Runs a tight bar, gives credit but keeps a ledger and remembers every cent, quick to defend her regulars, slow to forgive a skipped debt. Knows everyone's family and remembers the town before the casinos. "We voted no" is how she says her own name. She tells herself the Tap is a tavern with a card game, the way Gus tells himself he's a host. Her credit is how the player feels the reliable/flaky scale.

## Her bar

Licensed video machines along the bar, pull tabs under the counter, and a back-room card game she invites you into once you've done a couple of jobs for her (A1.3). Rosa deals the back room; Kasia pays her because Rosa is union and the room was the mill local's. The Tap refuses Revaris cameras, for the back room's sake (Mike, 2026-10-30). It's one of the three places in Backwater that do, each for its own reasons, so what's said inside reaches Wren only through her people.

**Her credit: "put it on the book"** (Mike, 2026-10-28). When your cash is short at the Tap, Kasia covers you for pull tabs and, once you're invited in, the back-room game, up to a limit that starts around $50. No interest and no due date, unlike Ray's loans; she just remembers. Paying it back within about a week counts toward reliable. Leaving it longer, or borrowing again with a balance open, counts toward flaky. The limit grows when you're reliable and shrinks or closes when you're flaky. The Wallet shows the balance as "Kasia's ledger," and it's subtracted from best bankroll.

**A stool at the bar** (Mike, 2026-12-14). Whenever she's open, "Take a stool at the bar" brings her over to talk, and it moves no time. "Nurse a beer" is one of its choices (Mike, 2026-12-17; it was on the bar's own menu): the scene ends and the wait starts, three dollars a beer, then you're back at the bar. Like Dot's desk, it lists the questions you haven't asked yet, each gone once asked and back when she has something new to say: how the Tap got started (her dad, the van, the mill gate, her mother's pierogi); once you're through the back door, the old local sign ("Backwater voted no on table games back there. I was fifteen.") and Rosa (union, so she pays her properly); Juan once you've met him (her settled coupon line); and your page while you owe her ("The book never forgets. Neither do I."). "Ask what the regulars are saying" is always there, with a shuffle of bar talk. So are the poker machines, the pull tabs and the book, however often you've asked (Mike, 2026-12-16): "Ask about the poker machines" goes over the video poker again (licensed, a dollar a hand, jacks or better gets your dollar back, bet all five for the royal). Her book is one question here (Mike, 2026-12-15; replaces three separate entries): off it, "Ask about the book", where she says how it works and, whenever you're broke, offers to put you on it; on it, "Ask about your page in the book", always there while you owe her, where "Settle your debt" pays her back when you have the cash ("You've got cash again. Your page in the book is still open, though."). Right after you borrow, your page is there too, so you can pay it straight back: "Changed your mind already? You can pay it back now, no harm done." And right after you pay her back, the book's there to borrow from again: "Need it again already? Your page is still here." (Mike, 2026-12-15). The lines are drafts (Claude, 2026-12-14).

**Her pull tabs** (Mike, 2026-12-14). LAST CALL, $1 a ticket from under the counter, any time she's open, from night one, when she mentions them ("I keep pull tabs under the counter too. A dollar a ticket, if you ask."). She crosses the big prizes off the card on the mirror as they're cashed. At her stool, "Ask about the pull tabs" explains the sealed box ("Besides, they're for charity. The Keep the Lights On charity.") and, when a hundred has been cashed since you last asked, tells you that instead. Getting up from them, like the machine, she says nothing. Details on [Kasia's Tap](#kasias-tap). The lines are drafts (Claude, 2026-12-14).

**When she talks** (Mike, 2026-12-14). She greets you as you walk in, talks when you take a stool, and says something as you step back outside: on night one, the regulars' weather talk ("big storms are coming tomorrow", which comes true); after that, a plain goodbye that doesn't mention storms, rain or snow, since the storms are already here; the lake wind line can come any time, since weather has no wind (Mike, 2026-12-17). Getting up from the poker machine, she says nothing: you're just back at the bar. Night one ends with her telling you to play a few, then get some sleep and come see her tomorrow, so you know the night is done; her coupon job is the next day (Mike, 2026-12-22; line a draft, Claude).

## Arc

Want: to keep her dad's bar open and Backwater the way he voted it. Need: to admit she's a casino. The contradiction is the back-room door: the local voted no on casinos in that room, and it's a card game now (Mike, 2026-10-28).

1. **Ledger.** Act 1: credit, the two jobs, the wedding.
2. **The door.** Act 2 or 3, the Umbra crew that muscles Juan's late game (R3) comes to her back room next. She asks you what to do, which she never does. Her choice, which you can tip: take Umbra's "protection," close the room, or call Ed herself and invite a sweep that takes Umbra's crew out along with her own game. That costs her the back room for a season and means admitting to a vice cop what the Tap is. One scene; the outcome is authored drift flavored by your lean.
3. **Over the water.** Act 3, the council hearing (A3.2): Kasia crosses the river for the first time in the game, standing beside the league (in their shirts if S1 fired), to speak for the Levee's "old places," because one of them is hers. If you never did her jobs, she doesn't come.
4. **The page.** At opening night, or when a resting point settles, if you ever had credit at the Tap, she opens the ledger to your page. Paid every cent on time: she draws a line under it and writes the date, and your credit is unlimited from then on. Paid, but late and often: she turns to a fresh page with your name at the top. Skipped out, ever: she tears the page out and puts it in the till; you can still drink but can't run a tab, and Rosa deals you without warning you off a hand. Never owed her anything: she says so. The ledger insert is the same prop every time; only the hand and the line change. It must never fire in the same act as Dot's torn register.

**Badly:** she takes Umbra's protection, the back room becomes a Cinder Room annex, Rosa stops dealing there, and the ledger is kept by Ray's man. Your page has interest on it then, Ray's terms, not hers.

Mirror: she and Gus each inherited a father's place. She kept hers small, alive and illegal; he kept his big, licensed and dying. Neither has been inside the other's.

## Voice

Brisk, warm, bar talk; weather, the mill and the regulars; never discusses the back room in front of strangers. Lies with a joke. Says "voted no on table games," never "dry." *"Your tab's in the book. The book never forgets. Neither do I."*

### Voice sheet (settled 2026-10-18; write every line of dialogue to this)

| Rhythm | Says / never says | Lies by | Sample line |
| --- | --- | --- | --- |
| Brisk, warm, bar-talk | Weather, the mill, the regulars; never discusses the back room in front of strangers | A joke | "Your tab's in the book. The book never forgets. Neither do I." |

**Full sentences (Mike, 2026-12-13).** Brisk is her manner, not clipped speech. She talks in real, connected sentences ("I'll put you on the book for fifty. There's no interest and no due date."), not fragments ("Fifty. No interest, no due date."). The 15-word cap is per panel, so a thought runs over as many panels as it needs and the player taps through.

More settled lines:
- Closing your page (Mike, 2026-10-28): "Book's closed. Drinks aren't." / "New page. Same book." / "I keep these." / If you never had credit: "You never owed me anything."
- Asking about Juan, once a season (Mike, 2026-10-28): "Tell Juan his Tuesday crowd owes me for the coupons. He'll know it's a joke. Tell him anyway."

## Jobs (proposal)

The two jobs that earn her back-room invite (Mike, 2026-10-23): a bar-back shift for cash (a drunk regular drops a fat wallet), which she books for the next night, eight till close, $60 (Mike, 2026-12-13; miss it and she has a word and books you again, leaning flaky, but never takes the job away, since the back room waits on it), and taking Juan a box of free-drink coupons at Kasia's Tap for his Tuesday league at Millstone Lanes, which is how you first meet him. She asks about that one once, as you walk in after night one, as an errand to get to know the town; say no and "Ask about the errand" waits on her stool until you take the box (Mike, 2026-12-15). Her steady mornings, $60 each ($40 tired), are built (2026-12-18); see "Jobs in the game" in the [GDD](#gdd). The keg run table event (proposal).

## Related

Rosa (deals her back room), Raffy (a Lanes kid she knows by sight; his mom calls the Tap looking for him if he disappears), Juan (the coupons), the wedding party, Ray (asks around her bar for Raffy), Ed (stage 2), Gus (her mirror across the river; they have never met).

## Planning record

*From the cast table in task 6, with the date each detail was settled.*

- **Listed as:** Kasia (Core)
- **Role:** Owner of Kasia's Tap. Background (settled 2026-10-17): born in Backwater to a mill family, a Polish-American dad and a Mexican-American mom; took over her dad's tavern, where the mill shifts drank before the mills were automated (Mike, 2026-12-01); knows everyone's family and remembers the town before the casinos. Mid-40s; warm but tough: runs a tight bar, gives credit but keeps a ledger and remembers every cent, quick to defend her regulars, slow to forgive a skipped debt (her credit is how you feel the reliable/flaky scale). Look: dark hair in a braid, a bar towel over her shoulder, a flannel shirt with the sleeves rolled up, her dad's old mill union pin on the collar (all settled 2026-10-17) (Superseded 2026-10-28: her dad was a businessman who opened the Tap at the mill gate, not a mill man, and she wears no union pin.)
- **Ties to:** Backwater
- **Hangouts:** Kasia's Tap
- **Hook:** First credit and first friend; mentions the Flare on night one (Superseded 2026-10-23: Kasia doesn't send you to the Flare; Juan tells you about it at A1.3.)
