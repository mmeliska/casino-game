// MILLSTONE LANES: Backwater, night. Juan's bowling alley. The coupons (A1.3), then Juan at work,
// the lanes themselves (bowling, the bowling spec), and out the steel door, the back lot and his
// late game (street craps, from the Lanes' midnight close to about 4 a.m.).
// Included by northlight.ink. The licensed machines by the counter pay real money, like
// Kasia's (Mike, 2026-11-20): 8/5 video poker and the Ten Pin slot (Mike, 2026-12-02).

VAR saw_late_game = false
VAR rolled_with_juan = false

// Bowling. Juan warms to subbing most, to challenges won half as much, to open bowling never
// (Mike, 2026-11-23): his standing is 2 a sub night and 1 a challenge won (proposed numbers).
VAR bowled_at_lanes = false
VAR sub_nights = 0
VAR challenges_won = 0
// The sub ask: the day it came, and the day you said yes (the lanes read it to seat you).
VAR sub_asked_day = -1
VAR sub_tonight_day = -1
// Chuy's team is waiting for you right now: said yes, and it's near enough to seven. Set by the
// lanes before the clerk's lines, as you can say yes by text hours ahead (Mike, 2026-12-18).
VAR team_waiting = false
// Every game you've bowled here. After a few, Juan texts some Thursdays to ask you down for one:
// the day you said yes to (0 when there's nothing on), and the times you said yes, to his game or
// to the league, and didn't show, which cost you a little with him.
VAR lane_games = 0
VAR juan_game_day = 0
VAR juan_no_shows = 0
// The day you brought the coupons: Chuy's team doesn't ask you that night (Mike, 2026-12-03).
VAR coupons_day = -1
// Juan's lane shift: the last day you worked one, and how many.
VAR lane_shift_day = -1
VAR lane_shifts_worked = 0
// Whether Juan's told you about the lane shift: you asked if he needs a hand. Till then it's on no
// Calendar or Jobs list, and there's no shift to work (Mike, 2026-12-22, #28).
VAR asked_lane_shift = false
// The lanes from the seats, set by the code before each scene (MillstoneLanes.LanesView): full
// of league bowlers Tuesday 7 to 10, else the everyday lanes. Juan's scenes out on the lanes
// show it, so he's never standing in empty lanes on league night (Mike, 2026-12-22, #27).
VAR lanes_view = "lanes_lanes"
// S1: Chuy's ask for the league's shirts, after your first sub night.
VAR shirts_asked = false
VAR chipped_in_shirts = false
// Set by the lanes when you get up, for the lines after.
VAR games_bowled = 0
VAR best_game = 0
VAR challenges_won_tonight = 0
VAR sub_games_won = 0
VAR sub_finished = false
VAR walked_out_on = ""
VAR walked_out_stake = 0
// "I'd like a lane" (Mike, 2026-12-02): set by the lanes before the clerk's lines. What the first
// game costs, whether you took the lane, and the lane you're on, 1 to 20.
VAR lane_cost = 0
VAR took_lane = false
// Asked for a lane while the league has them and you're not subbing: the clerk says so, and
// there's nothing to take (Mike, 2026-12-06).
VAR league_has_lanes = false
VAR desk_lane = 0
// Juan's told you his name: on the coupons night, when you meet him (Mike, 2026-12-17).
VAR juan_introduced = false
// Juan's told you about the Starflare: the first time he comes over after Kasia's wedding,
// when you can go (Mike, 2026-12-15; it was on the coupons night). Bridgehead opens with it.
VAR juan_told_flare = false
// Your first game ever: the clerk fetches Juan to walk you through a shot (Mike, 2026-12-02).
VAR first_frame_with_juan = false

=== function juan_standing() ===
~ return 2 * sub_nights + challenges_won - juan_no_shows

// You said yes to Juan's game, or to the league, and the night's gone by.
=== function stood_up_juan() ===
~ return juan_game_day > 0 && (day > juan_game_day || (day == juan_game_day && hour >= 21))

=== function stood_up_league() ===
~ return sub_tonight_day > 0 && (day > sub_tonight_day || (day == sub_tonight_day && hour >= 22))


