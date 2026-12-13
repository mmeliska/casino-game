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
// What you've bought at the counter, until Pockets: the ball's id, and whether you own shoes.
VAR owns_ball = ""
VAR owns_shoes = false
// The sub ask: the day it came, and the day you said yes (the lanes read it to seat you).
VAR sub_asked_day = -1
VAR sub_tonight_day = -1
// The day you brought the coupons: Chuy's team doesn't ask you that night (Mike, 2026-12-03).
VAR coupons_day = -1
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
// Juan's told you his name: the first time he comes over, watching or mid-game (Mike, 2026-12-02).
VAR juan_introduced = false
// Your first game ever: the clerk fetches Juan to walk you through a shot (Mike, 2026-12-02).
VAR first_frame_with_juan = false

=== function juan_standing() ===
~ return 2 * sub_nights + challenges_won


// Kasia's box of coupons: how you meet Juan, and how you hear about the Starflare.
// The clerk at the desk has sent you out to him (Mike, 2026-12-03), so he's on the lanes.
=== coupons ===
~ met += juan
~ carrying_coupons = false
~ coupons_day = day
# plate: lanes_lanes_night
Pins crash at the far end. Nobody cheers.
A man in a work shirt is wiping down the ball returns.
# pose: juan_flat
JUAN: That box from Kasia's?
* [Hand him Kasia's box.]
    JUAN: Coupons. Good. The league drinks better on her dime.
* [Say Kasia sent you.]
    JUAN: Then that's my box. I'll take it.
- JUAN: Tell her thanks. Tell her Tuesday.
* [Ask where a person plays cards around here.]
    JUAN: Kasia's got machines. You've seen those.
* [Watch the bowler on lane six.]
    JUAN: League guy. Practising. Don't stand behind him.
- JUAN: You want real tables, there's the Starflare. Across the river. # pose: juan_shrug
JUAN: The little rocket. Been lit since before I was clearing pins.
# pose: juan_flat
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
    JEFF: Lanes are past the machines. Rentals are two dollars, shoes behind me.
    JEFF: Bowled here thirty years. Then the knee went. Now I hand out shoes.
    -> ask
}
{
- raining():
    # pose: jeff_wince
    JEFF: Ope. Wipe your feet. Juan has a fit about the approaches.
- snowing():
    # pose: jeff_wince
    JEFF: Ope, stamp that snow off. Salt eats the approaches.
- owns_shoes:
    # pose: jeff_neutral
    JEFF: Your own shoes! Now you're a bowler.
- else:
    # pose: jeff_story
    JEFF: {~There you are. Lane four's running nice.|Back again! Chuy's average went up two pins.|Hi there. You know where the shoes are.|Ope, nearly missed you. Lanes are open.}
}
-> ask
= ask
{carrying_coupons:
    # pose: jeff_story
    JEFF: Ope, is that Kasia's box? Juan's been waiting on that.
    JEFF: He's out on the lanes, wiping down the ball returns.
    # pose: jeff_neutral
    JEFF: Need anything after, come on back to the counter.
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
    JEFF: That's midnight, friend. Lights are going off.
- else:
    # pose: none
    The lane lights click off, pair by pair, from the far end.
    # pose: jeff_wince
    JEFF: Ope, sorry. That's midnight. We're closing up.
    # pose: jeff_story
    JEFF: Doors open at nine. Every day, rain or shine.
}
-> END

