# Items app: implementation plan

Built (Claude, 2026-12-18), as below. Mike's decisions are under [Decided](#decided-mike-2026-12-18);
he said to go ahead with the proposed answers to the [open questions](#open-questions). The four new
pictures are in.

## What it does

The phone's Items tile opens a grid of everything you're carrying, a picture and a name on each
tile. Tapping one opens its page:

- a big picture and its name;
- where it came from: "From Raffy, at Millstone Lanes", or "Bought at Millstone Lanes";
- what it is and why you have it, in a few lines that change as the story does;
- for some items, one button that does something ("Open it").

Back goes from the page to the grid, then to the home screen. With nothing to show, the grid says
"Nothing yet."

```
 ‹ Back      Items              ‹ Back      Raffy's envelope
 ┌───────┐ ┌───────┐ ┌───────┐  ┌──────────────────────────┐
 │  pic  │ │  pic  │ │  pic  │  │       [big picture]      │
 │Raffy's│ │Urethan│ │Bowling│  │ From Raffy, at Millstone │
 │envelop│ │e ball │ │ shoes │  │ Lanes                    │
 └───────┘ └───────┘ └───────┘  │ He asked you to hold it  │
 ┌───────┐                      │ till Friday, and not to  │
 │  pic  │                      │ look inside.             │
 │ Drive │                      │        [ Open it ]       │
 └───────┘                      └──────────────────────────┘
```

## What's in it now

| Item | Where from | You have it | Action |
| --- | --- | --- | --- |
| Box of drink coupons | Kasia, at Kasia's Tap | from taking the errand until Juan has it | none |
| Raffy's envelope | Raffy, at Millstone Lanes | until the cash is settled (A1.5) | **Open it**, anywhere, until it's opened |
| Thumb drive | Raffy, at Millstone Lanes (it was in the envelope) | from A1.5 on | **Plug it in**, in your motel room only, once |
| Raffy's helmet | Raffy, through Juan | help path, with his first payment (new, below) | none |
| Urethane ball, reactive ball | Bought at Millstone Lanes | once bought | none: you pick a ball at the lane |
| Bowling shoes | Bought at Millstone Lanes | once bought | none |

Before A1.5 the drive is inside the envelope, so it isn't a tile of its own; once you've looked,
the envelope's page mentions it.

Not in this build, because their scenes don't exist yet: Gus's lucky chip and IOU, Pete's pin, the
Cinder Room password, Vivian's receipt, the bobblehead, Jalen's tip envelopes, the Obsidian suit
and Troy's pawn shop. Each is later one line in the list, its words, and its picture.

## Data

**What you have: one ink LIST, `items`**, beside `met` in `northlight.ink` and working the same
way. A scene gives with `~ items += raffy_envelope`, takes with `-=`, and asks `items ? raffy_envelope`.
It's saved with the story. It replaces five variables, so there's one record of what you have:
`carrying_coupons`, `has_envelope`, `has_drive`, `owns_ball`, `owns_shoes`. Old saves are carried
over as they load, as the `met_<id>` flags were.

**What the app says: `items.ink`**, one function per item. It prints the words and returns where
the item came from:

```ink
=== function about_raffy_envelope()
He asked you to hold it till Friday, and not to look inside.
{opened_envelope: You looked. Two thousand in cash, and a thumb drive.}
{ray_asking: Ray's been asking for it.}
~ return "From Raffy, at Millstone Lanes"
```

The rules are those for Contacts entries: facts you've seen or been told, at most 15 words a line,
and read-only. Every item someone gives you says who and why.

**Name, picture and action: `Game/Story/ItemCatalog.cs`**, a static readonly table. It also marks the
items that can never be pawned or stolen (what the docs call story keys). Nothing reads the mark
until Troy and the rival's theft are built, and the player never sees a difference in the grid.

## Actions

The button closes the phone, plays the item's scene where you're standing, and puts you back on
the same screen.

- **Open it** works anywhere the phone does. The scene is written over the motel room's picture,
  so it loses that tag and plays over wherever you are. Its words already fit any place.
- **Plug it in** needs the room's old laptop, so the button only shows in your room. Elsewhere the
  page says "It needs a computer. There's an old laptop in your room."
- The room's own "Open Raffy's envelope" and "Plug in the thumb drive" rows go, so there's one way
  to do each. "Keep Raffy's cash" stays in the room: it's a decision about Ray, not a look inside.

The phone can't be opened in the middle of a game or a scene, so an action never interrupts one.

## Bowling: switch balls between throws

- The balls you can throw are the house ball and any you've bought, and both bought balls are yours
  to keep. The urethane stays for sale after you buy the reactive.
- While you're lining up, before you stop the aim, a small button shows the ball in your hand. A
  tap swaps to the next one. It works on every throw, spares included.
- You start a visit with the best ball you own, and keep whichever you last picked until you leave.
- With only the house ball there's no button. Juan's practice frame always uses the house ball.

## Code changes

- **Story:** `items` in `northlight.ink`; the five old variables replaced in the scenes;
  new `items.ink`; `open_envelope` without its plate; the helmet's lines in `raffy_pays`.
- **`Game/Story`:** `StoryBridge` gets `Has`, `SetHas`, `ItemsHeld`, `AboutItem` and the carry-over
  for old saves; `StoryContract` gets the ids; new `ItemCatalog.cs`.
- **`Phone/Items/PhoneItems.cs`:** the grid and the page, on `PhoneFrame`. It's handed what to show
  and gives back the action tapped; it never reads the story or the save.
- **`Game/City`:** `ItemBook.cs` builds what the app shows, as `ContactBook` does. `City` wires the
  tile and plays an action's scene over the current view.
- **`Games/Bowling`:** `LaneSetup.Ball` becomes the list of balls you can throw; `BowlingLane` gets
  the swap button; `BowlingRules.BallsForSale` takes every ball you own.
- **`Places`:** Millstone Lanes, Kasia's Tap, the Slack Water and the debug checkpoints use `items`.
- **`Art`:** `Art.Item(id)`, from `Resources/Items/`.

## Tests

- **EditMode:** every item in the ink list has a name, words and a source; reading them leaves the
  save unchanged at every checkpoint; an old save with each of the five variables keeps its items;
  each action shows only when it should; both balls can be bought and owned in either order.
- **PlayMode:** the grid, a page and Back; an action closes the phone, plays its scene and returns
  to the same screen; swapping balls changes the ball thrown, and can't be done once the aim stops.
- Then both full suites, and a look in portrait and landscape.

## Order of work

1. The `items` list, the old-save carry-over, and the scenes and places moved onto it.
2. `items.ink`, `ItemCatalog`, `ItemBook`, and the app itself.
3. The two actions.
4. Ball switching.
5. The helmet. Then a `story-checker` pass on the new words, and the docs: the GDD, bowling page,
   writing rules, changelog and `ARCHITECTURE.md`.

## Art needed (done)

The two balls and the shoes are already drawn. Four pictures are new: the coupon box, the envelope,
the drive and the helmet. Until they exist a tile shows the item's initial. To make them, attach
`Images/Phone/home_mockup_3.png` to a new ChatGPT chat and save the result as
`Images/Objects/items_1.png`:

```
I'm attaching a mockup of my game's phone home screen, for its art style only. Draw four objects in
the style of its app icons, as clean cut-outs: a sheet of four side by side in one row, evenly
spaced with wide gaps of plain background between them, nothing touching or overlapping, on a flat
plain light-grey background. Make the image wide landscape, at least 2000 pixels wide, each object
about 450 pixels across. No text, letters or logos anywhere.

Style: bold dark outlines, clean cel shading, a little worn texture. Keep the shapes bold so each
still reads when shown small on a phone, with a dark outline all the way round.

Left to right:
1. An open cardboard box packed with bundles of small cream and red paper coupons.
2. A fat, sealed manila envelope, creased at the corners.
3. A small plain black USB thumb drive with a metal plug, no label.
4. A scuffed bicycle helmet, dark grey with a red stripe, its chin strap hanging loose.
```

## Decided (Mike, 2026-12-18)

1. **Layout:** a grid of tiles.
2. **One set of items, with no limit.** This replaces the GDD's 12 slots and separate story-key row.
3. **An item's page** says who gave it to you and why.
4. **Some items have an action** on their page.
5. **Balls can be switched on every throw.**

## Open questions

Both built as proposed.

1. **The helmet's scene.** Raffy's page says it turns up in Items "in case", but not how. Proposed:
   it comes with his first payment through Juan. JUAN: "He left you his spare helmet, too. He said,
   'In case.'"
2. **Ball switching in this job, or on its own after?** Proposed: in this job, as step 4, since
   owning both balls has no use without it.
