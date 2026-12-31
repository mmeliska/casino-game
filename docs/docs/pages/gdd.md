## Overview

**Starflare Casino** (working title, settled 24 Oct 2026) is a story-driven casino life sim for iOS and Android. A newcomer drives into Northlight, a Great Lakes casino city, with about $200 and a car, falls for a fading rocket-age casino and its owner, and decides what becomes of it. It takes its inspiration from Vegas Stakes (SNES, 1993), with the open, no-deadline feel of Stardew Valley and the circumstance-driven events of BitLife.

This page is the build spec: the systems, their data and the rules they enforce. The story lives on its own pages ([Story timeline](#timeline), [Outcomes](#outcomes), [Seeds and reveals](#seeds), [Mysteries](#mysteries), [All characters](#cast), [Northlight](#city)). This page summarises only what the systems need from them and links there for the rest. Where this page and a story page differ on a story detail, the story page wins.

**Design pillars**

- **Money is a two-way gate.** Winning opens doors, and so does losing. Going broke is content, never a game over.
- **Story is the spine, gambling is the vehicle.** Players spend most of their time at the tables; the story finds them at break points.
- **Money and time move the story, never luck.** Every act gate needs a money milestone and a minimum time in the city, so a hot streak can't rush the plot and a cold one can't stall it for good.
- **Every choice is remembered.** Choices nudge hidden scales, NPC standing and flags, and consequences surface much later, often as a surprise.
- **Fair tables.** Ordinary play always uses real odds. Doubt about a table only ever comes from a story moment.
- **Built for short sessions.** A hand, spin or roll (5 to 30 seconds) is the unit of play, and the game saves after every one.
- **Low art burden.** Inked graphic-novel art, still panels, AI-generated portraits and backgrounds; no character animation.

## Setting in one paragraph

Northlight is a nice city on a lake, split by a river. Five districts run poorest to richest: Backwater (it voted no on casinos: bars can run licensed video gaming terminals, but every table game and bet is illegal; Mike, 2026-11-06), the Bridges (the crossing), the Levee (old downtown: the Starflare, the riverboats, the RailYard), the Marquee Mile (hotel casinos) and Silvershore (old money, private clubs, yachts). The era is never named: a timeless retro look with full smartphones. Districts, venues, story places, housing and excursions are on [Northlight](#city).

## Core loop

```
City (map, phone) -> travel to a venue (takes part of the day; arriving is a break point)
  -> sit at a game -> play a round -> update state
  -> table event due? yes -> short event (1-2 choices), back to the table
  -> get up from the table = break point
       -> eligible story beat or reveal? yes -> Ink scene, choices, effects
  -> back to the city: move, sleep, take a job, travel (days pass only here)
```

- **Table events** fire mid-session at random (about every 40 to 80 rounds, at most two or three per sitting) and never move the main story.
- **Story beats and seed reveals** never fire mid-game. They wait for a break point: getting up, entering a venue, waking up, crossing the river.
- You can walk out of any venue at any time, except a Prairie Queen sailing or a yacht game, which hold you until the boat docks.

## Time and pacing

Time runs on what you do, not the real clock (settled 19 Oct 2026).

| Rule | Spec |
| --- | --- |
| Parts of the day | The clock runs straight through the hours, and the day is read as four slots: morning 6:00 a.m. to noon, afternoon noon to 6:00 p.m., evening 6:00 p.m. to midnight, and late night midnight to 6:00 a.m. (Mike, 2026-12-13; replaces the names night and before dawn, and an earlier idea of three slots). Places, people and timed games are scheduled by slot and weekday ("Rosa deals Wednesday to Sunday evenings", "the dice are late night"), with a few opening and closing times inside a slot (place hours, below). The date changes at midnight, so playing past midnight on Saturday makes it Sunday (Mike, 2026-11-05), but late night belongs to the day before for schedules: 1:00 a.m. on Sunday is Saturday's late night. Morning and afternoon use a place's `_day` plates, evening and late night its `_night` plates, so the slots need no new art (Mike, 2026-12-13) |
| Play | At a table or a mini-game the clock follows real time: 1 real minute is 15 minutes in the story (Mike, 2026-12-13; was 30; the rate and the 8-hour cap are development settings, adjustable on the debug panel while playing). One sitting moves the clock at most 8 hours; after that play is unlimited and the clock stands still until you get up. Sit down again and it runs again (Mike, 2026-11-05; replaces 5 minutes a round up to the end of the part, 2026-10-26). A long sitting can carry you into the next slot |
| Outside play | Scenes, the map and menus are frozen, and so is a teaching scene played over a game. Travel, jobs and sleep cost set amounts of time: a trip across one district about 30 minutes, the bar-back shift from eight till Kasia closes (4 hours most nights), the wedding from whenever you go up until about 1:00 a.m. (starting values). Sleep lasts the hours you pick (Mike, 2026-12-14; replaces 8 hours with a 6:00 a.m. floor, 2026-12-13, and sleeping to the next 6:00 a.m., 2026-11-05); see Sleep below. A trip is something you watch: on the phone's map a marker runs to the place you tapped while the clock counts through the minutes it costs (a tap skips it), and you arrive on the place's outside plate, which shows on its own a moment before its actions (Mike, 2026-11-05) |
| Waiting | Each place keeps its own way to pass time without playing, worded for the place: nurse a beer at Kasia's ($3, from her stool; Mike, 2026-12-17), watch the lanes at Millstone Lanes (free), nurse a coffee at Bridgehead and the Flare, and in your room at the Slack Water watch TV or browse the internet (Mike, 2026-11-05). A wait lasts one hour, or until the next thing you're waiting for: the next slot, or a time when a place you know opens or something starts ("until 9:00, when the Lanes open"). The clock jumps there. **Each wait ends on one short piece from that wait's pool** before you're back at the place at the new time: a line overheard, a news item, a walk-on stopping by, one panel or a few under the writing rules. Most pieces are flavour (the weather, a ballgame, a regular's complaint); some are relevant: tips about the city ("Rosa doesn't deal Mondays or Tuesdays"), story news (the Field's construction, the Opening Day date), mystery clues (they set a flag, as clues do), openings (a job in the classifieds, Chuy asking you to sub) and tomorrow's weather, true to the forecast. It's a storytelling device: the city talks while you wait (Mike, 2026-12-13). Waiting counts as time awake. Arriving at the new time is a break point, so beats due then fire after the piece. There is no "Move on" and no skip to a chosen hour (both considered and dropped, Mike, 2026-12-13). Built (2026-12-14): one Ink pool per way of waiting (`waiting.ink`), each piece a knot tagged with its pool, the slots it fits and any story condition, and picked by weight like the `random` break-point events; relevant pieces play once, and a flavour piece sits out while it's one of its pool's last two. The weights and cooldown are starting values to tune. Still proposed (Claude, 2026-12-13): a piece can be marked new and kept on the phone so a clue heard once isn't lost. What each pool is good for, also proposed: the TV for local news, the Field, Opening Day, weather, ballgames and ads for the casinos; the internet for classifieds, forums, old stories about the Flare and the mills; Kasia's for the regulars, her asides, Rosa's nights and who's in trouble; the Lanes for league gossip, Juan's dice, Chuy's team and Jeff's and Kristi's news; Bridgehead for Mitch's regulars, truckers and the far side of the river; the Flare for floor talk, big players and the staff |
| Place hours | Places keep hours by slot and weekday (Mike, 2026-12-13; starting values, to tune). The Slack Water, Bridgehead and the Flare never close. Kasia's opens at noon (the bar-back stocks it in the morning), is open through the evening, and stays open late on Friday and Saturday; Rosa's back-room table runs five evenings, Wednesday to Sunday, with Monday and Tuesday off, and late on Friday and Saturday. Millstone Lanes opens at 9:00 a.m., the one opening inside a slot, has league night on Tuesday evening and is closed late night, when Juan's dice run out back. Open late night means until a closing time, not until 6:00 a.m.: proposed (Claude, 2026-12-13), to tune, Kasia's last call at 2:00 a.m. and the dice breaking up about 4:00 a.m. The dry side closes and the casinos never do. Arriving at a closed place shows its outside plate, a line saying when it opens, and no "Go inside". A place that closes while you're inside sends you out at the next break point: you finish the hand first. Details on each place's page |
| People's rosters | People have shifts, and someone else covers when they're off (Mike, 2026-12-19). Kasia: days on Monday and Thursday (noon to 6:00 p.m.), nights on Tuesday, Friday and Saturday (6:00 p.m. to close), off Sunday and Wednesday. [Sam](#sam) and [Chris](#chris) share the hours she's off, and one of them works alongside her on Friday and Saturday nights: either might greet you, at random, and you can always ask for the other (Mike, 2026-12-19). Sam: afternoons on Tuesday, Friday and Sunday, evenings on Monday and Wednesday, and Saturday night with Kasia. Chris: afternoons on Wednesday and Saturday, evenings on Thursday and Sunday, and Friday night with Kasia (the split is proposed, Claude). The motel desk is staggered: Curtis and Doreen work about 40 hours a week each and Dot picks up the rest (Mike, 2026-12-19). Dot: 6:00 a.m. to 10:00 p.m. Sunday to Wednesday, and 6:00 a.m. to 2:00 p.m. Thursday to Saturday (88 hours). Curtis, the third in the rotation: Tuesday to Saturday nights. Doreen: 2:00 to 10:00 p.m. Thursday to Saturday, and Sunday and Monday nights (the two swapped, Mike, 2026-12-19). Nights are 10:00 p.m. to 6:00 a.m. (the times proposed, Claude). Jeff and Kristi already swap shifts at the Lanes, and Rosa deals five nights. **Stand-ins** are named walk-ons with no tie to anyone (Mike, 2026-12-19); [Doreen](#doreen), [Curtis](#curtis), [Sam](#sam) and [Chris](#chris) have their portraits (drawn by Mike, 2026-12-19). The pictures of the bar show customers only, never anyone behind it, so no character is in the background and the foreground at once (Mike, 2026-12-19). They make small talk and say when the regular person is back. Sam and Chris also take what you owe Kasia and write it in her book, but only Kasia lends. Dot's questions and hints wait for Dot. **A shift never holds up the story:** Kasia is in all of night one, a Monday she'd normally be off by six (Mike, 2026-12-19), on the day of your bar-back shift or the wedding, on your steady mornings (her days off included), and whenever she has a scene for you, and then she stays until you leave. Dot is in until you've met Kasia, and whenever she has a scene for you. Neither is ever more than one sleep away. The shifts are starting values, to tune. Built (2026-12-19). Chris's crossword, Doreen's freshwater biology, Curtis's radios and all their lines are drafts (Claude, 2026-12-19). Later, the phone shows where the people you've met are (proposed) |
| Always something to do | At every slot of every week and at every stage of the story, at least one place you can reach is open with a game or a job. The one exception is late night before the Lanes are on the map, when the answer is sleep (Mike, 2026-12-13; the top priority, above all before the casinos). Every open place has a game that needs nobody (the machines at Kasia's, the Lanes and Bridgehead are on whenever the doors are); a schedule can take away a person's game but never the last thing to do in the building. Mornings and afternoons are for earning, evenings and late nights for the timed games. A test walks all 28 slots of the week at each stage and fails on an empty one. No machine in the motel office as a fallback |
| Sleep | Your room's Sleep asks how long: 1, 2, 4, 6 or 8 hours, and the clock moves on that long, whatever the hour. The hours buy back hours awake: a real sleep, 6 hours or more, takes 2 hours off for each hour slept (8 hours clears 16), and a nap takes 1 off an hour, never below none (Mike, 2026-12-14). Staying out late still costs part of the next day: to bed at 3:00 a.m. for 8 hours, up at 11:00. *Replaces* one Sleep of 8 hours that never woke you before 6:00 a.m. (Mike, 2026-12-13). You arrive on night one moderately tired, 12 hours awake, good till about 2:00 a.m. (Mike, 2026-12-14); night one you still can't sleep, which is how you end up at Kasia's. A scene's `sleep()` and the debug panel's checkpoints land on the next 6:00 a.m., fully rested. Built (2026-12-14) |
| Staying up | Sleep is never forced; the cost of skipping it rises instead (Mike, 2026-12-13). Thresholds proposed (Claude, 2026-12-13), to tune. About 18 hours awake: a tired mark by the clock, people remark on it, a steady job docks your pay or turns you away. About 24: exhausted, where the heavier costs start (sleep running 10 to 12 hours was dropped with the hour picker, Mike, 2026-12-14). The first build has only these light penalties (Mike, 2026-12-13). Later, as written scenes: small money slips (you tip Kasia a twenty for a three-dollar beer; small and seen, never a bankroll that drops with no cause) and a chance of being robbed in rough places late at night (a scene with a face, tied to the back lot or the walk home, never inside Kasia's), from about 24 hours; at about 36 you drop and wake in your room a day later, and Dot has something to say. There is one bankroll and no stash in your room; a slip or robbery takes a set amount by place, never more than a share of what you hold (Mike, 2026-12-13). Amounts proposed (Claude, 2026-12-13), to tune: a slip at Kasia's or Bridgehead $5 to $20, robbed on the walk home $25 to $50, robbed in the back lot late at night $50 to $100, never more than 20% of the bankroll. Relationship trouble comes through people, is never random, and warns before it costs. Tiredness never touches the cards, the dice or the odds, and nothing happens mid-hand: it all lands at a break point. Built (2026-12-14), the light first part: the game keeps when you last woke, and play, trips, jobs and waiting all count as time awake. From 18 hours a gold "tired" shows after the time on the top bar (only the mark; players never see the number, Mike, 2026-12-14), Kasia and Dot remark on it ahead of the weather, and the story has `tired` and `hours_awake` for more lines. Where a real sleep starts, its rate and both thresholds are on the debug panel, with buttons to set your hours awake. Docked pay comes with the steady job |
| Beats | Crossing into a new slot while you play doesn't interrupt the game; that slot's beats wait for the next break point. **Story beats wait for your progress, not the clock** (Mike, 2026-12-15): a beat fires the next time you're where it happens once its conditions are met (Kasia's errand and her other offers as you walk in, meeting Raffy your first time bowling after the coupons), so a long sitting can delay one but never skip it. A beat that only happens at certain times needs a reason to, and a way to catch it later. **Only a time you agreed to with someone comes and gets you** (Mike, 2026-12-15): a booking, like Kasia's bar-back shift or the wedding, where a person is expecting you. When it's due and you're at a table, at the next break point a scene says so and you choose to go or keep playing; keeping playing is missing it on purpose, so its consequences (leaning flaky, Kasia's word) are fair. Waits and sleep stop short of a booking the same way. Something that's just on, like league night at the Lanes, is never a booking, because nobody's expecting you, least of all to watch: it's there for whoever walks in, and people mention it. Between bookings the game lets you find your own way, and Dot is the hint person: "Ask what's worth doing around here" at her desk points at the next step (Mike, 2026-12-15; see [Dot](#dot)). *Replaces* the proposed notice at a break point when something you know about is about to start (Claude, 2026-12-12). How the scene is worded and how long before the time it comes are proposed, to tune; not built yet |
| App closed | No in-game time passes, and the clock pauses when the app goes to the background; small timers count in-game time only |
| Day length | About 72 minutes at the tables from 6:00 a.m. to midnight at the starting rate, plus travel, jobs and waits; a slot is about 24 minutes and the 8-hour cap about 32 (tune once the prototype runs) |
| Calendar | Days fall on real dates. You arrive on May 4, Year 1, at 8:00 p.m. (Mike, 2026-12-13; the prototype starts at 6:00 p.m.), so night one at Kasia's runs from about 8:30 until she closes at midnight, and Year 2 starts the next Jan 1; years have 365 days, with no leap years (Mike, 2026-11-03). Day 1 is a Monday and the week runs on through the years; the top bar shows the weekday ("Sat, May 9, Year 1"), so a Saturday-night booking like Kasia's wedding is something you can plan for (Mike, 2026-11-06) |
| Season | Follows the calendar: spring is March to May, summer June to August, fall September to November, winter December to February, so a season is about 91 days (Mike, 2026-11-03). At the starting day length a season of days played through from 6:00 a.m. to midnight would be about 110 hours of play, so the day length and the season-based gaps below need retuning |
| Weather | Random for each playthrough and seasonal (Mike, 2026-11-25). It shows as an icon and a temperature in °F after the time in the top bar and in every game's header ("Sun, May 10, Year 1 • 4:07 PM", rain icon, "63°"). The sky holds for three-hour spells: each day is fair, mixed, wet (six to twelve hours of rain or snow, overcast round it) or stormy (a summer thunderstorm in the afternoon or evening), by the month's odds. Temperatures follow a Great Lakes city's normals (January about 31°/18°, July about 84°/66°), run warm or cold for a few days at a time, and bottom out at 6:00 and peak at 15:00. Snow falls only from Oct 25 to Apr 10, and only at 34° or colder; above that it's rain, and rain never shows 34° or colder, so the icon, the number and the plate always agree. The arrival night is always dry, so the first look at the rocket sign is clear (A1.1). The day after always rains, starting at 9:00 a.m. or noon, so Kasia's goodnight on night one ("The regulars say big storms are coming tomorrow. For once, I believe them.") comes true; after that her regulars only talk storms when the forecast is rain or a storm (Mike, 2026-12-14; replaces "snow by the weekend", wrong in May). People notice it: scenes get the sky and temperature (Ink `sky`, `temperature`, and `raining()`, `snowing()`, `bitter()` at 15° or colder, `sweltering()` at 85° or warmer), and greetings go by a storm, rain, snow, bitter cold or a hot day, in that order, else the usual lines; Kasia, Dot (her goodnight too), Mitch and Juan so far (Mike, 2026-11-25). Worked out from a seed saved with the clock, not stored hour by hour. Model and numbers proposed (Claude, 2026-11-25), to tune |
| Main story | About 42 hours to opening night, about six seasons: act 1 ~8h, act 2 ~8h, act 3 ~8h, act 4 ~10h, act 5 ~8h |

**Tuning.** The time numbers stay easy to change so they can be tuned through playtests (Mike, 2026-12-13): the clock rate and the sitting cap, place hours and closing times, sleep length, the tiredness thresholds and what they cost, robbery and slip amounts and their cap, the steady job's hours, pay, docked pay and missed-shift limit, and the wait pools' weights and cooldowns. Each lives in one place as data, not scattered through the code, and the ones that matter most in play are adjustable on the debug panel.

There is no story clock. The only deadline on the main line is Starflare Field's Opening Day, the first one at least three seasons after the ground-breaking at A3.5, when posters and the bar TV announce the date (Mike, 2026-10-29). Missing it leads to a resting point (outcome 7), not a fail; it should be rare, catching players who drift away for many hours. Seasons gate the excursions and a few beats. Small deadlines ("done by Friday", Ray's due date) are fine; a game-ending timer is not.

## Player state model

The bankroll alone doesn't decide what's open. These variables do, in combination.

| Variable | What it tracks | Moves when | What it gates |
| --- | --- | --- | --- |
| Bankroll now | Cash you can spend | Every round, jobs, loans, purchases | What you can bet and buy; broke content when low |
| Best bankroll | The most of your own money you've ever held: cash minus debts (Ray's loan, Kasia's ledger, Flare markers) | Only goes up | Venues and act gates; never drops, so a bad night can't lock anything |
| Debts | Each creditor, amount and due date (shown in Wallet) | Borrowing, repaying, Kasia's credit; also what Jalen owes you | Collector events, Ray's path, the reliable scale |
| Heat | How much the vice squad and the wrong crowd notice you: none, low, medium, high | Illegal games, crooked jobs, dirty act 4 routes | Raids and sweeps; upscale entry limits; the Cinder Room door |
| Hidden scales (4) | Generous/tight, reliable/flaky, ruthless/soft, straight/crooked | Choices in scenes, jobs and table events | NPC reactions, which events and jobs appear, epilogue picks |
| NPC state | Per key NPC: standing with you, fortune (broke, getting by, flush), arc stage | Your choices, plus authored drift on schedule | Their help or betrayal, arc beats, who speaks for you at the hearing |
| Flags | One-time facts: seeds planted (with the day set), mystery clues found, choices made, beats reached | Scenes and events | Reveals, mystery progress, beat variants |
| Items | Everything you carry, one set with no limit (Mike, 2026-12-18); story keys are the ones that can't be pawned or stolen | Buying, finding, gifts, pawning | Doors (a suit for the Obsidian), gifts, scenes |
| Clock | Day, slot, season, hours awake, days since key beats | Play, sleeping, travel, jobs, waiting | Minimum-time act gates, seasons, the Field timer, reveal delays; place hours and schedules; tiredness |

Notes for the build:

- **Gus's trust** is ordinary NPC standing, with no special system; a few beats also check flags (for example whether you helped him quit).
- **Richard's trust runs backwards.** His standing never rises when you give him something (money, food, a ride); it rises when you ask him for something (a game, a rule, the story of a hand). Offering to pay his room drops it. Nothing on screen explains this (Mike, 2026-10-28).
- **The scales are never shown as numbers.** The player feels them through reactions, events opening or closing and things like how much credit Kasia gives.
- **Straight/crooked is separate from heat.** Heat is who's watching you; crooked is who you are.
- **Raffy's envelope** is a story key in Items, and its $2,000 doesn't count toward best bankroll until you choose to keep it (A1.5). A1.5 settles only the cash and Raffy (return it to Ray, help Raffy pay, keep it, or keep it and lie to Raffy); the drive stays in your pocket, and its fate is chosen from act 2 on (Mike, 2026-10-29).
- **The car** can't be sold. It's always the floor: rock bottom is sleeping in it under the Bridges.
- **Name and register box** are set once on Dot's register at check-in (A1.1): your name, and a box with Mr., Ms. and Prefer not to answer (Mike, 2026-10-27). The box sets honorifics (an NPC who says "sir" says "ma'am" for Ms. and uses none for Prefer not to answer), the rival's version (Chase or Brooke, picked at random for Prefer not to answer) and which wedding dance is offered first; the wedding (A1.4) sets which romance versions you meet.

**Gating rule.** Content checks combinations, for example `best_bankroll >= 25000 AND days_since("bailout") >= 28`, never one threshold alone.

**Hysteresis rule.** Venues and gates key off best bankroll and flags, never the current balance. Losing access is a deliberate story event, never a side effect of a bad night.

## Money gates

| Best bankroll | Venues it opens | Story it opens |
| --- | --- | --- |
| $200 (start) | Kasia's Tap, Millstone Lanes, Bridgehead, the Flare, the Prairie Queen | Act 1 |
| $1,500 | The RailYard | First rung up (A1.8) |
| $5,000 | The Harborlight | Act 2, with Gus's trust and two weeks in the city |
| $10,000 | The whole Aurelian, lobby included (act 2 at the earliest), the Northern Ledger (spring) | The Stella and Tae false lead; meet Felix/Nora |
| $25,000 | Aurelian high-limit, the Gilded Pine (any season); Blackspruce Lodge with Ray's winter invitation | Act 3, a season after the bailout; meet Vivian (at the Gilded Pine any time) |
| $50,000 | The Obsidian (plus a suit and Vivian's sponsorship) | Act 4, once who bought the Flare is solved |
| $100,000 | The yacht games, with Vivian's invitation (A3.6) | |
| $250,000 | | Act 5, once the name is won back: your quarter of Vivian's land |

The rebuild then spends money in phases (starting values): Vivian's land about $1M, a brand-new rocket sign about $250k, the gaming floor about $1M (opening night ends the main story), then post-game the hotel tower about $2M and the rooftop launch pad about $1.5M. You own the new Starflare and hold its license; the only backers are Jalen and Vivian, minority partners with shares equal to what they paid in (Vivian silent, Jalen running the hotel). You pay at least a quarter of every phase yourself: the $250,000 act 5 gate is your quarter of the land, and your quarters of the sign and the floor are earned during act 5, each phase gated on having that quarter (Mike, 2026-10-30). The Cinder Room opens by heat and invitation, not money; once you're in, you're in for good. Blackspruce and the yacht games each need an invitation plus a bankroll floor (about $25,000 and about $100,000, starting values to tune).

## Venues

Eleven places to gamble, ladder-ordered and mapped to districts. Bets and entry rules are starting values to tune in playtesting. Full descriptions and who you'll find are on [Northlight](#city).

| Venue | District | Games | Bets | Getting in |
| --- | --- | --- | --- | --- |
| Millstone Lanes (back lot) | Backwater | Street craps out back; licensed slots and video poker inside | $1–$20 | Anyone; the Lanes open 9:00 a.m. to midnight, and the late game runs late night till about 4:00 a.m.; sweeps likelier at high heat |
| Kasia's Tap | Backwater | Poker, blackjack, licensed slots and video poker, pull tabs, darts | $1–$50 | Bar open to all from noon; back room after Kasia's two jobs (A1.3), Rosa dealing Wednesday to Sunday |
| Bridgehead Fuel & Food | The Bridges | Four-reel slots, video poker, pull tabs, scratchers | $1–$5 | Anyone |
| Starflare Club (the Flare) | The Levee | Rocket slots, video poker, blackjack, craps, roulette, poker, keno, the Rocket Wheel | $5–$100 | Anyone, until the fall |
| Prairie Queen | The Levee | Blackjack, craps, roulette, paddlewheel slots, video poker | $5–$200 | A ticket for a set sailing |
| Cinder Room | The Levee | Casino war (house game), craps, no-limit poker, one-armed bandits | $100 to no limit, cash | Heat above a threshold or an Umbra vouch; Ray slips you the first password (A1.9). Once in, in for good; every visit raises heat |
| The RailYard | The Levee | Core five, video poker, keno, rail slots; players' card, slot tournaments | $10–$500 | Best bankroll $1,500 |
| Harborlight | Marquee Mile | Core five, video poker, keno, lighthouse slots | $25–$1,000 | $5,000; heat below a limit; smart casual |
| Aurelian | Marquee Mile | Core five, video poker, big-screen slots; baccarat in high-limit | $25–$5,000 | $10,000 (lobby included); low heat; high-limit at $25,000 |
| Obsidian | Silvershore | Blackjack, poker (incl. seven-card stud), roulette, craps, slot salon, baccarat | $500 and up | $50,000; a suit; a member sponsors you; low heat |
| Yacht games | Silvershore | Poker, baccarat, craps | $1,000 and up | Vivian's invitation (A3.6) and about $100,000 |

Excursions: the Northern Ledger in spring, the Gilded Pine in any season, Haybale Downs late summer to fall, and Blackspruce Lodge once in winter (Ray's invitation and about $25,000). Housing climbs with you: the car, the Slack Water Motel, a room over a Levee bar, a comped suite on the Mile, Silvershore.

## Casino games

Each game is a self-contained module that plays continuously, round after round, for in-game money, reports results to the state model and exposes break points. It never reads story state.

| Game | Round | Where | Build notes |
| --- | --- | --- | --- |
| Slots | ~5 s | Every venue but the yachts, themed per venue | Simplest; one engine with per-venue reel sets. A machine is its reels, rows, paylines and paytable, plus a look; any number of reels and rows. First built: Bridgehead's Triple Bar (Mike, 2026-11-22); then the Lanes' Ten Pin, about 90% back (Mike, 2026-12-02), replaced by the five-reel Lucky Lanes, five lines, also about 90% (Mike, 2026-12-08). Every machine is one screen (Mike, 2026-12-08): the machine's picture as big as the screen allows, a cutout over the venue's plate or a full scene with its own wall, the reels turning in its window, and the tables' glass bar (a caption reading the pays, − bet + and Max, Pays, Spin); a machine's cabinet and symbols are a picture swap (prompts on [Bridgehead](#bridgehead)) |
| Video poker | ~10 s | Most venues (not the Cinder Room or the yachts) | Jacks or Better is enough to start. One screen like the slots (Mike, 2026-12-09): the machine's picture as big as the screen allows, its own screen (paytable over the cards) drawn in its window, and the tables' glass bar (a caption, Max, − bet +, Zoom, Deal); a settled hand says so on the glass: gold edges blink round the cards that pay and it reads WIN with the pay, or every card greys and it reads NO WIN (Mike, 2026-12-14); a machine's cabinet is a picture swap (prompts on [Bridgehead](#bridgehead)) |
| Blackjack | ~20 s | Kasia's back room and up | Strongest fit for one-handed portrait play; the planned first prototype. Played from the seat: one picture per table of the room and the table, the dealer's pose cut off at the far rail, and the cards dealt onto fixed spots, so tables swap freely (Mike, 2026-11-30). Spec and felt prompts on [Table felts](#tables) |
| Craps | ~20 s | Millstone back lot (street rules) and every casino | One set of rules with two screens: the street game in the chalk circle, the felt table from the Flare up. See Street craps below |
| Roulette | ~20 s | The Flare and up | The bet board needs careful touch layout |
| Poker | 1–2 min | Kasia's back room and up; private games | Needs opponent AI; the vehicle for named characters (the rival, Vivian); Jalen deals only the last night's no-money game |
| Bowling | ~3 min a game | Millstone Lanes only | A game of skill, not a casino game: open bowling for a lane fee ($2 a game, $2 rental shoes until you buy your own), now and then a league regular challenges you to a game for $5 to $20 between games, and some Tuesdays a short league team asks you to sub for three games (four-person teams, a $5 side pot a game); otherwise the league's nights are watch only. The front desk sells balls and shoes, which go in Items; Jeff or Kristi is on it, whoever's shift it is (Mike, 2026-12-02). Four timed taps a throw (stand, aim, hook, speed), 90s console style, no swipes (Mike, 2026-11-23). The lane carries a real oil pattern and the ball skids, hooks and rolls on it, so a throw can go straight, snap at the break point or arc the whole way down. Full spec on [Bowling](#bowling); proposed (Claude, 2026-11-23). Built in the prototype (2026-11-23); the lane is geometry with textures, and the deck, balls and pins are drawn (Mike, 2026-11-24). The look pass gives it the mock-up's look: a dark, warm room with glowing decks, lamps and a mural, the camera 20 ft back, teal chevrons for the aim, a dark score sheet, the game's glass panels, and in landscape one control bar along the bottom (Mike, 2026-12-06) |
| Darts | ~3 min a game | Kasia's Tap only | A game of skill, not a casino game: 301 or Cricket on a free board, and now and then a regular challenges you for $5 to $20 between games. One touch a dart: hold and drag to aim while your hand sways, and let go as a pulsing ring, how hard you throw, turns gold (Mike, 2026-12-31). Full spec on [Darts](#darts); the numbers are proposed. Built in the prototype |
| Extras | Varies | Per venue | Keno, pull tabs, scratchers, the Rocket Wheel, baccarat, casino war. Scratchers are one engine for any ticket: a price, a prize pool and one of four plays (match three, lucky numbers, find the symbol, beat their number); each ticket is printed from its pool before it's sold. First built: Bridgehead's roll of ten (Mike, 2026-11-23). Pull tabs are a finite deal instead: a sealed box with a fixed set of winners, drawn without replacement, so the odds move as it empties and the prize card behind the bar (the flare) shows what's left; the box carries over in the save. First built: Kasia's LAST CALL, $1, three tabs, 300 to a box, about 73% back (Mike, 2026-12-14; numbers proposed, to tune) |

- **Core five:** slots, blackjack, craps, roulette, poker.
- **Story-event games** can be played a set number of rounds inside a scene, like the one-pass game of War with Richard (10 cards each, most cards wins). Venue games stay endlessly replayable.
- **One-off cons are events, not games:** three-card monte, a bookie, Mitch's race book and Haybale Downs bets are scenes with a payout, not modules.

### Street craps (the late game)

Juan's dice in Millstone Lanes' back lot (Mike, 2026-11-20). Starting values to tune in playtesting.

- **No table.** A chalk circle on the asphalt under the lean-to by the back door, the dice thrown off the alley's brick wall. Cash, not chips. The felt table starts at the Flare.
- **When.** After the last frame, which now means closing at midnight: league night ends at 10, the lanes are open to everyone until midnight, and then the dice start out back (Mike, 2026-12-13). The game runs late night, from when the Lanes close at midnight until it breaks up about 4:00 a.m. (Mike, 2026-12-13; replaces 10 p.m. to 3 a.m., 2026-11-20; the 4:00 a.m. is proposed, Claude, 2026-12-13, to tune). You can step out back any time; outside those hours it's the empty lot and the chalk circle (Mike, 2026-11-20).
- **The circle.** You and three regulars, each shown as a face around the circle (walk-ons, faces only). At least one of Chuy, Nick and Teddy is there every night; the other two seats go to the rest of them and the crowd faces tagged for the Lanes, picked by the night, so a night's crowd stays put (Mike, 2026-11-21). Juan runs the game from the edge and doesn't bet.
- **The dice go around.** A shooter keeps the dice until they seven out (a 7 after a point is set), then they pass to the next in the circle. You tap to throw on your turn, and tap to call each regular's throw once your bets are down, so nothing happens while you think. You can bet on anyone's roll or sit it out. To shoot a come-out you bet right, at least $1; if you won't, the dice pass (Mike, 2026-11-20).
- **Bets, $1–$20 each.** *Right* (the shooter wins: 7 or 11 on the come-out, or makes the point before a 7) and *wrong* (the reverse; 2 or 3 on the come-out wins, 12 is a push), both even money. Once a point is set, a *point bet* for it (pays 2 to 1 on 4 and 10, 3 to 2 on 5 and 9, 6 to 5 on 6 and 8) or against it (the reverse: 1 to 2, 2 to 3, 5 to 6). These are true odds; the bet buttons offer only amounts that pay whole dollars.
- **The regulars fade you.** Someone in the circle always takes the other side of any bet; nobody runs dry.
- **Juan's cut** is the only edge: $1 for every full $10 a bet wins, rounded down, so a win under $10 pays none (Mike, 2026-11-21; it replaces $1 from every winning bet of $5 or more, which made a $4 bet the smart one). In his words, "a dollar out of every ten you win." The payout shows it as its own line ("+$12 · Juan's dollar −$1"), never netted out quietly. That's the parts money.
- **Rounds and getting up.** Every roll that settles any of your bets is a settled round (reported, autosaved). You get up between rolls when nothing of yours is riding; that's the break point.
- **Juan's practice roll.** Your first time in the circle, Juan coaches a practice turn, pointing at each button as you press it. No money changes hands and nothing counts. Set dice: a come-out 6 sets the point, a 6 makes it, a come-out 10 sets a new point, and a 7 ends the turn and the dice pass. From then on it's real money and fair dice (Mike, 2026-11-20).
- **Fair.** The dice are always fair. Loaded dice exist only inside R3, after a story moment flags them.
- **Heat.** Each night you play here adds a heat point (below).

## Fair play and the cheating rule

Ordinary play is always fair: a losing player is never being cheated by the game, and the game never adjusts luck to push the story. Doubt only comes up in story moments: a tip from a regular, a look from Rosa, a payout that seems short.

- The player can't be sure. Some tips are wrong, and the dealer may just be having a bad night.
- Every call has a consequence. Accuse a crooked dealer and Umbra notices you. Accuse an honest one and you lose standing at that venue. Ride a crooked table and you bleed money (and lean crooked). Walk and you never know at the time.
- Inside a crooked table, and only after a story moment flags it, the odds shift for that session and the recent-results strip shows the pattern. Rosa's lessons sharpen the tells but never make you certain.
- The truth always surfaces later: a news item, a fired dealer, Rosa telling you.
- Kiran's skim on the Prairie Queen steals from the house, never from players, so play at his table stays fair. It's caught with a spot-the-difference clue puzzle on a color-up.

## Heat and the camera network

Heat has four steps: none, low (they know you), medium (warnings and sweeps) and high (a raid: you lose the table money, pay a fine or spend a night in Lock Street lockup, and the venue goes quiet for a while). Ed, the honest vice cop, is its face.

**Heat is counted in points** (Mike, 2026-11-20; starting values to tune). The steps are thresholds: 0 is none, 1–3 low, 4–7 medium, 8 and up high. Each night you play an illegal game adds that place's points once, however many rounds you play: 1 for the Millstone back lot and 1 for Kasia's back room. Dropping a step puts you at the top of the step below. The points are hidden; the player sees the step, as an icon in the status bar (Mike, 2026-11-20).

- **Raises heat:** illegal games (Millstone dice, Kasia's back room, every Cinder Room visit, Mitch's book), crooked jobs and the dirty versions of the act 4 routes. Kasia's bar machines are licensed, and her under-the-counter pull tabs are too small for Ed to care about.
- **Lowers heat:** one step per week of licensed-only play; Vivian's lawyer clears a raid for a fee; a tip to Ed drops it at once but starts the informant path (R4).
- **Gates:** high heat closes the Mile and Silvershore doors and opens the Cinder Room's.

**Wren's cameras cover the city** (settled 26 Oct 2026). Revaris cameras sit in casinos, bars, shops, motels and parking lots, and the city's "Safe Streets" contract puts Revaris plate readers on streets and bridges. They're the story reason Wren always has something on you by act 4 (S10).

- **Every venue keeps its own footage.** Wren can wipe her own servers but never a venue's copy. City readers feed Revaris directly.
- **Off camera:** Backwater voted only on casinos, not cameras, so its streets have the readers and most of its shops took Revaris cameras. Only three places refuse them: Kasia's Tap, Millstone Lanes and the Slack Water Motel. The Long Bridge stays dark (the hoodlums smash its readers). Scenes that need to happen off camera happen inside those three places or on the Long Bridge; what happens inside the three reaches Wren only through her people (Mike, 2026-10-30).
- **Build note:** this is story logic, not a simulated system. A flag such as `face_scanned` (S10) plus the player's record of illegal play and debts is enough to build Wren's file.

## Jobs, the phone and inventory

The phone is the menu hub (settled 24 Oct 2026). It can't place bets, since online betting is illegal in-state. The phone button opens its home screen, a tile for each of its eight apps; the Map and the Calendar are built (2026-12-14) and Contacts, Items, Jobs, the Wallet and Messages (2026-12-18), and Objectives (2026-12-21). Objectives took Settings' place (Mike, 2026-12-21); where settings go is still open (see "Objectives" below). How it looks is under "The phone's look" below.

| Tab | Holds |
| --- | --- |
| Wallet | Cash, Ray's loan and due date, Kasia's ledger, Flare markers (your own debts at the Flare's cage), what Raffy, Jalen and Gus owe you (Raffy and Gus added, Mike, 2026-12-18). You pay people back in person. Built (2026-12-18) for cash, Kasia, Ray and Raffy; see "Wallet" below |
| Jobs | The jobs you've said yes to, the ones open to you, and the ones you've done with what they paid (Mike, 2026-12-18). Your steady job's shifts show here too. You say yes in person; a job's page takes you there. Built (2026-12-18); see "Jobs in the game" below |
| Messages | Texts from people you've met: reminders, invitations you can answer, and news (Mike, 2026-12-18). Later, shady jobs from unknown numbers. Built (2026-12-18); see "Messages" below |
| Items | Everything you're carrying, a grid with no limit; an item's page says what it is, who gave it to you and why (Mike, 2026-12-18; it was 12 slots and a separate story-key row). Named Items, not Pockets (Mike, 2026-12-15). Built (2026-12-18); see "Items" below |
| Map | Northlight's map with every place open to you; tap one to go there (Mike, 2026-11-02) |
| Calendar | For planning only: your shifts, appointments you've been told about, and what's on in each slot that you know about. It has no skip (Mike, 2026-12-13). Built (2026-12-14): a week ahead from today, your bookings first in gold, then what's on that someone has told you about; a late night is listed under the day before. It's your dated to-do list. Places' opening hours aren't on it: they're for the Map, later (Mike, 2026-12-21) |
| Contacts | The people you've met, alphabetical: their face, name and where they're usually found, then on their page what you know about them and every conversation you've had with them (Mike, 2026-12-18). It shows no hidden standing, so it gives nothing away (Mike, 2026-12-16). Built (2026-12-18); see "Contacts" below |
| Objectives | The story's goals, the things to do with no date or time, and the ones you've done (Mike, 2026-12-21; it replaced Settings). Anything booked is the Calendar's and work is Jobs'. Built (2026-12-21); see "Objectives" below |

**The phone's look** (Mike's third mockup, 2026-12-16; `Images/Phone/home_mockup_3.png`). Every app shows on the same phone: a dark navy body with a thin cream edge, and across the top a status bar with signal and wifi at the left behind a slanted red rule, the day and time in the middle ("Tue 10:03 PM") and the battery at the right, in cream over a pale teal rule. An app has its own bar under that, with Back (teal-edged, a "‹" before the word) and its name, and no close button: Back goes home, and a tap off the phone puts it away (Mike, 2026-12-18; a "Close" in the bar read as leaving the app). The home screen has no app bar. Its background is navy with faint diagonal bands and a sweep of dark red across the bottom-right corner, and a red spade between two pale teal rules that step down toward it. Under that are the apps, two to a row (four in landscape), the tiles shrinking to fit a shorter phone: each is dark glass with a pale teal edge and a small dark-red corner at its foot, its inked icon filling it above its name (the icon may stand a little over the tile's top edge), and the name in cream at the foot. A close button between two teal rules sits at the foot, where the mockup has page dots. Built (2026-12-16). The apps run Map, Calendar, Messages, Wallet, Items, Jobs, Contacts, Objectives (Contacts and Settings added, Mike, 2026-12-16; Objectives replaced Settings, Mike, 2026-12-21). All eight are built.

How it got here: Mike's first mockup (2026-12-15, `Images/Phone/home_mockup.png`) had dark glass tiles with teal edges and slanted name tabs on a neon street with palm trees (not Northlight). The picture was dropped for a plain screen, then the inked icons were swapped for flat line icons, first teal on outlined tiles, then cream on solid teal squares; with every line the same teal, nothing stood out, and the line icons looked generic (Mike, 2026-12-16). The second mockup (`home_mockup_2.png`) brought back the inked icons on maroon leather tiles with cream lines; the third went back to dark glass tiles with teal edges, keeping the inked icons and adding the red corners.

**App icons** (Mike's second and third mockups, 2026-12-16). Each app's tile shows an object drawn in the story art's inked style: a folded city map with a red pin (Map), a ring-bound tear-off calendar with a day circled in red (Calendar), a cream and a red speech bubble (Messages), a brown leather wallet with bills (Wallet), a brass-cornered red chest with a spade on its lid (Items), a worn black lunch pail, open, a red thermos strapped in its lid (Jobs), a ring-bound address book with a person on its cover (Contacts), a clipboard checklist with red ticks (Objectives) and a steel gear with a red ring in its hole (Settings, now unused: `app_settings` is kept for wherever settings go). The clipboard was Jobs' icon until Mike drew the lunch pail for Jobs and moved the clipboard to Objectives (Mike, 2026-12-21). A tile with no icon shows its app's initial.

The icons in the game (`game/Assets/Resources/PhoneApps/app_<id>.png`, about 600 pixels each) were drawn with the prompts below (Mike, 2026-12-16), replacing soft ones cut from the mockup itself; the sheets are `Images/Phone/apps_1.png` and `apps_2.png`. To redraw them, run both in one new ChatGPT chat with `Images/Phone/home_mockup_3.png` attached to the first message, and save them as `Images/Phone/apps_1.png` and `apps_2.png`. Slice each with `tools/slice_sheet.py` (it needs SciPy; without it, put `uv run --no-project --with pillow --with numpy --with scipy python` in place of `python3`), listing the tags left to right; the slices replace the cut-outs under the same names.

```sh
python3 tools/slice_sheet.py Images/Phone/apps_1.png app_map app_calendar app_messages app_wallet --out game/Assets/Resources/PhoneApps
python3 tools/slice_sheet.py Images/Phone/apps_2.png app_items app_jobs app_contacts app_settings --out game/Assets/Resources/PhoneApps
```

Sheet 1: `app_map`, `app_calendar`, `app_messages`, `app_wallet`

```
I'm attaching a mockup of my game's phone home screen. Redraw four of its app icons exactly as they are, the same objects, colours, art style and angle, as clean cut-outs: a sheet of four side by side in one row, evenly spaced with wide gaps of plain background between them, nothing touching or overlapping, on a flat plain light-grey background. Make the image wide landscape, at least 2000 pixels wide, each icon about 450 pixels across.

Each icon is its object alone, with no tile, frame, label or dark background behind it, so it sits on the grey like a cut-out. All four are the same size, each filling a square, seen from the same slightly-raised angle as in the mockup.

Style: the mockup's icons: bold dark outlines, clean cel shading, a little worn texture, warm reds, cream paper, brown leather and brass. Keep the shapes bold so each icon still reads when shown small on a phone, and keep a dark outline all the way round each one so it stands out on a dark navy tile.

No text, letters or numbers anywhere, and no people or hands. No drop shadows on the background, no frames, no borders, no rounded-square app tiles.

From left to right:
1. Map: a folded paper city map, its streets in a grid and a blue river curving through, with a big red location pin standing on it. The map has no names.
2. Calendar: a tear-off desk calendar with two brass rings at the top, a red header band, a blank grid of days and one day circled in red. The page is blank above the grid.
3. Messages: two speech bubbles, a cream one in front with three dark dots in it and a red one behind it to the right.
4. Wallet: a brown leather wallet with stitched edges and a brass snap on its strap, a few green banknotes sticking out of the top. The notes show no numbers or faces.
```

Sheet 2: `app_items`, `app_jobs`, `app_contacts`, `app_settings`. Send it in the same chat; it restates the format, because ChatGPT drifts over a long chat.

```
Same style, angle and size as the last sheet, redrawn from the same mockup. Make a second sheet of four app icons, side by side in one row, evenly spaced with wide gaps of plain background between them, nothing touching or overlapping, on a flat plain light-grey background, wide landscape, at least 2000 pixels wide, each icon about 450 pixels across. Each is its object alone, a cut-out with no tile, frame, label or background, with a dark outline all the way round. Bold shapes. No text, letters or numbers anywhere; no people (the Contacts silhouette is only a flat symbol), no hands, no frames, no borders, no rounded-square app tiles.

From left to right:
1. Items: a small dark-red leather chest with brass corners and a brass clasp, a cream spade on its lid.
2. Jobs: a brown clipboard with a brass clip, its cream sheet a checklist of three boxes, the top two ticked in red, with dark lines for the jobs.
3. Contacts: a ring-bound address book in brown leather with brass rings down its left side and coloured index tabs down its right, a plain cream head-and-shoulders silhouette on its cover (a flat symbol, not a drawn person).
4. Settings: a steel gear with eight teeth and a round hole in its middle ringed in red, brushed metal with a dark outline.
```

Sheet 2's clipboard is now Objectives' icon: `app_objectives.png` is that slice, copied over (Mike, 2026-12-21). To redraw it, slice sheet 2 as above and copy `app_jobs.png` to `app_objectives.png` before slicing the lunch pail.

Jobs' lunch pail (Mike, 2026-12-21) is one icon, `Images/Phone/apps_lunch_pail.png`. It's drawn large, so slice it and scale it to about 600 pixels: `python3 tools/slice_sheet.py Images/Phone/apps_lunch_pail.png app_jobs --out game/Assets/Resources/PhoneApps`, then shrink the result to 600 pixels on its long side.

**Wallet** (first version built 2026-12-18). What you have, what you owe and what you're owed, on one screen. What it holds, paying in person and keeping no history are settled (Mike, 2026-12-18); the rest of the layout is proposed (Claude).

- **The top** is your cash, large, with "Owed" and the total under it when you owe anything, the same two numbers as the bar at the top of the game. Raffy's envelope isn't in your cash until you choose to keep it (A1.5).
- **"You owe"** has a row for each creditor: their face, what the debt is, the amount, and the due date if there is one. Kasia's says "No due date".
- **"Owed to you"** is the same for money you've lent: the $500 you covered for Raffy, which he pays down through Juan, and later Jalen's tuition and Gus's IOU (Raffy and Gus added, Mike, 2026-12-18). It's never added to your cash or taken off what you owe, since it isn't yours to spend until it's paid.
- **Empty parts don't show.** A row arrives with the scene that makes the debt and goes when it's paid, so nothing hints at a debt you haven't met. With no debts either way, it says "You don't owe anybody."
- **A row opens its page:** who, how much, the terms (interest, due date), and a line or two on how it came about, written under the Contacts rules. Its button, "Go to Kasia's Tap", is the same trip as a job's. Ray's has no button until his loans are built, since there's no paying him yet. The words are in `wallet.ink`, drafts (Claude, 2026-12-18).
- **You pay in person, never on the phone,** as you say yes to a job (Mike, 2026-12-18). The Wallet moves no money and places no bets.
- **No hidden standing.** Kasia's limit grows and shrinks with how reliable you are, so the Wallet shows what you owe her, not what she'd lend. It doesn't show best bankroll either.
- **No history of money in and out** (Mike, 2026-12-18). Jobs already shows what each one-time job paid.

| Row | Terms shown | When |
| --- | --- | --- |
| Kasia's ledger | No interest, no due date | First version |
| Ray | The envelope money (A1.5) first, with no due date; his loans add interest and a due date | First version; loans when they're built |
| Raffy owes you | What's left of the $500 | First version |
| Flare markers | Your own debts at the Flare's cage, never Gus's; terms not set | When the cage gives credit |
| Jalen owes you | No interest, no due date | With the tuition bill |
| Gus's IOU | The amount; the paper itself is in Items | With S6 |
| Conditions | The commission's conditions on you, as a line item like a debt (Mike, 2026-10-27) | With the license hearing (A5.7) |

**Contacts** (Mike, 2026-12-18). Everyone you've met is in it: a scene that marks the meeting (`~ met += juan`) adds them. That includes the stand-ins at the bar and the motel desk, [Sam](#sam), [Chris](#chris), [Doreen](#doreen) and [Curtis](#curtis) (Mike, 2026-12-19). Walk-ons (the trucker, the wedding guests) and crowd faces never are, though their lines stay in the conversations they were part of.

- **The list** is alphabetical by name, as on a real phone. Each row is their face (cut from their neutral pose; their initial until they have one), their name and the place they're usually found, if they have one.
- **Their page** shows the same, then a few lines of what you know about them, then "Conversations", newest first: each one's day, time and place with its first spoken line. The lines are facts you've seen or been told, never hidden standing; they're written in `contacts.ink`, one `about_<id>` function per person, and grow as you learn more (the rules are on the writing rules page).
- **A conversation** is one scene, shown as it played: what was said, the narration (in italics) and the choices you took. It's filed under everyone of the cast who spoke in it. Scenes where none of them speak (the TV, a machine's get-up line) aren't kept. Each person keeps their newest 40 (a starting value, to tune); an older one goes only once it's past the newest 40 for everyone in it, so a regular's small talk never pushes out someone else's one talk. Texts show in the same list, marked "Text message".
- **Saving:** the conversations are kept in a file of their own beside the save, written when a scene ends. A save from before Contacts starts its history then; its blurbs are there at once, since they come from the story's flags.

**Messages** (Mike, 2026-12-18). People you've met text you: a reminder, an invitation, some news.

- **A text coming in.** A banner drops in under the top bar for about 6 seconds with their face, their name and how the text starts; a tap opens it. A red count stays on the phone button and on the Messages tile until you've read it. Texts never land during a game, a scene or sleep: they wait until a place's screen is back, marked with the time they were sent. Nobody texts you while you're at their place.
- **The app.** A thread for each person, whoever texted last on top. In a thread theirs are cream bubbles on the left and yours red ones on the right, oldest first. The newest text has a button that takes you to the place it's about, while there's time to get there.
- **Answering.** Only invitations take an answer, one of two. Yes puts it on the Calendar. An invitation you don't answer lapses with no harm, and may come again another week. If you say yes and don't show, they remember. Jobs are still agreed in person, so a text about work is only a reminder.
- **Scheduling.** A text has an hour and a rule for the days it's sent, checked against the story when the hour comes. Calling off a shift calls off its reminder.

The first texts (hours, days and counts proposed, Claude, 2026-12-18, to tune; the words are drafts in `messages.ink`):

| From | Text | When |
| --- | --- | --- |
| Kasia | You're on the bar-back shift tonight | 2:00 PM that day; another at 9:30 PM if you haven't come |
| Kasia | The wedding's tonight | 1:00 PM that Saturday; another at 10:00 the next morning if you missed it |
| Kasia | You're stocking tomorrow | The evening before one of your mornings; another at 9:30 AM if you missed it |
| Juan | Come and bowl a game with him at eight, no money (answer by eight) | 3:00 PM on a Thursday, once you've bowled 3 games at the Lanes, at most every two weeks |
| Juan | Chuy's team is short a bowler (answer by 7:30) | 3:00 PM on a Tuesday they're short, once you've subbed before; the first ask is in person |
| Juan | There's a place he should tell you about (the Starflare) | Noon, two days after Kasia's wedding is settled, if he hasn't told you |
| Raffy | His next payment is waiting | 11:00 AM, the day after the last one, while he's paying |
| Rosa | She's dealing tonight | 4:00 PM on a Wednesday, once you've sat with her, at most every two weeks |

Juan's game: be at the Lanes between 7:30 and 9:00 and he puts you on his lane for nothing. Miss it, or miss a league night you said yes to, and he says so once, the next time he comes over; it takes 1 off your standing with him and leans you toward flaky (proposed).

Still to come, each as a new entry: casino meetings, [Chase](#chase)'s nights out and jobs from unknown numbers.

**Objectives** (Mike, 2026-12-21; built 2026-12-21). The things you've got to do that have no date or time, in Settings' old place on the home screen.

- **Three apps, three jobs** (Mike, 2026-12-21). The Calendar is your dated to-do list: shifts, the wedding, Juan's game, league night, and what's on around town that you've heard of, with no opening hours (those are for the Map, later). Jobs is a classifieds page: what's yours, what's open, the pay and what you've done. Objectives has only the goals with no date or time, so the three don't overlap. It was briefly named To Do, but a to-do list is really the Calendar without the hours. Invitations stay in Messages, which badges them.
- **What's on it.** The story's goals, each something a person has pointed you at, the way Dot's hints do: find the bar you passed, see Kasia tomorrow (night one, once she's told you to play a few, get some sleep and come see her; done when she asks about the coupons; Mike, 2026-12-22), hold Raffy's envelope, Ray wants his envelope, see the Starflare. Goals still to do come first, in story order; under Done, the ones you've seen through, the latest first, with a red tick.
- **A goal's page** says what it is and where, with a button that takes you there (the same trip as the Map's).
- **The goals' words** are in `objectives.ink`: one function per goal, which says where the goal stands and what its page says. A goal never gives away a step the story hasn't given you (drafted, Claude, 2026-12-21).
- **Settings** (sound, text speed, the bowling hand) have no place yet. Either a gear in the status bar beside the battery, or a ninth app on the home screen, which would want another app to make ten (Mike, 2026-12-21). Not decided.

**Jobs** earn less than a good night at the tables, so gambling stays the way up.

- Pay: honest jobs $40 to $150 a shift; trusted repeat work up to about $250; crooked jobs $200 to $400, each adding heat or another risk.
- Each job costs a slot of the day (morning, afternoon, evening or late night) or runs a few days. Its real cost is a night away from the tables.
- Most shifts pay out in one panel with a line of flavour. The first shift, and about one in three after, is a short event with one or two choices from that job's own pool; the choices nudge the scales.
- New employers are met in person first; then their jobs appear in the tab on their own. Some jobs show only when you're broke or once someone trusts you. Repeat jobs for one person open their story.
- Crooked jobs form a ladder: running bets for Mitch, steering marks to the Cinder Room and selling information open early; collecting for Ray opens after several Ray jobs and can put someone you know (the rival, Kiran, even Gus in act 4) in front of you.
- The full job table is on [Rules and systems](#rules) and in task 13's planning record.

**Steady jobs** (Mike, 2026-12-13). The jobs above are one-off gigs; a steady job is a schedule, a slow way to win back lost money.

- **The first is bar-back at [Kasia's Tap](#kasias-tap):** stocking the bar before she opens at noon (about 8:00 to noon, proposed, Claude, 2026-12-13, to tune), so you finish as she opens and can stay. It grows out of the one-off bar-back shift in A1.3; when both her jobs are done she says "You keep showing up", and she offers the regular mornings from there. The two are different jobs on purpose (Mike, 2026-12-13): the A1.3 shift stays a busy evening behind the bar until close, her tryout, and the steady job is the quiet morning stocking before the doors open. Her offer carries the difference, "I've got nights covered, but I could use more help in the mornings." (Mike, 2026-12-19).
- **You choose your mornings, up to three a week,** when she offers; you can change them by asking her. It's opt-in and can be given up.
- **It pays $60 a shift, $40 if you turn up tired** (once the tired mark is showing).
- **Miss a scheduled shift and you lose that day's pay.** Missed shifts feed the reliable/flaky scale, and she remarks after the first and the second. **Miss three in a row and the mornings go to someone else** until you ask her for them back.
- **Watch the wage:** going broke opens content (Ray's loans, the car under the Bridges, staking), so a steady wage must rebuild a stake slowly enough not to close those doors. A second steady job at the Lanes can follow; later, daytime activities and side quests give the day more to manage (Mike).

**Jobs in the game** (Mike, 2026-12-18; built 2026-12-18). Five so far: Kasia's coupon errand, her bar-back shift and wedding (each once), her steady mornings, and Juan's lane shift.

- **The list** has three parts. "Yours" is what you've said yes to, "Open" is what's still on offer, including jobs you turned down, and "Done" is the one-time jobs behind you, ticked, with what they paid. Each row is the job, its place, when, and the pay.
- **A job's page** shows who it's for, when, the pay and what the work is (`jobs.ink`, under the Contacts rules). You say yes in person, never on the phone. Its button, "Go to Kasia's Tap", is the same trip as tapping the place on the Map, with how long it takes under it; if you're there already it says so. Miss a booked night and the row says to talk to Kasia.
- **Kasia's mornings** are the steady job above. She offers them the first time you walk in on a day after she's sent you through the back door. Pick or change your days on her stool: a checklist of the seven days, where you tick up to three and shake on it (Mike, 2026-12-19). On a morning, the shut front has "Knock on the door" from 7:30 to 9:00, and you finish as she opens. The Calendar lists them in gold.
- **Juan's lane shift** is $50 for four hours of shoes, trash and wiping down. He takes someone on from noon to 2:00 on Tuesdays, Fridays and Saturdays (proposed, Claude, 2026-12-18, to tune): "Work the lane shift", out on the lanes, with nothing to book. "Ask if he needs a hand" on the lanes, any day after you meet him, is how you hear of it; only then is it in Jobs and the Calendar, and only then is there a shift to work (Mike, 2026-12-22). It doesn't change how warm he is to you.
- **The events:** each job's first shift, and every third after that, is a short event with one choice, three for each job so far; the rest are a line of flavour and the pay. Kasia's are a delivery a case short, Stan at the door two hours early, and a dropped case nobody saw. Juan's are the league regular short on his fees, a birthday party out of time, and a man who sits down and says he fell. All the lines are drafts (Claude, 2026-12-18).
- **The numbers** (pay, days, hours) are in `Wages.cs` and `Hours.cs`, to tune. All three mornings and all three lane shifts come to $330 a week.

**Items.** Every item is meaningful: a suit for the Obsidian door, a gift to patch up Dot and Gus, Gus's lucky chip (a last-night keepsake: at A3.3 he presses one of the Flare's own chips into your hand; it can't be cashed after the closing, and Troy buys it for almost nothing; Mike, 2026-10-30). They're all in one grid, with no limit (Mike, 2026-12-18; it was 12 slots, with story keys in a row of their own). Story keys look the same as the rest but can't be stolen, or pawned unless a scene offers it. They're what people gave you: Raffy's envelope and the drive in it (Revaris's old encrypted key ledger), Gus's IOU, Pete's pin, the Cinder Room password, and Vivian's jeweler's receipt. No room 9 key: Richard keeps it all game (Mike, 2026-10-30). Tapping an item opens its page (no portraits), with what it is, who gave it to you, where and why; options that spend one name the giver ("Hand Wren the drive Raffy gave you"), and the record card ends with what you still hold, each with its giver's name, names only and no counts (Mike, 2026-10-28). Richard gives no item. Troy at Bridgehead Loan & Pawn buys items for a fraction and holds them a few days so you can buy them back.

**Items in the game** (Mike, 2026-12-18; built 2026-12-18). Seven so far: Kasia's box of drink coupons (till Juan has it), Raffy's envelope (till A1.5 settles it), the drive, Raffy's helmet, and the urethane ball, reactive ball and shoes from the Lanes.

- **The grid** is a picture and a name for each, three across in portrait and five in landscape. With nothing to show it says "Nothing yet."
- **An item's page** is a big picture, where it came from ("From Raffy, at Millstone Lanes"), and a few lines that change as the story does, written in `items.ink` under the Contacts rules ([writing rules](#writing)).
- **Some have a button.** "Open it" on the envelope works wherever you are, and the scene plays over that place. "Plug it in" on the drive only shows in your motel room, where the old laptop is. Both were rows in the room; now they're only here. "Keep Raffy's cash" stays in the room.
- **The helmet** comes with Raffy's first payment through Juan, if you covered his $500.
- **In the story** it's one ink list, `items`, beside `met`: a scene gives with `~ items += raffy_envelope`.

The balls and shoes use the lane's own pictures. The other four are drawn too (Mike, 2026-12-18; `Images/Objects/items_1.png`); an item with no picture shows its initial. To redraw them, attach `Images/Phone/home_mockup_3.png` to a new ChatGPT chat with the prompt below, save the result as `Images/Objects/items_1.png`, and slice it:

```sh
python3 tools/slice_sheet.py Images/Objects/items_1.png coupon_box raffy_envelope raffy_drive raffy_helmet --pocket-match 0.6 --out game/Assets/Resources/Items
```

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

## Clue puzzles

Visual clues are worked with a short puzzle (settled by Mike, 26 Oct 2026). Solving it reveals the clue image and sets the clue flag. Each puzzle type matches the kind of clue, so the puzzle reads as part of the story.

| Type | Clue it fits | Examples |
| --- | --- | --- |
| Slide puzzle | A torn photo or a cut-up surveillance still | Rosa's torn patch (M1), the band photo (S4) |
| Spot the difference | Two panels that should match | Kiran's color-up before and after (M3), two signatures |
| Tile rotate or jigsaw | A shredded or scrambled document | A ledger page, a plate-reader still, Ray's shredded key from the Cinder Room burn bag (a "haystack" setting: a few handwritten scraps, old key and new, among months of printed strips, Mike 2026-10-28) |

- **Randomized for replay:** a fresh shuffle each time, the difference in a different spot, and tile count scaled to the clue's difficulty.
- **Optional:** you can skip a puzzle and get the clue a weaker way (pay someone, or ask Felix or Nora).
- **No fail state:** the cost is time; a puzzle takes a slice of the day, like a job.
- **Evidence, never certainty:** solving one never settles a "can't be sure" moment, so the cheating rule holds. Puzzles never appear at a real table.
- **Replayable once played:** a puzzle you've solved in the story goes on a puzzle shelf on the phone, where you can replay it with a new shuffle any time. Replays don't change story state.
- **Build note:** each type is one reusable Unity component that takes a story image and a difficulty setting, so a new clue is new art plus data.

## Event and interruption system

Events are data, not code: each declares when it can fire, and the event director picks from the eligible pool. Adding content means adding event files and Ink knots, not rewiring the game.

**Kinds**

| Kind | Fires | Moves the main story | Examples |
| --- | --- | --- | --- |
| `beat` | At a break point, once, top priority | Yes | A1.1 to A5.7 |
| `reveal` | At a break point, once, when its seed flag is old enough | No; adds a bonus or a variant | The S1 to S13 payoffs |
| `random` | At a break point, by weight, with cooldowns | No | Venue and broke-path events |
| `table` | Mid-session, every `rounds_between` rounds | No | The 26 table events on [Event codes](#events) |
| `job` | During a job shift | No | Each employer's pool |

**Break points** (the only moments a non-table event may interrupt): getting up from a table, entering or leaving a venue, waking up, crossing the river, finishing a job, and the start of a new day or season.

**Selection at a break point**

1. Collect events whose conditions match the current state (venue, act, beat, best bankroll, bankroll now, heat, debts, flags, days since a flag, NPC standing, scale leans, season, part of day).
2. Drop events on cooldown, or already used if one-time.
3. Fire the highest-priority eligible beat, if any.
4. Otherwise fire an eligible reveal, if any.
5. Otherwise roll the interruption chance and pick one random event by weight.
6. Hand the scene to Ink, then apply its effects.

**Table events** run on their own counter: a random interval in `rounds_between` (about 40 to 80), at most two or three per sitting, no repeat for a few in-game days, stakes scaled to your current bet, and never a rigged game.

**Seed rules** (settled 21 Oct 2026)

- A seed is a small, forgettable moment that sets a flag with the day it was set. Nothing on screen says a seed was planted, and there's no journal.
- A reveal waits at least a week of in-game time, often an act, and fires only at a break point.
- The callback cue is a small inset of the seed's original panel plus one line ("The trucker from Bridgehead.").
- Missing a seed never locks a beat; the beat still happens, without the bonus. Some seeds go nowhere on purpose (S12).

**Event schema (starting format)**

Mike's format to refine when the event director is built. The seed itself only sets a flag (`helped_trucker`); this is its reveal.

```json
{
  "id": "trucker_saves_spaceman",
  "kind": "reveal",
  "venues": ["starflare_club"],
  "conditions": {
    "act": 3,
    "beat": "last_night_on_the_floor",
    "flags_all": ["helped_trucker"],
    "flags_none": [],
    "days_since_flag_min": { "helped_trucker": 7 },
    "best_bankroll_min": null,
    "npc_standing_min": {},
    "scales": {},
    "seasons": [],
    "heat_max": null
  },
  "fires_at": "break_point",
  "priority": 0,
  "weight": 10,
  "cooldown_days": 0,
  "one_time": true,
  "callback": { "inset": "bridgehead_trucker", "line": "The trucker from Bridgehead." },
  "scene": "ink:seeds.trucker_saves_spaceman",
  "effects": { "flags_set": ["spaceman_saved"], "standing": { "gus": 5 } }
}
```

- `scales` takes a lean, for example `{"generous": 1}`; `npc_standing_min` takes `{"gus": 20}`.
- Table events use the same shape with `kind: "table"` and `"rounds_between": [40, 80]` in place of `fires_at`.
- Effects can live in the Ink script instead; the JSON keeps eligibility and pacing where the engine can query and tune them.

## Story structure

One main storyline in five acts, with places to settle along the way. The Starflare's fate is the background story; most play time goes to the tables, the city, NPC arcs and the mysteries. Beats inside an act can come in any order unless a gate says otherwise. Every beat is on [Story timeline](#timeline).

| Act | Gate in | What happens |
| --- | --- | --- |
| 1. The Flare (~8h) | Start: $200 and a car | Backwater to the Starflare; you get attached to Gus and the regulars as the decline shows |
| 2. The bailout (~8h) | $5,000 + Gus's trust + two weeks | Ray collects; Gus refuses Tae; "a friend of Ray's" (really Revaris, Umbra's secret front) buys the Flare and puts its land into the Levee Stadium District |
| 3. The fall (~8h, always happens) | $25,000 + a season after the bailout | Starflare Field is announced, the Flare is condemned, the regulars scatter, the Field timer starts at the ground-breaking (A3.5) |
| 4. Winning back the name (~10h) | Who bought the Flare solved (M2) + $50,000 | Gus admits he sold to the mob; you win the name back by leverage, clean or dirty |
| 5. The new Starflare (~8h) | Name won back + $250,000 (your quarter of the land) | Gus signs the name over to you (O1), Vivian's land, backers, a new rocket sign, the license hearing, opening night |

**The other story systems**

- **NPC arcs.** Core characters get a full arc with stages, NPC state and a portrait; supporting characters get a portrait and events. Influence runs both ways: you change their lives and they change your path. Side arcs (R1 to R10) hook into the spine at fixed beats.
- **Authored drift.** Some NPCs change on schedule regardless of the player (Pete goes to the Aurelian at the fall; the rival slides into debt). The player's flags decide the flavour, not whether it happens.
- **Mysteries.** Four at launch (M1 to M4). Clues are flags spread across broke and rich venues, found in any order. Only M2, who bought the Flare, gates the main story.
- **Broke and rich paths.** Going broke opens side stories and jobs (the car under the Bridges, Ray's loans, Backwater work, staking: a backer fronts your bankroll for a big cut and you owe them, a contract, not a rescue, Mike 2026-10-30) but doesn't move the main line. Getting rich opens venues, people and the act gates. Some players will lose on purpose to see the broke content; that's the design working.

**Clean or dirty** (settled 26 Oct 2026). Act 4 has no cash route: once sold, it's sold, and the name comes back only through leverage. There are three routes: Richard's box against Bennett (A4.4), evidence against Umbra (A4.3) and the by-the-book conflict-of-interest complaint (A4.11). Each has a white-hat version (proof of real wrongdoing that never hurts an innocent person) and a black-hat version that is faster or cheaper. The dirty version wins the name too, and the game remembers: heat goes up, the crooked or ruthless lean grows, Gus, Dot, Rosa, Ed and Richard cool on you, Wren takes notice, the license hearing sets stricter conditions, and the story leans toward the Starflare without Gus (outcome 2) unless you repair things.

**The license hearing** (A5.7). The state gaming commission grants every casino license; the alderman gives only the local sign-off (zoning and permits). Before opening night the commission judges your whole record: heat, raids, illegal games, the informant path, and flags such as your name on Bennett's petition (S7) and Wren's file (S10). You pick who speaks for you from people you've earned. You then face one hard question about the camera deal (did Gus know what he was signing, and when did you find out): tell the truth, bluff, or, only if you heard Gus's confession at A4.1, take the concealment onto your own record (Mike, 2026-10-28). O3 and O4 each get a short version of the hearing with the same question (Mike, 2026-10-30). It never fails: the worst result is conditions (a fine, a delay, a few weeks of clean play), never a lost license.

- **Tell the truth** ("He knew. He told me. I used it to get the name back."): the conditions name Gus in the record and bar him from ever running or hosting a licensed floor; he can still cut the ribbon as a guest. Your license comes with a year of commission audits, black-hat act 4 leverage comes out too and the conditions stack, and Ed and Graham/Claire count the honesty for you (Mike, 2026-10-27).
- **Dress it up** ("He was defrauded like everyone else."): a bluff on information, told for Gus while he says nothing. It holds unless someone in the room knows better: a hostile Bennett (he traced the camera company himself) or Gus's recording in evidence (Richard's box went to Ed at A4.4). Exposing Umbra at A4.3 doesn't break it on its own. A failed bluff sets the strictest conditions in the game (Mike, 2026-10-27).
- **Take it** ("I won't speak for him. I knew before I filed, and I filed anyway."): you own the non-disclosure, not the deal. Gus holds no license, so the cost is yours: a probation year (licensed-only play before opening night, a fine, a commission observer on opening night), and Gus is never named (Mike, 2026-10-28).
- If you bought the name from Wren and Gus has turned on you (O2), the question is about your own purchase and only the first two answers exist. Conditions show in the Wallet as a line item, like any other debt. Sample black panel: *Nobody at the table looked at Gus. That was the tell.* (Mike, 2026-10-27)

## Outcomes, endings and post-game

Ten outcome codes. Only 1 and 2 end the main story; seven are resting points you can always climb back from, and 9 is a setback you play through, not an ending (the code stays so nothing is renumbered; Mike, 2026-10-29). What leads to each and the way back: [Outcomes](#outcomes).

| # | Outcome | Kind |
| --- | --- | --- |
| 1 | The lakefront Starflare with Gus | Final (opening night) |
| 2 | The Starflare without Gus | Final (opening night) |
| 3 | The Starflare floats | Resting point |
| 4 | The people's Starflare | Resting point and stepping stone to act 5 |
| 5 | Tae's restaurant | Resting point |
| 6 | Gus lets go | Resting point |
| 7 | The name stays with Starflare Field | Resting point (the Field timer ran out) |
| 8 | Mob takeover (the Revaris showcase) | Resting point |
| 9 | Burned down | Setback, not an ending (only after A3.3; no epilogue) |
| 10 | The sellout | Resting point |

- **End trigger:** opening night of the lakefront floor (A5.6), after the license hearing.
- **No leaving ending:** the cash-out / drive-away is cut (Mike, 2026-10-27). At the end you stay and run the new casino/hotel.
- **Epilogue builder:** about 8 still panels, one builder for every ending: (1) what became of the Starflare, (2 to 7) the 5 or 6 cast you touched most, picked from standing, flags, heat and the scales, (8) a Northlight newspaper front page (the mayor's race, Starflare Field, Umbra), then your record card.
- **Post-game:** endings 1 and 2 lead to light owner mode (hiring, hosting whales, keeping up with the Aurelian; gambling stays the main activity) with the tower and launch pad as goals. Each resting point adds one place or routine to the city plus its way back. No new systems beyond light owner mode.

## Platform and technical approach

Ship on iOS and Android first; consider a Switch 2 port if the game succeeds. The engine is Unity with Ink (settled by Mike, 26 Oct 2026), mainly to keep the Switch 2 door open.

| Decision | Choice | Why |
| --- | --- | --- |
| Engine | Unity (settled 26 Oct 2026; Godot was the alternative) | Mature mobile export and a Switch 2 path through Nintendo's developer program; Godot needs a third-party porting service for consoles |
| Narrative | Ink, via inkle's Unity integration | Branching story with variables and conditions in plain script files |
| Content data | JSON (or YAML) files for events, venues, jobs, items and NPCs | Tune content without touching engine code |
| Saving | Autosave after every round, choice and job | Phone sessions get cut off mid-hand |
| Orientation | Portrait first, adaptable to landscape | One-handed play now, Switch later |
| Input | Large tap targets for chips, cards and choices | Touch first; maps to a controller later |

**Architecture sketch**

| Module | Owns |
| --- | --- |
| Game modules | One per casino game: rules, odds, round flow; they report results and break points |
| State model | Bankrolls, debts, heat, scales, NPC state, flags with timestamps, Items |
| Clock | Parts of the day, days, seasons, the Field timer; advances only by the rules above |
| Event director | The table-event counter and break-point selection over the event files |
| Ink runtime | Scenes; reads and writes state through a narrow variable bridge |
| Phone | Wallet, Jobs, Messages, Items, Map, Calendar; the job list |
| City | Map, travel, housing, venue entry checks |
| Puzzle components | Slide, spot the difference, tile rotate or jigsaw; take an image and a difficulty; the phone's puzzle shelf |
| Epilogue builder | Picks and orders panels from state |

Game modules never read story state. A story moment that makes a table crooked sets a session modifier on that module; nothing else touches the odds.

## Art and audio direction

A gritty, inked graphic-novel look: bold black outlines, heavy shadows, cel shading and muted, desaturated colour with a little warm neon. Still panels keep the art burden low. It replaces the earlier 16-bit pixel-art look (Mike, 2026-10-30). The prompts and pose lists for every portrait are on [Portrait prompts](#portraits); the prompts for every place's plates and inserts are on each place's page, with the how-to on [Plate prompts](#plates).

| Asset | Source |
| --- | --- |
| Cards, chips, dice | Drawn in code, or Kenney.nl CC0 packs for prototyping |
| UI elements | Kenney.nl CC0 packs, restyled |
| Tables, slot symbols, backgrounds | Illustrated in the same inked style, with a fixed palette per district |
| Character portraits | Generated with ChatGPT from the [Portrait prompts](#portraits) (Mike, 2026-11-23; Leonardo.ai or Adobe Firefly before): an expression sheet per character, then each pose as its own image. About 30 characters (9 core, 10 supporting, and 11 minor with portrait: Richard, Troy, Jeff and Kristi at the Millstone Lanes desk, Sam and Chris at Kasia's Tap, Doreen and Curtis at the Slack Water desk, and the Flare regulars Walt, Lorraine and Augie), plus the six romance versions if they get portraits |
| Story panels | Still poses over backgrounds; a seed's panel is reused as its callback inset. In a conversation the speaker stands big in the foreground, cut off by the bottom edge, and the plate steps back behind them (a little darker, greyer and softer, with a light vignette round the face), coming back as drawn when they've gone. Figures take the room's light (lamplight in a bar at night, a cool cast outdoors after dark) and a soft shadow, so one set of poses serves every place, time and weather; in a two-shot whoever isn't speaking dims. The art itself is never changed. Settings in one place in the game (`SceneLooks`), by place and character (Mike, 2026-11-28; starting values to tune by eye) |
| Music and sound | Not yet decided |

- **No character animation.** Characters change by swapping poses; motion is written as text. The only movement is presentation: a figure fades in with a small rise as they step into a conversation, and a pose swap is a quick crossfade (none of it for players with reduced motion on).
- **One frame, each place's light.** Every screen outside the games is drawn in the phone's look: a navy card with faint diagonal bands and a sweep of dark red across a corner, headings between notched rules, glass tiles with a thin edge and a red corner on the one chosen, and a red button for the way on. The shapes never change from place to place. The accent colour does: teal is the default, and a screen that sits on a place's picture takes that picture's light in its place, the way figures take the room's light. Where you write or tick in something of the place's own, that part looks like the thing itself. Dot's register, the first screen you fill in, is the model: it stays over the picture of the book, its edges and rules are brass from the lamplight, and the name line and the tick squares are the ledger's paper, written in ink (Mike, 2026-12-16).
- **Districts read at a glance.** Each has its own key light and palette (on [Northlight](#city)); weather is a plate variant per view: while it rains a view shows its `_rain` plate and while it snows its `_winter` (snow) plate, if it has one; both show weather falling, so they follow the sky, not the season, and a dry day in January keeps the usual plate (Mike, 2026-11-25). Snow lying without snow falling would need plates of its own.
- AI-generated art ships in the final game, portraits and plates alike, because there's no budget for commissions now (Mike, 2026-10-30; plates, Mike 2026-10-31). If funds allow later, commissioned art can replace it; the pose tags, expression sheets and plate prompts carry over as the brief. Plate prompts are on each place's page, with the how-to on [Plate prompts](#plates).

## Monetization and store

Premium, or a free demo with a one-time unlock. Never sell chips.

- **No selling chips.** It pushes the game toward "social casino" store rules and scrutiny, and it would break the design, since losing money is meant to open story paths.
- **Age rating.** Simulated gambling earns a mature rating on both stores; plan for an adult audience.
- **Store listing.** "Starflare Casino" plus a subtitle such as "A Casino Life Story" (the App Store allows 30 characters) and an icon with the rocket sign plus dice or a chip. Run a trademark search (USPTO and both stores) before launch.
- **Disclosure.** Any AI-generated content that ships must be disclosed where stores require it.

## Open questions and next steps

**Open questions**

- Music and sound direction (later).
- Price point and demo length (later).
- Proposals still open elsewhere: the job table's rows and the inventory list ([Rules and systems](#rules)), and the romance beats ([Romance](#romance)).

**Next steps**

- [x] Write the premise and protagonist (task 5, [The player](#player))
- [x] Outline the main story and endings (tasks 7 and 10)
- [x] Draft sample events across the venue ladder (task 9's seeds and the 26 table events)
- [x] Choose a working title (task 11: Starflare Casino)
- [ ] Prototype blackjack wired to the state model, clock and event director
- [ ] Write act 1's beats in Ink against the schema above
- [x] Settle the engine choice (Unity)
- [ ] Tune day length once the prototype runs, now that seasons follow the calendar (about 91 days each): the six-season main story and the season gaps (a season after the bailout, three seasons to Opening Day) were sized for 28-day seasons