=== lanes_closes_kristi ===
# plate: lanes_lanes
{lanes_closes_jeff + lanes_closes_kristi > 1:
    # pose: kristi_flat
    KRISTI: Midnight. {owns_shoes:Lights are going off.|Shoes on the counter.}
- else:
    # pose: none
    The lane lights click off, pair by pair, from the far end.
    # pose: kristi_flat
    KRISTI: Midnight. We're closed.
    # pose: kristi_neutral
    KRISTI: Nine to midnight, every day.{not owns_shoes: Shoes on the counter on your way out.}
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
- owns_shoes:
    # pose: kristi_neutral
    KRISTI: Own shoes. Good. One less pair to spray.
- bowled_at_lanes:
    # pose: kristi_sizing
    KRISTI: Same size as last time? I've got them.
- else:
    # pose: kristi_neutral
    KRISTI: {~Hi again. Lanes are open.|Juan's on the lanes. He'll find you.|Shoes are right here when you want them.}
}
-> ask
= ask
{carrying_coupons:
    # pose: kristi_neutral
    KRISTI: Kasia's coupons? Juan's on the lanes. Take them out to him.
    KRISTI: Need anything after, come back to the counter.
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
JEFF: Between games, a league guy might challenge you. For money.
JEFF: Chuy does it to everybody. Carries a one-eighty-five, so watch yourself.
JEFF: Tuesdays, seven to ten, the league has every lane. You watch.
JEFF: Unless a team comes up short. Then anybody with shoes on can sub.
-> END

=== desk_bowling_kristi ===
# plate: lanes_counter
# pose: kristi_neutral
KRISTI: Two dollars a game. Two for shoes, unless you've got your own.
KRISTI: League guys might challenge you between games. For cash.
KRISTI: Tuesdays, seven to ten, it's league. You watch.
KRISTI: Unless a team's short. Then they'll grab anybody.
-> END

// The licensed machines by the counter: 8/5 poker and the Ten Pin slot (Mike, 2026-12-02).
=== desk_games_jeff ===
# plate: lanes_counter
# pose: jeff_story
JEFF: Two machines, right there by the wall. State license and everything.
JEFF: Poker pays eight on a full house, five on a flush. It's on the glass.
JEFF: The Ten Pin's got strikes and spares on the reels.
# pose: jeff_neutral
JEFF: Three strikes across, that's the big one. Never seen it myself.
-> END

=== desk_games_kristi ===
# plate: lanes_counter
# pose: kristi_neutral
KRISTI: Poker machine and a slot. Both licensed.
KRISTI: Poker's eight-five. The slot pays big on three strikes.
# pose: kristi_flat
KRISTI: Don't ask me how to win.
-> END

// The lanes' gossip: small and local, a different story each time.
=== desk_gossip_jeff ===
# plate: lanes_counter
# pose: jeff_story
{shuffle:
- JEFF: Fella rolled a 290 here in '94. Left the ten pin standing.
  JEFF: Still comes in Thursdays. Still talks about that ten pin.
- JEFF: Lane two's team got matching shirts. Then the sponsor folded.
  JEFF: So they bowl for a muffler shop that isn't there anymore.
- JEFF: Couple met on lane five. Thirty years married now.
  JEFF: They still bowl Sundays. She still beats him.
- JEFF: Chuy's average went up two pins. He says it's the new ball.
  JEFF: It's not the ball. Rolls the same as the old one.
- JEFF: Juan rebuilt the pinsetter on four with parts off a boat trailer.
  # pose: jeff_wince
  JEFF: Ope. Don't repeat that. It runs fine.
}
-> END

=== desk_gossip_kristi ===
# plate: lanes_counter
# pose: kristi_neutral
{shuffle:
- KRISTI: Lane three's lights flicker. League guys say it's a ghost.
  KRISTI: It's the wiring.
- KRISTI: Somebody left a sixteen-pound ball in the return. A month ago.
  KRISTI: Nobody's claimed it. It's the house ball now.
- KRISTI: League guy tried to sneak in his own beer Tuesday.
  KRISTI: Juan made him bowl a whole game holding a pop.
- KRISTI: I'm studying for my real estate license. Slow nights, mostly.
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
- sub_tonight_day == day:
    JEFF: Chuy's team is waiting on you. Lane four.
- league_has_lanes:
    # pose: jeff_wince
    JEFF: Ope, it's league night. They've got every lane till ten.
    JEFF: You're welcome to watch. Somebody always throws a two-forty.
    -> END
- bankroll < lane_cost:
    # pose: jeff_wince
    JEFF: Ope. It's ${lane_cost} for the first game. You're a little short.
    -> END
- owns_shoes:
    JEFF: Two dollars a game. You've got your own shoes, so that's it.
- else:
    JEFF: Two dollars a game, and two for rental shoes. ${lane_cost} to start.
}
+ [Sounds good.]
    ~ took_lane = true
    JEFF: Head on out. I'll show you your lane.
+ [Actually, never mind.]
    JEFF: No problem. I'm right here.
- -> END

=== lane_cost_kristi ===
# plate: lanes_counter
# pose: kristi_neutral
{
- sub_tonight_day == day:
    KRISTI: Chuy's team is on four. They're waiting.
- league_has_lanes:
    # pose: kristi_flat
    KRISTI: League has every lane till ten. You can watch.
    -> END
- bankroll < lane_cost:
    # pose: kristi_flat
    KRISTI: It's ${lane_cost} to start. You're short.
    -> END
- owns_shoes:
    KRISTI: Two a game. You've got shoes.
- else:
    KRISTI: Two a game, two for shoes. ${lane_cost} to start.
}
+ [Sounds good.]
    ~ took_lane = true
    KRISTI: Follow me.
+ [Actually, never mind.]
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
    {juan_introduced:
        JEFF: You know Juan. He'll walk you through your first shot.
    - else:
        JEFF: This is Juan. He owns the place.
        JEFF: He'll walk you through your first shot. Best teacher on the lanes.
    }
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
KRISTI: Lane {desk_lane}. Have fun.
{first_frame_with_juan:
    KRISTI: First time? Juan! Come here a second.
    {juan_introduced:
        KRISTI: Juan'll walk you through your first shot.
    - else:
        KRISTI: This is Juan. He owns the place. He'll walk you through your first shot.
    }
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
{juan_introduced:
    JUAN: Yeah, I know this one. Come on, I'll show you.
- else:
    ~ juan_introduced = true
    JUAN: We met over Kasia's coupons. Good to see you back.
    JUAN: Come on. I'll show you how it works.
}
->->


// Up from a machine by the counter: a break point.
=== lanes_machine_get_up ===
# plate: lanes_counter
{
- broke: Nothing left to feed the machine.
- sitting_net >= 50: The machine rattles out a long payout. Somebody on lane two looks over.
- sitting_net > 0: A little ahead. The machine plays a bowling-alley jingle about it.
- else: {~Pins crash somewhere behind you.|The machine plays its jingle to nobody.|The ball return rumbles. Somebody's still bowling.}
}
-> END


// Out on the lanes, once a visit, Juan comes over (Mike, 2026-12-02). Nicer than he was
// written (Mike, 2026-12-02): polite and helpful with anyone, but league bowlers get more of
// him: the oil, the gossip, the late game. Sub for his league, or take his regulars' money,
// and he warms up (bowling spec). Tuesday is day % 7 == 2.
=== juan_comes_over ===
# plate: lanes_lanes_night
Juan comes up from the far lanes, wiping his hands.
{not juan_introduced:
    -> juan_intro ->
}
{
- juan_standing() >= 6: -> easy
- juan_standing() >= 2: -> warmer
}
// A casual: friendly enough, short, and the advice stays general.
# pose: juan_flat
{
- raining():
    JUAN: {~Wet shoes on my approaches. Wipe them on the mat first.|Rain fills the lanes on a weeknight. Grab one while you can.}
    JUAN: Wet soles slide. I've seen grown men land on their backs.
- snowing():
    JUAN: {~Salt on your shoes eats my approaches. Knock it off first.|Snow nights, the league still shows. Nobody else.}
    JUAN: Rentals sit by the heater, at least. Warm shoes.
- sweltering():
    JUAN: {~Heat's bad for the oil. Lanes play different today.|AC's for the lanes. You're welcome to stand in it.}
    JUAN: Ball's going to hook early. Don't fight it.
- not bowled_at_lanes:
    JUAN: Kasia's friend. You brought the coupons.
    JUAN: First time on my lanes? Get a lane at the desk.
    JUAN: I'll walk you through your first shot.
- else:
    {shuffle:
    - JUAN: Pinsetter on four's jamming again. Take another lane.
      JUAN: If one eats your ball, holler. I'll fish it out.
    - JUAN: Slow night. Pick any lane but six.
      JUAN: Six plays funny. The league guys know it. Takes a while.
    - JUAN: You again. Good. Keep throwing.
      JUAN: Stick around long enough, the league starts to notice.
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
    JUAN: Says you didn't embarrass him. From Chuy, that's a lot.
- else:
    JUAN: Heard you've been taking the league's money.
    JUAN: Fair and square, they tell me. Keep it that way.
}
JUAN: Lane six is running dry tonight. Move left two boards.
-> talk

// League, near enough: easy, the way he is with his regulars.
= easy
# pose: juan_neutral
{
- day % 7 == 2 && hour < 19:
    JUAN: There's my sub. League's at seven.
    JUAN: Chuy's been asking if you're coming.
- raining():
    JUAN: Rain didn't keep you home. Good.
    JUAN: Wipe those shoes anyway. You know the rule.
- else:
    JUAN: {~Hey. Good to see you.|There you are. Lanes are quiet. Take your pick.|Pinsetter on four's fixed. Took me all morning.}
}
JUAN: Lane six is running dry tonight. Move left two boards.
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
    JUAN: Ten frames. Two balls a frame to knock down all ten pins.
    JUAN: All ten on the first ball's a strike. Ten, plus your next two balls.
    JUAN: All ten with both balls is a spare. Ten, plus your next ball.
    JUAN: Strike or spare in the tenth, you get the extra balls to finish it.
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
        JUAN: Same as always. Find your mark and stick to it.
        JUAN: Bowl a few nights, you'll feel the lanes change.
    }
    -> juan_questions(on_lane)
+ {not on_lane && juan_standing() < 6} [Nod at the steel door out back.]
    # pose: juan_shrug
    JUAN: Couldn't tell you.
    -> juan_questions(on_lane)
+ [Thanks, Juan.]
    # pose: juan_neutral
    {
    - on_lane: JUAN: Go on. Your lane's waiting.
    - juan_standing() >= 2: JUAN: Bowl good.
    - else: JUAN: Anytime.
    }
    -> END

// The controls, a step of the throw each; "Got it." goes back to the other questions.
=== juan_controls(on_lane) ===
+ [Where should I stand?]
    # pose: juan_pointing
    JUAN: Drag the ball along the foul line. Where you let go is where you start.
    JUAN: The middle dot's the twentieth board. Start on your hand's side of it.
    JUAN: Seventh board's a fine start. The little arrows move you one board.
    -> juan_controls(on_lane)
+ [How do I aim?]
    # pose: juan_pointing
    JUAN: See the arrows painted on the lane? Aim at those, not the pins.
    JUAN: The gold arrow swings across them. Tap when it's on your mark.
    JUAN: Second arrow's a good start. Miss left, move left.
    -> juan_controls(on_lane)
+ [What does the hook do?]
    # pose: juan_neutral
    JUAN: The dial's your spin. Straight up, nothing on it. The ball rolls straight.
    JUAN: Lean it toward your hand's side and the ball curls back to the pocket.
    JUAN: Oil keeps it skidding. Where the oil quits, it grabs and turns.
    -> juan_controls(on_lane)
+ [How fast should I throw it?]
    # pose: juan_neutral
    JUAN: The bar fills and drains. Tap where you want it.
    JUAN: Sixteen's about right. Faster skids longer and hooks less.
    JUAN: Slower grabs early. Too slow and it hooks right past the pocket.
    -> juan_controls(on_lane)
+ [Got it.]
    -> juan_questions(on_lane)


// The first time Juan comes over, he gives you his name: the coupons night was business.
=== juan_intro ===
~ juan_introduced = true
# pose: juan_neutral
JUAN: We never did names. I'm Juan. This is my place.
JUAN: Glad you came back.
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
JUAN: Late game. A dollar to twenty a bet.
JUAN: I run it. I don't bet it.
-> END
= again
# pose: juan_back_lot
JUAN: {~Circle's open.|Dollar to twenty. Same as always.|Bulb's on. Game's on.|Mind the grate.}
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
JUAN: You want to shoot, you have to bet right. Put a dollar on right. # point: right_up
JUAN: Your first throw is called the come-out.
JUAN: Roll a seven or eleven on it, and your right bet wins straight off.
JUAN: Roll two, three or twelve, that's craps. Your right bet loses.
JUAN: Roll anything else, and that number's your point.
JUAN: Then you have to roll your point again before you roll a seven.
JUAN: Throw it off the wall. Both dice have to hit the brick. # point: throw
JUAN: Six. So six is your point. Another six before a seven, and your bet wins.
JUAN: Once there's a point, you can bet on the point itself.
JUAN: It pays fair odds. Six comes up a lot, so it pays six for five.
JUAN: Four and ten are hard to roll. Those pay two for one.
JUAN: Put a bet for the six. Bets on the six go in fives. # point: for_up
JUAN: You can bet against the point too. Then the odds run the other way.
JUAN: Now you need that six again, before any seven. Go on. # point: throw
JUAN: Six. You made your point, so your right bet and your point bet both pay.
JUAN: Here's my end. For every ten dollars a bet wins, I take one.
JUAN: Win less than ten, I take nothing.
JUAN: That's the parts money. It keeps the pinsetters going.
JUAN: You made your point, so the dice stay with you. Bet right again. # point: right_up
JUAN: New come-out. Same as before. # point: throw
JUAN: Ten. That's your new point. Ten's a hard one. Only three ways to roll it.
JUAN: You need another ten before a seven. Throw. # point: throw
JUAN: Seven. That's a seven out. Your right bet loses, and you give up the dice.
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
- broke: JUAN: Circle's for cash. Come back with some.
- sitting_net >= 50: JUAN: Walking off ahead. Don't tell the league.
- else: JUAN: {~Night.|Mind the grate going in.|Same circle tomorrow.}
}
-> END


// THE LANES. Bowling on Juan's lanes: open bowling for the lane fee, a regular's challenge
// between games, and a short team's sub on a Tuesday. The lane plays the game; these are the
// lines around it.

// Your first game ever (Mike, 2026-12-02): the clerk's fetched Juan, and he walks you through a
// shot over the lane. His board, his numbers; the house ball, nothing counting, no clock; then
// your game. Each "# point:" waits for that control (BowlingControls).
=== juan_first_frame ===
{not juan_introduced:
    -> juan_intro ->
}
# pose: juan_flat
JUAN: First one's with me. House ball. Nothing counts.
JUAN: Ball's on the seventh board. Second arrow's your mark.
JUAN: Arrow's swinging. Tap anywhere to stop it. # point: aim
JUAN: Nothing on it. Stop the needle straight up. # point: hook
JUAN: Sixteen miles an hour. Let it go. # point: speed
JUAN: See that? Straight ball finds the head pin and leaves you two corners.
JUAN: Now put something on it. Six boards left. Same arrow. # point: aim
JUAN: Seventy on the hook, curling back to the pocket. # point: hook
JUAN: Same speed. # point: speed
JUAN: That's the lane doing the work.
JUAN: You just have to find where it starts.
JUAN: Your game now. Got a question, come find me.
-> END


// "Ask Juan for advice" mid-game (Mike, 2026-12-02): the game waits while you step off the lane
// and ask him. Back to the lane after.
=== juan_advice ===
# plate: lanes_lanes
You step off the approach. Juan's by the ball returns.
{not juan_introduced:
    -> juan_intro ->
}
# pose: juan_neutral
JUAN: {~What do you need?|Yeah? Ask away.|Stuck on something?}
-> juan_questions(true)


// Getting up from the lane, any night but a sub night: a break point.
=== bowl_get_up ===
# plate: lanes_lanes_night
{
- walked_out_on != "": {walked_out_on} takes your ${walked_out_stake} without a word. Then bowls your frames for practice.
- games_bowled == 0: Shoes back on the counter. Not the ball return.
- challenges_won_tonight >= 2: The league's money is in your pocket. Somebody's going to mention it.
- challenges_won_tonight == 1: A league bowler counts out bills onto the seat beside you.
- best_game >= 200: Two hundred on a house shot. The pinsetter clanks like it noticed.
- broke: Not enough left for another game.
- else: {~Pins reset somewhere down the line.|The ball return rumbles. Somebody's still bowling.|Your arm will feel that tomorrow.}
}
-> END


// A short team, on a Tuesday between 6:30 and 7:30: the lanes ask at a break point, once.
=== league_sub_ask ===
~ sub_asked_day = day
# plate: lanes_lanes_night
# pose: juan_flat
JUAN: Chuy's short one. You've got shoes on.
JUAN: Three games. The side pot's five a game.
+ [Bowl for Chuy's team.]
    ~ sub_tonight_day = day
    JUAN: Lane four. Don't make him look bad.
+ [Shake your head.]
    # pose: juan_shrug
    JUAN: Suit yourself.
- -> END


// After a sub night: the team's word. Finish all three and Juan hears about it.
=== league_sub_done ===
# plate: lanes_lanes_night
{
- not sub_finished: CHUY: Leaving us one short. We'll remember that.
- sub_games_won >= 2: CHUY: Two out of three. You can bowl for us anytime.
- sub_games_won == 1: CHUY: One out of three. Better than bowling short.
- else: CHUY: Rough night. Thanks for filling the seat.
}
-> END


// S1: after your first full sub night, Chuy asks for the league's shirts.
=== bowl_shirts ===
~ shirts_asked = true
# plate: lanes_lanes_night
CHUY: League's forty short for team shirts.
CHUY: Everybody's kicking in what they can.
* {bankroll >= 40} [Hand Chuy forty dollars.]
    ~ spend(40)
    ~ chipped_in_shirts = true
    CHUY: There it is. We'll get you one in your size.
* [Keep your money.]
    CHUY: No harm. Somebody'll cover it.
- -> END
