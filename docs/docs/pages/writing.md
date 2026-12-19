Keep these in mind when writing any scene. They come from the Story & Character Review and the rules already settled in Planning Tasks.

## The panel kit

There is no character animation, so the screen is the panel. Build every scene from these five units, not from blocks of text.

| Unit | What it is | Use it for |
| --- | --- | --- |
| Plate | Full background, no characters | Opening a scene, time passing, a beat of silence |
| Two-shot | Background plus one or two portrait poses: `# pose:` for the speaker, `# with:` for a second figure beside them, who stays on, dimmed, while the other talks (`# with: none` sends them off) | Normal dialogue |
| Pose swap | Same frame, one portrait changes | A reaction, a lie, a tell: the cheapest drama you have |
| Insert | Close-up of a prop or a hand | Clues and tells: the chipped mug, the torn patch, a palmed chip, the envelope |
| Black panel | One line of text on black | A hard cut, a threat, the moment before a reveal |

- **One line per panel, 15 words at most.** On a portrait phone, anything longer splits into two panels or becomes an insert.
- **The cap is per panel, not per speech** (Mike, 2026-11-08). A character can speak for three, four or more panels in a row. If a thought needs 40 words, it gets three panels; don't cut it to 15.
- **Full sentences, not fragments** (Mike, 2026-12-13). The player taps from panel to panel, so nobody needs to talk in clipped bits ("Fifty. No interest, no due date."). Write real, connected sentences ("I'll put you on the book for fifty. There's no interest and no due date."). A terse character stays brief, in whole sentences; a verbal tic ("Cool? Cool.", "Ope") is fine.
- **Motion is a short caption.** "Quick hands" goes under an insert of the chip tray, not in a sentence of action.
- **Silence is a panel too.** An empty speech bubble or a plate with no text often says more than a line.

## Mood and place

Each district's light, palette, recurring image and weather now live in [Northlight Locations](https://claude.ai/code/artifact/98ecfc48-81d8-492b-956b-449fa566f8dd), along with every venue and story place. Check it before you set a scene. While you write, keep these in mind:

- **Noir by night, warm by day.** Northlight is a city people like. Daylight scenes are warm and busy (pierogi at Kasia's, league night at Millstone Lanes); the grit belongs to the hours after the tables close.
- **Weather is a free mood layer.** A static rain, fog or snow overlay changes a reused background more than a new pose would. Seasons do the same.
- **People notice the weather.** A greeting can branch on it in Ink: `sky == "storm"`, `raining()`, `snowing()`, `bitter()` (15° or colder), `sweltering()` (85° or warmer), in that order, then the usual lines. Weather lines stay small talk in the character's voice and never carry story; a scene with weather lines uses the bare view as its plate (`# plate: kasia_bar`), so the picture shows the same weather (Mike, 2026-11-25). Where a place has several staff, who greets you can go by the hour and the weather as well, as at the Flare's doors (`flare_greeter()` in `the_flare.ink`, Mike, 2026-11-26).
- **An insert lasts one line.** To keep a close-up up while several lines describe it, repeat its tag on each (Raffy's open envelope; Mike, 2026-12-18).
- **Show the clue, say nothing.** Clues arrive as inserts with no caption. The player who notices is rewarded; the one who doesn't hasn't been told.
- **Props replace exposition.** City history is never a paragraph: it's the old meeting sign on Kasia's back-room door, Pete's 25-year rocket pin, the Stacks outside every Levee window, the founder's jacket straining on Gus.
- **Let decline show.** The Flare's plate gets darker over time (more lights out, a roped-off table, the piano covered) without anyone saying so.
- **Truth is told where nothing records.** Confessions and straight talk happen inside Kasia's Tap, Millstone Lanes or the Slack Water Motel, the three places that refuse cameras, or on the Long Bridge, where the readers stay smashed. Gus confesses at the Slack Water picnic table (A4.1); Ed talks straight at the Lanes. Wren, once, makes her own quiet: she darkens the Cinder Room office cameras before she speaks (A4.5). The Levee's neon is where people perform. Nothing on screen names the rule, and keep it to confessions (Mike, 2026-10-30).
- **Backstory in 3 or 4 panels.** A character's story (Dot's flood, Richard's lost house) is told as a short run of old-photo panels, not a monologue.

## Dialogue and choices

- **Clear first, then understated** (Mike, 2026-11-08). A first-time player should always know who is talking, where they are, what this person wants and what each choice will do. Understatement is about tone, not missing information: a character can be dry and brief in manner and still say what the player needs. Introduce people when they first appear, react to what the player just did, and connect one line to the next. Withhold the secrets, not the situation.
- **Write to the voice sheets.** Every line should sound like its speaker on the settled voice table in Planning Tasks, task 6. If you can swap two characters' lines without noticing, rewrite one.
- **Great Lakes, not movie-gangster.** Understatement, dry humour, work-and-weather talk, people who say less than they feel. Noir comes from what's withheld, not from tough-guy slang.
- **Slang is rare.** Riding the light, gone dark, going over the water: a few uses per act. Say "took a bribe" plainly.
- **Choices are actions.** "Slide the envelope across" can be a bribe, a return or a test. Never label intent ("\[Lie\]") or show scale effects ("Straight +1").
- **Group related questions** (Mike, 2026-12-15). One topic is one choice: a character's book, say, is "Ask about the book" off it and "Ask about your page in the book" on it, with settling up inside, never three entries side by side. When a list still doesn't fit the screen, the game scrolls it by itself, with a thin bar at the side to show there's more. (Paging with "More options" was tried and dropped the same day: it dug too deep.)
- **A place's games are one item** (Mike, 2026-12-17). Wherever there's more than one game, the place's menu has a single "Games ►", and the games are the menu it opens, named plainly: at Kasia's Tap "Games" and "Take a stool at the bar", and under Games "Video Poker" and "Pull Tabs". The Flare's games are Blackjack and Video Poker; Bridgehead's are Video Poker, Slots and Scratchers. The Lanes keep theirs at the counter, where Games holds Bowling, Video Poker and Slots (Mike, 2026-12-17): asking for a lane is choosing Bowling. Each game is a tile, its icon on the left and its name and one line about it on the right (the stakes, or what it is), a grid in landscape and a list in portrait, from the top left under the top bar, with no one standing in the picture (Mike, 2026-12-17). The icons are drawn as the art is and dropped in `Images/Icons/`. Getting up from a game is back at the place's own menu.
- **The way out is the back button** (Mike, 2026-12-15). A menu's way out ("Get up from the stool.", "Head back out to the lot.", "Thanks, Juan.", "Actually, never mind.") doesn't take a row: tag it `#back` inside its brackets, `+ [Get up from the stool. #back]`, and it becomes the round "‹" in the bottom-left corner, the same spot on every screen. Pressing it picks that choice, so write its reply as before ("Holler if you need me."). One per menu. Don't tag a story answer that turns someone down ("Tell her you came to play."): that's a choice, not a way out. A scene where you have to choose has no back button, which is how the player knows. A place's actions mark theirs in code (`UiKit.WayOut`): "Step back outside", "Never mind", "That's all, thanks". So a list can run long, but keep it short where you can, with the way out last.
- **No moral menus.** Each option should cost something on one hidden scale and earn on another (generous but flaky, straight but ruthless), never good / neutral / bad.
- **The key line is the one nobody says.** Let characters answer the question you didn't ask.
- **Bluffs run on information.** A lie works if the character knows nothing that contradicts it, and fails if they do. No dice rolls in conversation.
- **They ask you about each other** (Mike, 2026-10-28). People who can't or won't speak to each other ask the player instead: one line per pair, a random event at the asker's venue, only once you've met both, at most once a season. No choice, or one where it matters: tell them the truth or a kind version, which bluffs on information. Nothing is tracked on screen. The pairs and lines are on the voice sheets: Pete and Rosa (each about the other), Stella about Dot, Tae about Gus, Richard about his son (only ever the boy), Kasia and Juan (each about the other), Vivian about Tae, and Dot and Gus (each about the other). Bennett is the one pair that never fires: he never asks about Richard, and if you bring Richard up, "Go to bed."
- **Use double meanings.** Marker, the house, cash out, fold, all in, comped: the reply shows which meaning the character heard.
- **Keep the guardrails.** No religion; romance only with the romance characters and never changes the odds.

## Contacts entries

Each person you can meet has a few lines in the phone's Contacts saying what you know about them, written in `contacts.ink` as a function `about_<id>` that prints the lines and returns the id of the place they're usually found (`""` for nowhere in particular) (Mike, 2026-12-18).

- **Facts only.** Each line is something the player has seen or been told. Never hidden standing ("she's warming to you") and nothing they haven't learned yet.
- **At most 15 words a line**, in the same plain, understated voice as the narration.
- **The first line is who they are as you first met them**, which also covers where you met. Later facts follow in story order, each behind the flag that sets it; one that replaces an earlier line is written `{flag: new|old}`.
- **Read, never change.** No `~` assignments and no sequences or shuffles (`{~a|b}`, `{a|b}`): the function runs every time the phone opens, and those would move the story's counters. A test checks this.
- **A new character's first scene needs their entry**, and a name in `Cast.cs`; a test fails until both exist.

## Messages entries

Each text someone can send has its words in `messages.ink`, a function `text_<id>` (Mike, 2026-12-18). An invitation has two more, `yes_<id>` and `no_<id>`, each printing two lines: what you text back, then what they say to it. Who sends it, when, and what a yes does are its entry in `TextBook.cs`.

- **One text, one to three short sentences, at most 15 words**, in the sender's own voice.
- **Say when and where** if it's asking you to come.
- **Never offer a job.** Jobs are agreed in person; a text only reminds you of one you've taken.
- **Read, never change**, as in the Contacts entries. One that comes often picks its words by `day`.

## Items entries

Each thing you can carry has its words in `items.ink`, a function `about_<id>` that prints what it is and why you have it and returns where it came from: "From Raffy, at Millstone Lanes" or "Bought at Millstone Lanes" (Mike, 2026-12-18). The rules are the Contacts entries': facts only, at most 15 words a line, read and never change. An item someone gave you says who and why. A new item also needs its name in the `items` list and an entry in `ItemCatalog.cs`; a test fails until all three exist.

## Jobs entries

Each job has its words in `jobs.ink`, a function `job_<id>` that prints what the work is (2026-12-18). The rules are the Contacts entries': facts only, at most 15 words a line, read and never change. When, where and the pay aren't written there; the game works those out. A new job also needs its id in `StoryContract.Jobs` and its entry in `JobBook.cs`; a test fails without its words.

## Wallet entries

Each debt has its words in `wallet.ink`, a function `debt_<id>` that prints how it came about (2026-12-18). The rules are the Contacts entries': facts only, at most 15 words a line, read and never change. Who, how much and the terms aren't written there; the game works those out. A new debt also needs its id in `StoryContract.Debts` and its entry in `DebtBook.cs`; a test fails without its words.

## Tension at the table

- **Put a stake on the choice.** When a decision matters, say what it costs: "Cover Raffy's missing $500", "Bet again and watch where the chips go (-$25)". A choice with no stake reads as a menu.
- **Tells are shown, never narrated.** A tell is a pose swap or a prop insert, plus an empty bubble where a talker goes quiet. Write "# pose: kiran\_upright\_eyes\_down", not "he stopped talking".
- **Tells belong to people, not house games.** Read poker opponents, dealers in a story moment, and characters who may be lying. Never blackjack, roulette, craps or slots in normal play.
- **Follow the cheating rule.** Regular play is always fair. Doubt comes only in story moments (a tip, Rosa's look, a short payout), and the player can't be sure: some tips are wrong. Every call has a cost (accuse a crooked dealer and Umbra notices you; accuse an honest one and you lose standing; ride it and you bleed money; walk and you never know), and the truth surfaces later.
- **Let the proof be checkable.** On a crooked table, the results strip shows the pattern, so the player can verify a read.
- **Use the setting as pressure.** A boat that hasn't docked, a game you can't leave until dawn, a password that changes: if walking away is easy, the scene is slack.
- **Ask the tip-giver to look, not to judge.** "Count your chips after every hand" beats "the dealer is cheating"; the player should make the discovery.
- **Companions change the scene.** If Rosa, Jalen, Juan or Raffy is along, give them one option or one line that only they unlock.

## Script layout

Write scenes in Ink, the proposed engine, with a tag on every beat, so the script is also the art list. A worked example is Kiran's table in section 5 of the Story & Character Review.

```ink
// SCENE TITLE: venue, time of day. Story moment or regular?
// Tags: #plate (background), #pose (portrait swap), #with (a second figure), #insert (close-up), #black (text on black)

=== scene_name ===
# plate: venue_area_time_weather
# pose: character_pose
CHARACTER: One line, 15 words at most.
# insert: prop_detail
* [An action, not a label.] -> branch_a
* [Another action with a stake. (-$25)]
    ~ money -= 25
    -> branch_b
* {companion == "Rosa"} [A companion-only option.] -> branch_c

= branch_a
# pose: character_reaction
~ flag_the_world_remembers = true
-> next_scene
```

**Teaching over a game** (Mike, 2026-11-05). When someone teaches a game (Rosa at her table, a regular at the machines), the scene plays over the game instead of in front of it: no plate, the teacher waist-up in the corner, the cards still in view. An instruction is a line tagged `# point: <control>`, naming a real button the game has (blackjack's are `deal`, `hit`, `stand`, `double`, `split`, `insurance`, `no_insurance`, `get_up`, `clear` and `chip_<value>`). Once it's read, the teacher and text step aside, that button glows and is the only one that works, and a Help button has the teacher say again what she said since the last instruction. Pressing it carries the scene on. So the player learns by doing the real action, not by picking a dialogue choice. A taught hand is a practice hand: dealt from a script, marked on the felt, and it doesn't count, so no money changes hands. The same works for every game that names its controls.

```ink
ROSA: Take it this time. See how it works. # point: insurance
```

**Before you call a scene done**

- [ ] Every beat has a plate, pose, insert or black tag
- [ ] No panel runs over 15 words
- [ ] A first-time player can follow it with the inserts hidden: who, where, what they want, what each choice does (clues are extra)
- [ ] Every line matches its speaker's voice sheet
- [ ] Clues are shown as inserts, not explained
- [ ] Options are actions, with no labels or scale effects
- [ ] At least one option carries a stake
- [ ] Walking away isn't free
- [ ] Normal play stays fair; any doubt is a story moment with a later reveal
- [ ] Each choice sets a flag someone will remember
- [ ] The time of day and weather fit the mood
