# Time, day slots, sleep and steady jobs

Discovery notes from a brainstorm between Mike and Claude, 2026-12-12.

**Status: proposed, with Mike's answers to the open questions recorded (2026-12-13).** Steps 1 to 4 of the build order are written into the GDD and built (2026-12-14), and so are step 5 (2026-12-18) and step 6 (2026-12-19); step 7 is still to come. Where Mike stated a position it is marked "(Mike)"; everything else is Claude's proposal and open to change. The open questions are collected at the end.

## The problem

- You can go to any place at any hour, and the people there are always in. Only two things read the clock today: Juan's dice (10 p.m. to 3 a.m.) and the Jeff and Kristi desk shifts at Millstone Lanes.
- Some places should keep hours, some people should be off sometimes, and some games should run only at certain times, the way the dice do (Mike).
- The current way to pass time feels silly (Mike): "Nurse a beer", "Nurse a coffee", "Watch the lanes", and TV or the internet in your room. Each is a skip button dressed up as an activity.
- **The player must always have something to do, especially before they can reach any casino (Mike).** Hours bite hardest early, when the fewest places are on the map.

## How time works today

- The clock moves only at a table (1 real minute is 30 story minutes, at most 8 hours a sitting), on a trip (about 30 minutes), on a job (the bar-back shift is 4 hours), when you wait and when you sleep. Scenes, the map and menus are frozen.
- The day has four parts: morning from 6:00, afternoon from noon, night from 6:00 p.m., before dawn from midnight.
- Sleep moves you to the next 6:00 a.m.
- Waiting is per place, through `ShowWait`: an hour, or until the next part of the day.
- Places unlock by story, not by hour:

| Stage | Places on the map |
| --- | --- |
| Night one onward | Slack Water Motel, Kasia's Tap |
| After the coupon run | + Millstone Lanes |
| After the wedding | + Bridgehead Fuel & Food |
| Over the bridge | + the Flare and the other casinos |

## What other games do

From memory, not checked against sources.

| Approach | Games | How it works | Lesson for us |
| --- | --- | --- | --- |
| Slots in a day | Persona 3 to 5, Monster Prom | Two or three slots a day. A big activity uses one; small things are free. People are around on set weekdays. | No waiting, and each slot is a choice. The closest fit. |
| Actions, then sleep | Citizen Sleeper, VA-11 Hall-A | A handful of actions, then you end the day yourself. | Clean, but morning and night are the same. |
| Clock moves when you act | Disco Elysium, Roadwarden | Time passes in talk and travel. Places and people keep hours. | What we have now. Disco Elysium players also end up reading a book to burn time. |
| Running clock, timetables | Shenmue, Majora's Mask, Stardew Valley | Real-time clock, everyone on a schedule. | Shenmue is the warning: fixed appointments and nothing to do but wait. Majora's Mask has an honest "skip to dusk". Stardew fills the day so nobody waits. |
| No clock | Yakuza | Day and night flip with the story; gambling is always open. | Simplest, but no timed games. |

## The design

### 1. Four slots

| Slot | Hours | Plates |
| --- | --- | --- |
| Morning | 6:00 a.m. to noon | `_day` |
| Afternoon | noon to 6:00 p.m. | `_day` |
| Evening | 6:00 p.m. to midnight | `_night` |
| Late night | midnight to 6:00 a.m. | `_night` |

- **Four slots, matching the four parts of the day the clock already has (Mike, 2026-12-13; replaces three).** The afternoon slot lets the bars and the Lanes open partway through the day without minute-level hours: Kasia's opens with the afternoon.
- **Everything is scheduled by slot and weekday:** "Rosa deals Wednesday to Sunday evenings", "the dice are late night", "Kasia's opens in the afternoon". The exceptions are a few opening and closing times inside a slot (section 3).
- **The clock still ticks while you play, but slower: 1 real minute is 15 story minutes, kept adjustable on the debug panel (Mike, 2026-12-13; was 30).** Each slot is about 24 real minutes of play, so a long sitting can carry you into the next. The 8-hour cap a sitting becomes about 32 real minutes. The top bar still shows the time.
- **A heads-up before anything dated** (proposed): a notice at a break point when something you know about is about to start ("The wedding starts at 7"), so a long sitting doesn't make you miss it.
- **Late night belongs to the day before.** 1 a.m. on Sunday is Saturday's late night, as the clock's `Night` already works.
- The clock's parts are named morning, afternoon, night and before dawn in code today; the player-facing names become morning, afternoon, evening and late night. Saves store day and minute, so nothing migrates.