// Kasia's box of coupons: how you meet Juan. He knows what's through her back door and won't
// say it, so he points you back to her (Mike, 2026-12-15). The Starflare waits for the wedding.
// The clerk at the desk has sent you out to him (Mike, 2026-12-03), so he's on the lanes.
=== coupons ===
~ met += juan
~ juan_introduced = true
~ items -= coupon_box
~ coupons_day = day
# plate: {lanes_view}
Pins crash at the far end. Nobody cheers.
A man in a work shirt is wiping down the ball returns.
# pose: juan_flat
JUAN: Is that box from Kasia's?
* [Hand him Kasia's box.]
    JUAN: Those are the coupons. Good. The league drinks better on her dime.
* [Say Kasia sent you.]
    JUAN: Then that's my box. I'll take it.
- JUAN: Tell her thanks. I'm Juan, by the way. This is my place.
JUAN: Just a heads up... On Tuesday nights we have a big league going on.
JUAN: Come on by if you want to meet some of the bowlers.
* [Ask where a person plays cards around here.]
    JUAN: Kasia's got machines. You've seen those.
    JUAN: Go back and talk to Kasia. She'll point you in the right direction.
* [Watch the bowler on lane six.]
    JUAN: He's a league guy, practising. Don't stand behind him.
- # pose: juan_flat
JUAN: Tell her the box made it.
JUAN: Help her out when she asks. She looks after people who do.
JUAN: Shoes go back on the counter. Not the ball return.
-> END


// THE FRONT DESK. Walking in, the clerk on shift greets you and asks what they can do for
// you (Mike, 2026-12-02): the desk's choices (a lane, the betting games, a chat, equipment,
// watching, leaving) are the venue's. Jeff and Kristi swap mornings and nights every day; whoever's on sells the
// balls and shoes. Neither says a word about the back lot.

// Jeff: chatty, warm, a story for everything; "ope" when caught out.
=== desk_jeff ===
# plate: lanes_counter
{met !? jeff:
    ~ met += jeff
    # pose: jeff_neutral
    JEFF: Hi there! Welcome to Millstone. I'm Jeff.
    # pose: jeff_story
    JEFF: Lanes are past the machines. We rent the shoes behind me for two dollars.
    JEFF: I bowled here thirty years, then the knee went. Now I hand out shoes.
    -> ask
}
{
- raining():
    # pose: jeff_wince
    JEFF: Ope, wipe your feet, would you? Juan has a fit about the approaches.
- snowing():
    # pose: jeff_wince
    JEFF: Ope, stamp that snow off. Salt eats the approaches.
- items ? bowling_shoes:
    # pose: jeff_neutral
    JEFF: Your own shoes! Now you're a bowler.
- else:
    # pose: jeff_story
    JEFF: {~There you are. Lane four's running nice.|Back again! Chuy's average went up two pins.|Hi there. You know where the shoes are.|Ope, I nearly missed you. The lanes are open.}
}
-> ask
= ask
{items ? coupon_box:
    # pose: jeff_story
    JEFF: Ope, is that Kasia's box? Juan's been waiting on that.
    JEFF: He's out on the lanes, wiping down the ball returns.
    # pose: jeff_neutral
    JEFF: If you need anything after, come on back to the counter.
    -> END
}
# pose: jeff_neutral
JEFF: So! What can I do for you?
-> END


// Closing time with you inside (the Lanes: 9:00 a.m. to midnight): whoever's on the desk comes
// to tell you, at the next break point after midnight. The first time, from either of them,
// teaches the hours. Neither says where the night goes from here.
=== lanes_closes_jeff ===
# plate: lanes_lanes
{lanes_closes_jeff + lanes_closes_kristi > 1:
    # pose: jeff_neutral
    JEFF: Ope, that's midnight already. Lights are going off.
- else:
    # pose: none
    The lane lights click off, pair by pair, from the far end.
    # pose: jeff_wince
    JEFF: Ope, sorry, that's midnight. We're closing up.
    # pose: jeff_story
    JEFF: Doors open again at nine, every day, rain or shine.
}
-> END

=== lanes_closes_kristi ===
# plate: lanes_lanes
{lanes_closes_jeff + lanes_closes_kristi > 1:
    # pose: kristi_flat
    KRISTI: It's midnight. {items ? bowling_shoes:Lights are going off.|Shoes go on the counter.}
- else:
    # pose: none
    The lane lights click off, pair by pair, from the far end.
    # pose: kristi_flat
    KRISTI: It's midnight. We're closed.
    # pose: kristi_neutral
    KRISTI: We're open nine to midnight, every day.{items !? bowling_shoes: Leave the shoes on the counter.}
}
-> END


// Kristi: quick and short, warm underneath; knows you by your shoe size.
=== desk_kristi ===
# plate: lanes_counter
{met !? kristi:
    ~ met += kristi
    # pose: kristi_sizing
    KRISTI: Hi. I'm Kristi. Let me guess your size.
    # pose: kristi_neutral
    KRISTI: Lanes are past the machines. Rentals are two dollars.
    -> ask
}
{
- raining():
    # pose: kristi_flat
    KRISTI: Wipe your feet. Juan's already mad about the rain.
- items ? bowling_shoes:
    # pose: kristi_neutral
    KRISTI: You've got your own shoes. Good, that's one less pair to spray.
- bowled_at_lanes:
    # pose: kristi_sizing
    KRISTI: Same size as last time? I've got them.
- else:
    # pose: kristi_neutral
    KRISTI: {~Hi again. The lanes are open.|Juan's on the lanes. He'll find you.|Shoes are right here when you want them.}
}
-> ask
= ask
{items ? coupon_box:
    # pose: kristi_neutral
    KRISTI: Are those Kasia's coupons? Juan's on the lanes. Take them out to him.
    KRISTI: If you need anything after, come back to the counter.
    -> END
}
# pose: kristi_neutral
KRISTI: What can I do for you?
-> END


// CHATTING AT THE DESK (Mike, 2026-12-02): bowling, the machines, or the gossip, by whoever's
// on. Lines proposed (Claude, 2026-12-02). Never the back lot.

=== desk_bowling_jeff ===
# plate: lanes_counter
# pose: jeff_story
JEFF: Open bowling's two dollars a game. Shoes are two more, till you buy your own.
JEFF: Between games, a league guy might challenge you for money.
JEFF: Chuy does it to everybody. He carries a one-eighty-five, so watch yourself.
JEFF: Tuesdays from seven to ten, the league has every lane, and you watch.
JEFF: Unless a team comes up short. Then anybody with shoes on can sub.
-> END

=== desk_bowling_kristi ===
# plate: lanes_counter
# pose: kristi_neutral
KRISTI: It's two dollars a game. Shoes are two more, unless you've got your own.
KRISTI: League guys might challenge you between games, for cash.
KRISTI: Tuesdays from seven to ten, it's league night. You watch.
KRISTI: Unless a team's short, and then they'll grab anybody.
-> END

// The licensed machines by the counter: 8/5 poker and the Ten Pin slot (Mike, 2026-12-02).
=== desk_games_jeff ===
# plate: lanes_counter
# pose: jeff_story
JEFF: We've got two machines right there by the wall, state licensed and everything.
JEFF: Poker pays eight on a full house and five on a flush.
JEFF: It's printed right there on the glass.
JEFF: The Ten Pin's got strikes and spares on the reels.
# pose: jeff_neutral
JEFF: Three strikes across, that's the big one. I've never seen it myself.
-> END

=== desk_games_kristi ===
# plate: lanes_counter
# pose: kristi_neutral
KRISTI: There's a poker machine and a slot. They're both licensed.
KRISTI: The poker's eight-five. The slot pays big on three strikes.
# pose: kristi_flat
KRISTI: Don't ask me how to win.
-> END

// The lanes' gossip: small and local, a different story each time.
=== desk_gossip_jeff ===
# plate: lanes_counter
# pose: jeff_story
{shuffle:
- JEFF: Fella rolled a 290 here in '94. Left the ten pin standing.
  JEFF: He still comes in Thursdays, and he still talks about that ten pin.
- JEFF: Lane two's team got matching shirts. Then the sponsor folded.
  JEFF: So they bowl for a muffler shop that isn't there anymore.
- JEFF: A couple met on lane five. They've been married thirty years now.
  JEFF: They still bowl Sundays. She still beats him.
- JEFF: Chuy's average went up two pins. He says it's the new ball.
  JEFF: It's not the ball. It rolls the same as the old one.
- JEFF: Juan rebuilt the pinsetter on four with parts off a boat trailer.
  # pose: jeff_wince
  JEFF: Ope, don't repeat that. It runs fine.
}
-> END

=== desk_gossip_kristi ===
# plate: lanes_counter
# pose: kristi_neutral
{shuffle:
- KRISTI: Lane three's lights flicker. League guys say it's a ghost.
  KRISTI: It's the wiring.
- KRISTI: Somebody left a sixteen-pound ball in the return a month ago.
  KRISTI: Nobody's claimed it. It's the house ball now.
- KRISTI: League guy tried to sneak in his own beer Tuesday.
  KRISTI: Juan made him bowl a whole game holding a pop.
- KRISTI: I'm studying for my real estate license, mostly on slow nights.
  # pose: kristi_flat
  KRISTI: Don't tell Jeff. He'll tell everybody.
- KRISTI: Size eleven walked off with my good pen Saturday.
  KRISTI: Nobody else in here wears an eleven.
}
-> END


// "I'd like a lane": the clerk says what it costs, and you take it or back out (Mike,
// 2026-12-02). Short of the cost, or while the league has the lanes, there's nothing to take.
=== lane_cost_jeff ===
# plate: lanes_counter
# pose: jeff_neutral
{
- team_waiting:
    JEFF: Chuy's team is waiting on you. Lane four.
- league_has_lanes:
    # pose: jeff_wince
    JEFF: Ope, it's league night. They've got every lane till ten.
    JEFF: You're welcome to watch. Somebody always throws a two-forty.
    -> END
- bankroll < lane_cost:
    # pose: jeff_wince
    JEFF: Ope, it's ${lane_cost} for the first game, and you're a little short.
    -> END
- items ? bowling_shoes:
    JEFF: It's two dollars a game. You've got your own shoes, so that's it.
- else:
    JEFF: It's two dollars a game and two for rental shoes. That's ${lane_cost} to start.
}
+ [Sounds good.]
    ~ took_lane = true
    JEFF: Head on out. I'll show you your lane.
+ [Actually, never mind. #back]
    JEFF: No problem. I'm right here.
- -> END

=== lane_cost_kristi ===
# plate: lanes_counter
# pose: kristi_neutral
{
- team_waiting:
    KRISTI: Chuy's team is on four. They're waiting.
- league_has_lanes:
    # pose: kristi_flat
    KRISTI: The league has every lane till ten. You can watch.
    -> END
- bankroll < lane_cost:
    # pose: kristi_flat
    KRISTI: It's ${lane_cost} to start. You're short.
    -> END
- items ? bowling_shoes:
    KRISTI: It's two a game. You've got your own shoes.
- else:
    KRISTI: It's two a game and two for shoes. That's ${lane_cost} to start.
}
+ [Sounds good.]
    ~ took_lane = true
    KRISTI: Follow me.
+ [Actually, never mind. #back]
    KRISTI: Okay.
- -> END


// Out on the lanes, the clerk shows you your lane; then the game starts (Mike, 2026-12-02).
=== your_lane_jeff ===
# plate: lanes_lanes
# pose: jeff_neutral
JEFF: Here you go. You're on lane {desk_lane}.
{first_frame_with_juan:
    # pose: jeff_story
    JEFF: First time bowling here? Hang on. Juan!
    JEFF: You know Juan. He'll walk you through your first shot.
    -> juan_meets_you ->
    -> END
}
{desk_lane == 6:
    # pose: jeff_story
    JEFF: Six plays a little funny. The league guys know it. You'll figure it out.
}
JEFF: Holler if the pinsetter acts up.
-> END

=== your_lane_kristi ===
# plate: lanes_lanes
# pose: kristi_neutral
KRISTI: You're on lane {desk_lane}. Have fun.
{first_frame_with_juan:
    KRISTI: Is this your first time? Juan! Come here a second.
    KRISTI: Juan'll walk you through your first shot.
    -> juan_meets_you ->
    -> END
}
{desk_lane == 6:
    KRISTI: Six plays funny. Ask Juan.
}
-> END


// Juan, fetched by the clerk to walk a first-timer through a shot.
=== juan_meets_you ===
# pose: juan_pointing
JUAN: Yeah, I know this one. Come on, I'll show you.
->->


// Up from a machine by the counter: a break point.
=== lanes_machine_get_up ===
# plate: lanes_counter
{
- broke: There's nothing left to feed the machine.
- sitting_net >= 50: The machine rattles out a long payout. Somebody on lane two looks over.
- sitting_net > 0: You're a little ahead. The machine plays a bowling-alley jingle about it.
- else: {~Pins crash somewhere behind you.|The machine plays its jingle to nobody.|The ball return rumbles. Somebody's still bowling.}
}
-> END


// Juan, out on the lanes: you call him over ("Find and talk to Juan"); he comes over on his own
// only with the Starflare, after the wedding (Mike, 2026-12-17). Nicer than he was
// written (Mike, 2026-12-02): polite and helpful with anyone, but league bowlers get more of
// him: the oil, the gossip, the late game. Sub for his league, or take his regulars' money,
// and he warms up (bowling spec). Tuesday is day % 7 == 2.
=== juan_comes_over ===
# plate: {lanes_view}
Juan comes up from the far lanes, wiping his hands.
{wedding_over && not juan_told_flare:
    -> juan_flare ->
}
{stood_up_juan(): -> juan_stood_up ->}
{stood_up_league(): -> league_stood_up ->}
{
- juan_standing() >= 6: -> easy
- juan_standing() >= 2: -> warmer
}
// A casual: friendly enough, short, and the advice stays general.
# pose: juan_flat
{
- raining():
    JUAN: {~Wet shoes stay off my approaches.|Rain fills the lanes on a weeknight. Grab one while you can.}
    JUAN: Wet soles stick when they should slide. Dry bowling shoes, or you go face first.
- snowing():
    JUAN: {~Salt on your shoes eats my approaches. Knock it off first.|On snow nights the league still shows up. Nobody else does.}
    JUAN: The rentals sit by the heater, at least, so the shoes are warm.
- sweltering():
    JUAN: {~Heat's bad for the oil. The lanes play different today.|AC's for the lanes. You're welcome to stand in it.}
    JUAN: The ball's going to hook early. Don't fight it.
- not bowled_at_lanes:
    JUAN: You're Kasia's friend. You brought the coupons.
    JUAN: Is this your first time on my lanes? Get a lane at the desk.
    JUAN: I'll walk you through your first shot.
- else:
    {shuffle:
    - JUAN: The pinsetter on four's jamming again. Take another lane.
      JUAN: If one eats your ball, holler. I'll fish it out.
    - JUAN: It's a slow night. Pick any lane but six.
      JUAN: Six plays funny. The league guys know it, but it takes a while.
    - JUAN: You're back again. Good. Keep throwing.
      JUAN: Stick around long enough and the league starts to notice.
    - JUAN: Tuesday nights the lanes belong to the league. Seven to ten.
      JUAN: Come watch sometime. That's real bowling.
    }
}
-> talk

// Somebody the league's talking about: he's heard, and he gives you the lane.
= warmer
# pose: juan_neutral
{sub_nights > 0:
    JUAN: Chuy says you filled in.
    JUAN: He says you didn't embarrass him. From Chuy, that's a lot.
- else:
    JUAN: Heard you've been taking the league's money.
    JUAN: Fair and square, they tell me. Keep it that way.
}
JUAN: Lane six is running dry {tonight()}. Move left two boards.
-> talk

// League, near enough: easy, the way he is with his regulars.
= easy
# pose: juan_neutral
{
- day % 7 == 2 && hour < 19:
    JUAN: There's my sub. League starts at seven.
    JUAN: Chuy's been asking if you're coming.
- raining():
    JUAN: Rain didn't keep you home. Good.
    JUAN: Wipe those shoes anyway. You know the rule.
- else:
    JUAN: {~Hey. Good to see you.|There you are. The lanes are quiet, so take your pick.|The pinsetter on four's fixed. It took me all morning.}
}
JUAN: Lane six is running dry {tonight()}. Move left two boards.
JUAN: And the late game's out back after the last frame.
-> talk

= talk
-> juan_questions(false)


// What you can ask Juan (Mike, 2026-12-02): the controls (a menu of their own, so it carries
// the arrow), scoring, how the lanes are playing; on the lanes, the steel door too. Ask as
// much as you like. Lines proposed (Claude).
=== juan_questions(on_lane) ===
+ [I need help understanding the controls ►]
    -> juan_controls(on_lane)
+ [How does scoring work?]
    # pose: juan_neutral
    JUAN: A game's ten frames, with two balls a frame to knock down all ten pins.
    JUAN: All ten on the first ball's a strike. That's ten, plus your next two balls.
    JUAN: All ten with both balls is a spare. That's ten, plus your next ball.
    JUAN: Get a strike or spare in the tenth for extra balls to finish it.
    # pose: juan_shrug
    JUAN: Twelve strikes in a row is three hundred. I've seen it twice.
    -> juan_questions(on_lane)
+ [How are the lanes playing?]
    {juan_standing() >= 2:
        # pose: juan_pointing
        JUAN: I oil at five. By nine the outside's broken down.
        JUAN: Start straight up the second arrow. Move in as it breaks.
        # pose: juan_shrug
        JUAN: Or don't. Chuy never listens either.
    - else:
        # pose: juan_shrug
        JUAN: They're playing the same as always. Find your mark and stick to it.
        JUAN: Bowl a few nights and you'll feel the lanes change.
    }
    -> juan_questions(on_lane)
// His lane shift (THE LANE SHIFT, below): never on the coupons night, when he's only just met you.
+ {not on_lane && day > coupons_day} [Ask if he needs a hand.]
    # pose: juan_neutral
    ~ asked_lane_shift = true
    JUAN: I could use one on Tuesday, Friday and Saturday afternoons.
    JUAN: You'd spray shoes, take out trash and wipe down. It's ${lane_shift_pay}, cash, for four hours.
    JUAN: Find me on the lanes between noon and two. After that I've managed.
    -> juan_questions(on_lane)
+ {not on_lane && juan_standing() < 6} [Nod at the steel door out back.]
    # pose: juan_shrug
    JUAN: Couldn't tell you.
    -> juan_questions(on_lane)
+ [Thanks, Juan. #back]
    # pose: juan_neutral
    {
    - on_lane: JUAN: Go on. Your lane's waiting.
    - juan_standing() >= 2: JUAN: Bowl good.
    - else: JUAN: Have a good one. Holler if you need me.
    }
    -> END

// The controls, a step of the throw each; "Got it." goes back to the other questions.
=== juan_controls(on_lane) ===
+ [Where should I stand?]
    # pose: juan_pointing
    JUAN: Drag the ball along the foul line. Where you let go is where you start.
    JUAN: The middle dot's the twentieth board. Start on your hand's side of it.
    JUAN: The seventh board's a fine start. The little arrows move you one board.
    -> juan_controls(on_lane)
+ [How do I aim?]
    # pose: juan_pointing
    JUAN: See the arrows painted on the lane? Aim at those, not the pins.
    JUAN: The gold arrow swings across them. Tap when it's on your mark.
    JUAN: The second arrow's a good start. If you miss left, move left.
    -> juan_controls(on_lane)
+ [What does the hook do?]
    # pose: juan_neutral
    JUAN: The dial's your spin. Straight up means nothing on it, and the ball rolls straight.
    JUAN: Lean it toward your hand's side and the ball curls back to the pocket.
    JUAN: Oil keeps it skidding. Where the oil quits, it grabs and turns.
    -> juan_controls(on_lane)
+ [How fast should I throw it?]
    # pose: juan_neutral
    JUAN: The bar fills and drains. Tap where you want it.
    JUAN: Sixteen's about right. A faster ball skids longer and hooks less.
    JUAN: A slower one grabs early. Too slow and it hooks right past the pocket.
    -> juan_controls(on_lane)
+ [Got it. #back]
    -> juan_questions(on_lane)


// THE LANE SHIFT: Juan's afternoon job, $50 (Mike, 2026-10-24), on the days he's short. The first is
// a short event, and so is every third one after while his pool lasts; the rest pay out in a panel.
// Lines drafted (Claude, 2026-12-18).
=== lane_shift ===
~ lane_shift_day = day
# plate: lanes_lanes
# pose: juan_neutral
{lane_shifts_worked == 0:
    JUAN: You want to work? Good. Shoes get sprayed, trash goes out.
    JUAN: Wipe down the ball returns, and keep the pop off my approaches.
- else:
    JUAN: {~You're on. Shoes first, then the trash.|Good, you're here. The ball returns are filthy.|Grab a rag. We're full till four.}
}
{tired:
    # pose: juan_flat
    JUAN: You look beat. Stay away from the pinsetters today.
}
{
- lane_shifts_worked == 0: -> fees
- lane_shifts_worked == 3: -> party
- lane_shifts_worked == 6: -> faller
}
# pose: none
{shuffle:
- Forty pairs of shoes, one can of spray. You learn who wears a thirteen.
- Somebody's kid bowls between his own legs and gets a spare.
- Juan's boots stick out from under the pinsetter on four all afternoon.
- A birthday party, then a quiet hour, then the smell of fryer oil.
}
-> paid(0)

// The first shift: a league regular short on his fees.
= fees
# pose: none
A man in a league shirt counts his fees out on the counter, twice.
BOWLER: I'm ten short this week. Juan doesn't have to hear about it, does he?
+ [Put in the ten yourself. (-$10)]
    ~ lean("generous")
    ~ lean("soft")
    BOWLER: I'll get you back. Ask anybody, I always do.
    # pose: juan_neutral
    JUAN: The fees came out even. They never come out even.
    # pose: juan_shrug
    JUAN: I'm not asking. Here, less your ten.
    -> paid(10)
+ [Tell Juan he's short.]
    ~ lean("straight")
    ~ lean("ruthless")
    # pose: juan_neutral
    JUAN: He's short whenever he's between jobs. I carry him till he's working again.
    JUAN: Thanks for telling me. Don't tell him I said so.
    -> paid(0)

// A birthday party running over, with a bowler waiting on the lane.
= party
# pose: none
Lane nine's birthday party is out of time. The cake hasn't been cut.
A league bowler stands behind them with his bag, looking at the clock.
+ [Give the kids one more game.]
    ~ lean("generous")
    ~ lean("flaky")
    # pose: juan_flat
    JUAN: That lane was his at three. He's practiced at three for twenty years.
    # pose: juan_neutral
    JUAN: I found him another one. Next time, you find it.
+ [Turn the lane over on time.]
    ~ lean("reliable")
    ~ lean("ruthless")
    They eat the cake standing up by the shoe counter.
    # pose: juan_neutral
    JUAN: The lanes ran on time. I gave the kid a pin to take home.
- -> paid(0)

// A bowler who sat down on the approach and says he fell.
= faller
# pose: none
A man's losing on lane twelve. He sits down on the approach, holding his ankle.
MAN: This floor's wet. You saw me go down. I want my money back.
+ [Say you saw him sit down.]
    ~ lean("straight")
    ~ lean("ruthless")
    He gets up. The ankle seems fine.
    # pose: juan_neutral
    JUAN: That's Earl. He falls down whenever he's behind.
+ [Give him his money back.]
    ~ lean("soft")
    ~ lean("crooked")
    He limps as far as the door.
    # pose: juan_shrug
    JUAN: That was Earl. He falls down whenever he's behind.
    JUAN: Now he'll do it every week.
- -> paid(0)

= paid(less)
~ work(lane_shift_pay - less, shift_hours)
~ lane_shifts_worked += 1
# pose: juan_neutral
JUAN: {~That's the afternoon. Here's your money.|Good. The place looks like somebody works here. This is yours.|That'll do it. Here's your pay.}
-> END


// You said you'd come, by text or to his face, and didn't: he says so once (Mike, 2026-12-18).
// Lines drafted (Claude, 2026-12-18).
=== juan_stood_up ===
~ juan_game_day = 0
~ juan_no_shows += 1
~ lean("flaky")
# pose: juan_flat
JUAN: You said eight o'clock. I held a lane for you till nine.
# pose: juan_shrug
JUAN: If you can't make it, say so. I won't mind.
->->

=== league_stood_up ===
~ sub_tonight_day = -1
~ juan_no_shows += 1
~ lean("flaky")
# pose: juan_flat
JUAN: Chuy's team bowled one short. You told them you'd be there.
JUAN: Next time, tell them early. They can find somebody.
->->


// The game Juan texted you about (Mike, 2026-12-18): you turned up, and you're on his lane, for
// nothing. Lines drafted (Claude, 2026-12-18).
=== juan_game ===
~ juan_game_day = 0
# plate: {lanes_view}
# pose: juan_neutral
JUAN: You made it. Forget the counter, this one's on me.
{juan_standing() >= 6:
    JUAN: Chuy wanted in. I told him it's my night off.
- else:
    JUAN: I fix these lanes all week. Once in a while I like to use one.
}
# pose: juan_pointing
JUAN: You're up first. Go easy on my pins.
-> END


// After Kasia's wedding: Juan tells you about the Starflare across the river (A1.6), now that
// you're free to go. Kasia never would; she wants you at her own tables.
=== juan_flare ===
~ juan_told_flare = true
# pose: juan_neutral
{worked_wedding:
    JUAN: You worked that wedding at Kasia's. Word gets around the lanes.
}
JUAN: If you want real tables, there's the Starflare, across the river.
# pose: juan_shrug
JUAN: Look for the little rocket. It's been lit since before I was clearing pins.
->->


// THE BACK LOT. Out the steel door: the chalk circle under the lean-to, the bulb, the brick
// wall the dice go off. Juan runs the game from the edge and doesn't bet. Outside the
// alley he says "dice"; inside, it's "the late game".

// Stepping out while the late game's on (midnight to about 4 a.m.).
=== back_lot ===
# plate: lanes_backlot
{saw_late_game: -> again}
~ saw_late_game = true
A bare bulb over the steel door. Chalk on the concrete.
Three people around the circle. Dice crack off the brick.
# pose: juan_back_lot
JUAN: This is the late game. Bets run a dollar to twenty.
JUAN: I run it. I don't bet it.
-> END
= again
# pose: juan_back_lot
JUAN: {~The circle's open.|It's a dollar to twenty, same as always.|The bulb's on, so the game's on.|Mind the grate.}
-> END


// Stepping out any other time: the empty lot.
=== back_lot_empty ===
# plate: lanes_backlot
{~The chalk circle, and nobody in it.|Just the bulb, the dumpster and the chalk.|Nobody out here till after the last frame.}
-> END


// Your first time in the circle: Juan's practice roll, over the table. Set dice: 6, 6, 10, 7.
// His money, pretend; nothing counts and the clock doesn't move (Mike, 2026-11-20).
// Each "# point:" waits for you to press that control (CrapsControls).
=== back_lot_practice ===
# pose: juan_back_lot
JUAN: First roll's practice. It's my money, so nothing you win or lose counts.
JUAN: Whoever's holding the dice is the shooter.
JUAN: Betting right means you're with the shooter. Betting wrong means you're against.
JUAN: If you want to shoot, you have to bet right. Put a dollar on right. # point: right_up
JUAN: Your first throw is called the come-out.
JUAN: Roll a seven or eleven on it, and your right bet wins straight off.
JUAN: Roll two, three or twelve, and that's craps. Your right bet loses.
JUAN: Roll anything else, and that number's your point.
JUAN: Then you have to roll your point again before you roll a seven.
JUAN: Throw it off the wall. Both dice have to hit the brick. # point: throw
JUAN: That's a six, so six is your point.
JUAN: Roll another six before a seven, and your bet wins.
JUAN: Once there's a point, you can bet on the point itself.
JUAN: It pays fair odds. Six comes up a lot, so it pays six for five.
JUAN: Four and ten are hard to roll. Those pay two for one.
JUAN: Put a bet for the six. Bets on the six go in fives. # point: for_up
JUAN: You can bet against the point too. Then the odds run the other way.
JUAN: Now you need that six again, before any seven. Go on. # point: throw
JUAN: That's six again. You made your point.
JUAN: So your right bet and your point bet both pay.
JUAN: Here's my end. For every ten dollars a bet wins, I take one.
JUAN: If a bet wins less than ten, I take nothing.
JUAN: That's the parts money. It keeps the pinsetters going.
JUAN: You made your point, so the dice stay with you. Bet right again. # point: right_up
JUAN: This is a new come-out, same as before. # point: throw
JUAN: That's a ten, so ten's your new point.
JUAN: Ten's a hard one. There are only three ways to roll it.
JUAN: You need another ten before a seven. Go on and throw. # point: throw
JUAN: That's a seven out. Your right bet loses, and you give up the dice.
JUAN: The dice go around the circle. Next one over shoots now.
JUAN: You can still bet on their roll, right or wrong, or sit it out.
JUAN: Put your bets down, then call the throw. Nobody throws till you call it.
JUAN: You can leave the game any time nothing of yours is riding.
JUAN: That was practice. Next roll, it's your own money.
~ rolled_with_juan = true
-> END


// Getting up from the circle: a break point. After four, Juan's picking up.
=== back_lot_get_up ===
# plate: lanes_backlot
# pose: juan_back_lot
{
- hour >= 4: JUAN: That's four. I'm picking up the chalk.
- broke: JUAN: The circle's for cash. Come back with some.
- sitting_net >= 50: JUAN: You're walking off ahead. Don't tell the league.
- else: JUAN: {~Night.|Mind the grate going in.|The circle will be here tomorrow.}
}
-> END


// THE LANES. Bowling on Juan's lanes: open bowling for the lane fee, a regular's challenge
// between games, and a short team's sub on a Tuesday. The lane plays the game; these are the
// lines around it.

// Your first game ever (Mike, 2026-12-02): the clerk's fetched Juan, and he walks you through a
// shot over the lane. His board, his numbers; the house ball, nothing counting, no clock; then
// your game. Each "# point:" waits for that control (BowlingControls).
=== juan_first_frame ===
# pose: juan_flat
JUAN: This first one's with me, on the house ball. Nothing counts.
JUAN: The ball's on the seventh board, and the second arrow's your mark.
JUAN: The arrow's swinging. Tap anywhere to stop it. # point: aim
JUAN: Put nothing on it this time. Stop the needle straight up. # point: hook
JUAN: Sixteen miles an hour is about right. Let it go. # point: speed
JUAN: See that? A straight ball finds the head pin and leaves you two corners.
JUAN: Now put something on it. Move six boards left, same arrow. # point: aim
JUAN: Put seventy on the hook, so it curls back to the pocket. # point: hook
JUAN: Throw it at the same speed. # point: speed
JUAN: That's the lane doing the work.
JUAN: You just have to find where it starts.
JUAN: It's your game now. If you've got a question, come find me.
-> END


// "Ask Juan for advice" mid-game (Mike, 2026-12-02): the game waits while you step off the lane
// and ask him. Back to the lane after.
=== juan_advice ===
# plate: {lanes_view}
You step off the approach. Juan's by the ball returns.
# pose: juan_neutral
JUAN: {~What do you need?|Yeah? Ask away.|Are you stuck on something?}
-> juan_questions(true)


// Getting up from the lane, any night but a sub night: a break point.
=== bowl_get_up ===
# plate: {lanes_view}
{
- walked_out_on != "": {walked_out_on} takes your ${walked_out_stake} without a word. Then bowls your frames for practice.
- games_bowled == 0: Shoes back on the counter. Not the ball return.
- challenges_won_tonight >= 2: The league's money is in your pocket. Somebody's going to mention it.
- challenges_won_tonight == 1: A league bowler counts out bills onto the seat beside you.
- best_game >= 200: You rolled two hundred on a house shot. The pinsetter clanks like it noticed.
- broke: You don't have enough left for another game.
- else: {~Pins reset somewhere down the line.|The ball return rumbles. Somebody's still bowling.|Your arm will feel that tomorrow.}
}
-> END


// A short team, on a Tuesday between 6:30 and 7:30: the lanes ask at a break point, once.
=== league_sub_ask ===
~ sub_asked_day = day
# plate: {lanes_view}
# pose: juan_flat
JUAN: Chuy's team is short one. You've got shoes on.
JUAN: It's three games, and the side pot's five a game.
+ [Bowl for Chuy's team.]
    ~ sub_tonight_day = day
    JUAN: You're on lane four. Don't make him look bad.
+ [Shake your head.]
    # pose: juan_shrug
    JUAN: Suit yourself.
- -> END


// After a sub night: the team's word. Finish all three and Juan hears about it.
=== league_sub_done ===
# plate: {lanes_view}
{
- not sub_finished: CHUY: Leaving us one short. We'll remember that.
- sub_games_won >= 2: CHUY: We won two out of three. You can bowl for us anytime.
- sub_games_won == 1: CHUY: We won one out of three. That's better than bowling short.
- else: CHUY: It was a rough night. Thanks for filling the seat.
}
-> END


// S1: after your first full sub night, Chuy asks for the league's shirts.
=== bowl_shirts ===
~ shirts_asked = true
# plate: {lanes_view}
CHUY: The league's forty dollars short for team shirts.
CHUY: Everybody's kicking in what they can.
* {bankroll >= 40} [Hand Chuy forty dollars.]
    ~ spend(40)
    ~ chipped_in_shirts = true
    CHUY: There it is. We'll get you one in your size.
* [Keep your money.]
    CHUY: No harm done. Somebody'll cover it.
- -> END