### 2. No new pictures

- The plates already come in `_day` and `_night` only. Morning and afternoon use `_day`; evening and late night use `_night`.
- A dusk look could be added later as an optional `_dusk` plate that falls back when missing, outside views only (seven of them), clear sky only. Not part of this work.

### 3. Places keep hours

Starting values, to tune (Mike, 2026-12-13).

| Place | Morning | Afternoon | Evening | Late night |
| --- | --- | --- | --- | --- |
| Slack Water Motel | open | open | open | open |
| Kasia's Tap | closed (the bar-back stocks it) | open | open | Friday and Saturday, till 2:00 a.m. |
| Rosa's table (back room) | | | Wednesday to Sunday | Friday and Saturday, till 2:00 a.m. |
| Millstone Lanes | from 9:00 a.m. (Mike, 2026-12-13) | open | open (league on Tuesday) | closed; dice out back till 4:00 a.m. |
| Bridgehead Fuel & Food | open | open | open | open |
| The Flare | open | open | open | open |

- **Kasia's opens at noon, not at dawn (Mike, 2026-12-13).**
- **Rosa takes Monday and Tuesday off (Mike, 2026-12-13),** so Tuesday is a Lanes night and her table isn't a competing pull.
- **The Lanes open at 9:00 a.m., inside the morning (Mike, 2026-12-13).** It's the one opening time inside a slot.
- **Waiting stops at those times too:** between 6:00 and 9:00, a wait offers "until 9:00, when the Lanes open" (section 5), so an opening inside a slot never means a long wait.
- **Mornings** have the motel, the Lanes from 9:00 (the coupon run is a morning errand), Bridgehead after the wedding, and morning work: the bar-back shift becomes stocking Kasia's before the doors open (proposed), so you finish as she opens and can stay.
- **Open late night means until a closing time, not until 6:00 a.m.** (proposed): Kasia's last call is 2:00 a.m. on Friday and Saturday, and the dice break up about 4:00 a.m. Arriving after that, the place is closed. Places that never close have no closing time.
- **The dry-side places close and the casinos never do.** When everything honest is shut, the casino is still there.
- **Arriving at a closed place:** the outside plate, a line saying when it opens, and no "Go inside".
- **Closing while you're inside** happens at the next break point. You finish the hand, then you're outside. Kasia's last call can be taught once as a story moment on night one.

### 4. Always something to do

The rule: **at every slot of the week and every stage of the story, at least one place you can reach is open with a game or a job.** The one exception is late night before the Lanes are on the map, when the answer is sleep.

- **Every open place has a game that needs nobody:** the machines at Kasia's, the Lanes and Bridgehead are on whenever the doors are. A roster can remove a person's game (Rosa's table, Juan's dice) but never the last thing to do in the building.
- **Mornings and afternoons are for earning, evenings and late nights for the good games.** The timed games all sit after dark, so the day needs its own pull: jobs.
- **Bridgehead is open around the clock,** so the late answer on the dry side is the place by the bridge, which points where the story is going.
- **A test proves it.** It walks all 28 cells of the week at each stage and fails if a cell is empty.
- No machine in the motel office as a fallback: it would make Kasia's less necessary in the days the story wants you there.

### 5. Waiting at a place, and what you pick up

**Settled (Mike, 2026-12-13): the place actions stay, and each wait can give you an event or a piece of information.** This replaces the earlier proposals for a "Move on" on the phone and for skipping to any hour. Mostly it's flavour; sometimes it matters. It's a storytelling device: the city talks while you wait.

- **Every place keeps its own way to wait,** worded for the place: nurse a beer at Kasia's, watch the lanes, nurse a coffee at Bridgehead and the Flare, hang out in the back lot. In your room, watch TV or browse the internet.
- **Each wait plays one short piece** at the end, before you're back at the place at the new time: a line overheard, a news item, a walk-on stopping by. One panel or a few, under the writing rules (at most 15 words a panel).
- **Most pieces are flavour or nothing useful:** the weather, a ballgame, a regular's complaint about his brother-in-law. They make the city feel big.
- **Some are relevant (proposed kinds):**
  - **Tips** about the city: "Rosa doesn't deal Mondays", "the dice break up about four".
  - **Story news:** the Field's construction on TV, the Opening Day date when it's announced, a mill closing, Revaris in the paper.
  - **Mystery clues** (M1 to M4): set a flag, as the GDD's clues already do, found in any order.
  - **Openings:** a job in the internet classifieds, Chuy asking you to sub on league night, someone who wants a word.
  - **Tomorrow's weather** on the TV news, true to the forecast.
- **Relevant pieces show once,** then drop out; flavour pieces repeat with a cooldown, so you rarely see the same one twice in a row.
- **A piece can be marked new,** with the line saved somewhere you can find it again (a notes list on the phone, later), so a clue heard once isn't lost.

How long you wait:

- **One hour, or until the next thing you're waiting for:** the next slot, or a time a place you know opens or something starts ("until 9:00, when the Lanes open"). That covers the 9:00 opening without a special rule.
- **Waiting counts as time awake,** so a long wait without sleep still makes you tired.
- Waiting is a break point, so beats due at the new time fire after the piece.
- The wait costs what it does now: $3 for a beer at Kasia's, a coffee at Bridgehead, nothing at the Lanes.

Where the pieces come from:

- **One pool per way of waiting,** in Ink, each piece tagged by place, slot, story stage and any condition (after A1.4, only in winter, only if you've met Juan). The pick is by weight, as the GDD's `random` events at break points already work.
- **What each source is good for:**

| Wait | Where | Good for |
| --- | --- | --- |
| Watch TV | Your room | Local news, the Field, Opening Day, weather, ballgames, ads for the casinos over the bridge |
| Browse the internet | Your room | Classifieds (jobs), forums, old stories about the Flare, the mills' history |
| Nurse a beer | Kasia's | Regulars talking, Kasia's asides, Rosa's nights, who's in trouble |
| Watch the lanes | Millstone Lanes | League gossip, Juan's dice, Chuy's team, Jeff's and Kristi's news |
| Nurse a coffee | Bridgehead | Mitch's regulars, truckers on the bridge, the far side of the river |
| Nurse a coffee | The Flare | Floor talk, big players, the casino's staff |

The phone's Calendar app stays, for planning only: your shifts, appointments you've been told about, and what's on in each slot that you know about. It has no skip.

### 6. Sleep

- **Sleep asks how long: 1, 2, 4, 6 or 8 hours (Mike, 2026-12-14).** The hours slept buy back hours awake: a real sleep, 6 hours or more, takes 2 hours off for each hour slept, so 8 hours clears 16 awake; a nap takes 1 off an hour. Hours awake never go below none. *Replaces* one Sleep of 8 hours with a 6:00 a.m. floor and longer sleep when exhausted (Mike, 2026-12-13): you sleep what you pick, whatever the hour.
- Staying out late still costs part of the next day: to bed at 3:00 a.m. for 8 hours is up at 11:00.
- You arrive on night one moderately tired, 12 hours awake, with enough in you to last till about 2:00 a.m. (Mike, 2026-12-14). Night one you still can't sleep, which is how you end up at Kasia's.

### 7. Staying up too long

Sleep is never forced. The cost of skipping it rises instead (Mike's ideas: misplaced money, theft, relationship trouble).

| Hours awake | What happens |
| --- | --- |
| About 18 | A tired mark by the clock. People remark on it. Jobs turn you away or dock you. |
| About 24 | Small slips with money. A chance of being robbed in rough places late at night. (Sleep running 10 to 12 hours was dropped with the hour picker, Mike, 2026-12-14.) |
| About 36 | You drop. You wake in your room having lost a day, and Dot has something to say. |

- **Relationship trouble is the strongest.** It comes through people, is never random, and warns before it costs.
- **Robbery** is a scene with a face, tied to place (the back lot, the walk home; never inside Kasia's), taking a capped share of what you carry. It could open a thread about who took it.
- **How much is lost (Mike, 2026-12-13):** there is one bankroll, no stash. A robbery or a slip takes a set amount by where you are, but never more than a share of what you have. Proposed starting values: a slip at Kasia's or Bridgehead $5 to $20; robbed on the walk home $25 to $50; robbed in the back lot late at night $50 to $100; never more than 20% of the bankroll. So a broke player isn't wiped out, and a rich one loses a sting, not a fortune.
- **Misplaced money** must be small and seen: you tip Kasia a twenty for a three-dollar beer, or leave your change on Mitch's counter. A bankroll that drops with no visible cause reads as the game cheating.
- **The line to hold:** tiredness never changes the cards, the dice or the odds, and nothing happens mid-hand. Everything lands at a break point, as a scene. Regular play is always fair.

### 8. Steady jobs

The GDD's jobs are one-off gigs on the phone's Jobs tab ($40 to $150, a slice of the day). This adds a second kind (Mike): a job with set days, as a way to win back some lost money.

- **A steady job is a schedule.** The first is bar-back at Kasia's: stocking the bar before she opens at noon, about 8:00 to noon. **You choose your mornings, up to three a week (Mike, 2026-12-13),** when she offers the job; you can change them by asking her. **It pays $60 a shift, $40 if you turn up tired (Mike, 2026-12-13).**
- **Miss a scheduled day and you lose that day's pay (Mike).**
- **Turn up tired and your boss docks your pay (Mike),** say $40 for the $60 shift, only once the tired mark is showing.
- **Proposed on top:** it is opt-in and can be given up; missed shifts feed the reliable/flaky scale; **miss three in a row and the mornings go to someone else until you ask for them back (Mike, 2026-12-13);** she remarks after the first and second.
- **Where it starts:** Kasia's bar-back shift is already a one-off in A1.3, and her line after it is "You keep showing up." She offers the regular days from there. A second steady job at the Lanes can follow.
- **Watch:** going broke is meant to open content (Ray's loans, the car under the Bridges, staking). The wage must rebuild a stake slowly enough not to close those doors.
- Later, daytime activities and side quests give the day more to manage (Mike).

### 9. People keep rosters

**Built (2026-12-19).** Mike set Kasia's shifts (days Monday and Thursday, nights Tuesday, Friday and Saturday, off Sunday and Wednesday) and what a stand-in does (short talk, and takes what you owe her). The GDD's "People's rosters" is the current version; below is the proposal. The phone showing where people are isn't built.

- Generalise the Jeff and Kristi desk rule: each person has a place and a schedule. Kasia gets a day bartender and a night off; Dot has a night clerk.
- Stand-ins are walk-ons, faces only, so pose art doesn't multiply.
- A story beat can pin a person in place, and nobody on the main line is more than one sleep away.
- Later, the phone shows where people you've met are ("Kasia: at the Tap this evening").

## Build order

Steps 2 to 5 are code with tests and need no new art. Both test suites run after each.

| Step | What | Main files |
| --- | --- | --- |
| 1 | Write the design into the GDD ("Time and pacing", "Jobs"), the place pages and the changelog | `docs/docs/pages/gdd.md`, `docs/docs/places/*.md`, `docs/docs/pages/changelog.md` |
| 2 | The four slots and a schedule type (weekday and slot cells; "is it on now", "when is it next on"). Move the dice, league night and the desk shifts onto it. Ink gets a `slot` variable beside `hour`. | `Core/State/GameClock.cs`, new `Core/State/Schedule.cs`, `Game/Places/MillstoneLanes.cs`, `MillstoneBackLot.cs`, `Game/Story/StoryBridge.cs` |
| 3 | Place hours and the closed arrival. Waits end on a piece from their pool; "until" offers the next slot or opening. The phone's home screen and Calendar app. | `Game/Places/IPlace.cs`, `IPlaceHost.cs`, each place, `Game/City/City.cs`, `Phone` |
| 4 | Sleep for the hours you pick, buying back hours awake; the tired mark | `Core/State/GameClock.cs`, `PlayerState.cs`, `Game/Places/SlackWaterMotel.cs`, `Game/Save/SaveStore.cs` |
| 5 | The steady job at Kasia's: scheduled days, pay, missed days, docked pay; shifts on the Jobs tab | `Core/State/PlayerState.cs`, `Game/Places/KasiasTap.cs`, `Resources/Story/kasias_tap.ink`, `Phone` |
| 6 | People's rosters | `Game/Places`, `Game/Story` |
| 7 | Written scenes, as story work: robbery, money slips, the 36-hour drop | `Resources/Story/*.ink` |

Things to handle along the way:

- **Every number is a setting (Mike, 2026-12-13).** The proposed values are for tuning through playtests, so each one (clock rate, hours and closing times, sleep length, tiredness thresholds, robbery and slip amounts, the job's hours, pay and miss limit, pool weights) lives in one place as data, and the ones that matter most in play are on the debug panel.

- **`IPlace.IsOpen` means "on the map yet" today.** Rename it before "open" starts meaning hours.
- **Saves.** The clock is stored as day and minute, so slots need no migration. Step 4 adds when you last woke and step 5 adds the job you hold and its missed days; each is a save version with a default for old saves.
- **Checkpoints and the debug panel call `Sleep()` to count days forward.** With 8-hour sleep that no longer means "next morning", so they need their own "to next morning" step.
- **The Ink `sleep()` call in `slack_water.ink`** (your first night) should keep landing on morning.
- **Lane wear and the lane picked for you read the minute.** The lane pick can stay; lane wear should cover the new opening hours, 9:00 a.m. to midnight (it has nobody bowling 11 p.m. to noon), in step 2 (Mike, 2026-12-13).
- **Night one (Mike, 2026-12-13):** a new game starts at 8:00 p.m., not 6:00 p.m. (`PlayerState.cs`). Kasia's line becomes "Kitchen closes at ten…" and Dot's "She keeps late hours" becomes "Open till midnight, later on weekends." (`kasias_tap.ink`, `slack_water.ink`). Kasia's midnight close ends night one.
- **The dice in Ink (step 2):** the two comments in `millstone_lanes.ink` still say 10 p.m. to 3 a.m. "After the last frame" now means closing at midnight.
- **The coupon run** works whenever Kasia's and the Lanes are both open (Mike, 2026-12-13).
- **Two bar-back jobs (Mike, 2026-12-13):** the A1.3 one-off stays an evening shift till close; the steady job is morning stocking, offered with "I've got nights covered, but I could use more help in the mornings." (Mike, 2026-12-19).
- **The "always something to do" test** lands with step 3, when hours first exist.

## Open questions for Mike

1. ~~Does the clock keep ticking at the tables?~~ **Answered:** yes, at 15 story minutes a real minute, adjustable (Mike, 2026-12-13).
2. ~~Where does "Move on" live?~~ **Answered, then changed:** first on the phone, then dropped. The place actions stay, and waits give events and information (Mike, 2026-12-13). The phone keeps a Calendar for planning.
3. ~~When does Rosa deal?~~ **Answered:** five nights, Monday and Tuesday off (Mike, 2026-12-13).
4. ~~Do the hours look right?~~ **Answered:** yes, as starting values (Mike, 2026-12-13). Closing times inside late night are proposed: Kasia's 2:00 a.m., the dice about 4:00 a.m.
5. ~~Money you carry versus money in your room?~~ **Answered:** one bankroll; robbery and slips take a set amount by place, capped at a share of the bankroll (Mike, 2026-12-13). Numbers in section 7.
6. ~~What's in the first build of the penalties?~~ **Answered:** the light ones first: hours awake, the tired mark, people remarking, jobs docking or turning you away, sleep running long. Robbery, money slips and the 36-hour drop follow as written scenes (Mike, 2026-12-13).
7. ~~Steady job numbers?~~ **Answered:** you choose up to three mornings; $60 a shift, $40 tired; three missed in a row and the mornings go to someone else until you ask for them back (Mike, 2026-12-13).
