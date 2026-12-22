// SLACK WATER MOTEL: Backwater, night. Arrival and check-in (A1.1), and turning in.
// Included by northlight.ink. Between arrival and checking_in the game shows the register
// card: you write your name and tick a box, and the game sets player_name.

EXTERNAL sleep()

VAR checked_in = false
// What you did when Dot asked what brings you: "twenty", "shrug", "rocket" or "private".
VAR told_dot = ""
// Night one (A1.2): you've lain awake and remembered a bar from the drive in, and Dot has
// told you it's Kasia's Tap and sent you to your phone's map, which glows until you open it.
VAR cant_sleep = false
VAR asked_dot_about_bar = false
// Dot's desk questions (Mike, 2026-12-14): which answer to each you've last heard. A question
// leaves the list once asked, and comes back only when she has something new to say.
VAR dot_heard_rocket = 0
VAR dot_heard_kasia = 0
VAR dot_heard_wedding = 0
VAR dot_heard_lanes = 0
VAR dot_heard_bridge = 0
// The flood (dot.md), Dot's first story. If you tipped her at check-in she promised it "for another
// night", so it's yours to ask for from the next day; otherwise it comes up once you've met Rosa,
// the union being why Dot has a soft spot for her (Mike, 2026-12-16).
VAR dot_told_flood = false
// The coffee can (Mike, 2026-12-16): if you tipped her at check-in, the first time you walk into
// her office without a twenty to your name, she hands yours back out of the can. Once.
VAR dot_paid_can = false
CONST DOT_CAN_BELOW = 20
// The first daytime you're in your room with nothing on your map open (usually the morning
// after night one), the room teaches waiting: the TV or the internet runs "until" the next
// place opens. next_open is set by the code as it plays, e.g. "Kasia's Tap opens at 12:00 PM".
VAR taught_waiting = false
VAR next_open = ""


// You pull in at night; the rocket sign across the river is the game's first image.
=== arrival ===
# plate: motel_river_night
Backwater, after dark. Two hundred dollars and a car that made it.
Across the river, a little neon rocket glows on the far bank.
The motel office still has a light on.
# plate: motel_office
# pose: dot_neutral
DOT: I saw your headlights pull in. Come in out of that wind.
DOT: The weekly rate's cheaper than nightly, and you look like a weekly to me.
DOT: I just need your name in the book, hon. Then you can tell me everything.
# insert: motel_register
Dot turns the register around.
DOT: I have a pen right here for you.
-> END


// After the register card: she reads your name and asks what brings you to Northlight.
=== checking_in ===
~ met += dot
# plate: motel_office
# pose: dot_neutral
DOT: Well, {player_name}, I'm Dot.
DOT: I own this place, I run it, and I fix the ice machine.
DOT: So, what brings you to Northlight?
* {bankroll >= 20} [Slide a twenty across the desk. (-$20)]
    ~ spend(20)
    ~ told_dot = "twenty"
    ~ lean("generous")
    # pose: dot_story
    DOT: Nobody's tipped this desk since the flood. That's a story for another night.
    # pose: dot_neutral
    DOT: It goes in the coffee can. You'll get your coffee out of it.
* [Shrug.]
    ~ told_dot = "shrug"
    DOT: Half of Backwater got here on a shrug. The other half was born here.
* [Ask about the neon rocket across the river.]
    ~ told_dot = "rocket"
    # pose: dot_warning
    DOT: That's over the water.
    DOT: I'd stay on this side of the river tonight, hon. No reason.
* [Tell her that's your business.]
    ~ told_dot = "private"
    DOT: That's a good answer. Everybody's business is their own here.
- DOT: Your room's at the far end. The heat works if you're patient with it. # pose: dot_neutral
~ checked_in = true
-> END


// Back in the office: a regular moment. Her stories, and the warnings that matter, come later.
=== office ===
# plate: motel_office
{not dot_in && not dot_has_a_word():
    {curtis_in: -> curtis_desk}
    -> night_desk
}
{ray_asking && items ? raffy_envelope && not dot_warned_envelope: -> dot_envelope_warning}
{met ? pete && not dot_asked_after_gus: -> asks_after_him}
{told_dot == "twenty" && bankroll < DOT_CAN_BELOW && not dot_paid_can: -> coffee_can}
# pose: dot_neutral
{
- tired:
    DOT: {~You look done in, hon. Your room's not going anywhere.|Have you slept at all? Your bed's made. I checked.}
- sky == "storm":
    DOT: {~Get in, hon, before you blow away.|The power's held so far. There are candles under the desk if it goes.}
- raining():
    DOT: {~Look at you, hon. There's a towel on the radiator.|Wipe your feet, hon. That carpet's older than me.}
- snowing():
    DOT: {~You've got snow on your shoulders, hon. Brush it off out there.|The lot won't get plowed till noon, and maybe not even then.}
- bitter():
    DOT: {~Shut that door, hon. The heat costs money.|It's a cold one. There's a space heater under the desk if you need it.}
- sweltering():
    DOT: {~It's a hot one, hon. The ice machine's earning its keep.|The fan's for the guests. Go on and pull it closer.}
- else:
    DOT: {~There you are.|You're back again, hon.|That door sticks. You have to lift it and push.}
}
-> desk

// Dot's side of R1 (A1.7): once you're becoming a regular over there (you've met Pete), she asks how he is, and changes the
// subject before you can answer. She says "he", never his name.
= asks_after_him
~ dot_asked_after_gus = true
# pose: dot_neutral
DOT: You've been going over the river, hon. To the Starflare.
# pose: dot_warning
DOT: There's a big fella over there in a red jacket.
DOT: How is he doing? Is he...
# pose: dot_neutral
DOT: Never mind me. The ice machine's working again.
DOT: You just have to kick it low.
-> desk

// What you can ask her (Mike, 2026-12-14): the questions you haven't asked yet, each leaving the
// list once asked and coming back when she has something new to say (dot_*_news below). Night
// one, once you've lain awake, the bar up the block is one of them.
= desk
+ {cant_sleep && met !? kasia && not asked_dot_about_bar} [Ask about the bar up the block.]
    -> the_bar
+ {dot_rocket_news() > dot_rocket_heard()} [Ask about the neon rocket across the river.]
    -> ask_rocket
+ {dot_kasia_news() > dot_heard_kasia} [Ask about Kasia's Tap.]
    -> ask_kasia
+ {dot_wedding_news() > dot_heard_wedding} [Ask about the wedding at Kasia's.]
    -> ask_wedding
+ {dot_lanes_news() > dot_heard_lanes} [Ask about Millstone Lanes.]
    -> ask_lanes
+ {dot_bridge_news() > dot_heard_bridge} [Ask about the Long Bridge.]
    -> ask_bridge
+ {not dot_told_flood && told_dot == "twenty" && day > 1} [Ask about the flood.]
    -> the_flood
+ {not dot_told_flood && told_dot != "twenty" && met ? rosa} [Ask if she knows Rosa.]
    -> the_flood
+ {met ? kasia} [Ask what's worth doing around here.]
    -> hint
+ [Lean on the desk and ask what's new.]
    -> news
+ [Head back out to the lot. #back]
    # pose: dot_neutral
    {
    - raining():
        DOT: {at_night():Night|Take care}, hon. Mind the puddles.
    - snowing():
        DOT: {at_night():Night|Take care}, hon. The lot's slick, so take small steps.
    - temperature <= 32:
        DOT: {at_night():Night|Take care}, hon. The steps are icy, so hold the rail.
    - else:
        DOT: {at_night():Night, hon. Lock your door.|Take care, hon. I'll keep an eye on your door.}
    }
    -> END

// DOREEN: has the desk two till ten Thursday to Saturday, and Sunday and Monday nights (swapped with Curtis, Mike, 2026-12-19). A walk-on.
// She's in grad school for freshwater biology and works the desk to pay for it (grad school: Mike, 2026-12-19). Dot's
// questions and hints wait for Dot. Lines are drafts (Claude, 2026-12-19), for Mike to check.
= night_desk
~ met += doreen
# pose: doreen_neutral
{night_desk == 1:
    A young woman behind the desk looks up from a stack of flash cards.
    {desk_late():
        DOREEN: Dot's asleep. I'm Doreen, and I've got the desk till six.
    - else:
        DOREEN: Dot's off for the day. I'm Doreen, and I'm here till ten.
    }
    DOREEN: I'm in grad school for lake biology. This job pays for the books.
- else:
    {tired:
        # pose: doreen_tired
        DOREEN: You look ready to drop. Your room's right there, you know.
    - else:
        {desk_late():
            DOREEN: {~It's you again. Good, I needed a break from these cards.|You're up late. So am I, but I get paid for it.|Come in. It's only me and the ice machine.}
        - else:
            DOREEN: {~It's you again. Good, I needed a break from these cards.|Hello. I came straight from class, so pardon the bag.|Come in. It's only me and the ice machine.}
        }
    }
}
-> night_talk

= night_talk
+ [Ask when Dot's back.]
    # pose: doreen_neutral
    DOREEN: She's down {dot_back}, with the coffee. You could set a clock by her.
    -> night_talk
+ [Hold up one of her flash cards.]
    # pose: doreen_reciting
    {shuffle:
    - DOREEN: "Zebra mussel." It came in on a ship, and now it owns the place.
    - DOREEN: "Lake turnover." Twice a year, the bottom of the lake trades places with the top.
    - DOREEN: "Burbot." It's a fish nobody invites anywhere. I'm very fond of it.
    - DOREEN: "Sturgeon." They can live a hundred years. I'll still be paying tuition.
    }
    -> night_talk
+ [Lean on the desk and ask what's new.]
    # pose: doreen_tired
    {shuffle:
    - DOREEN: A man checked in and asked for a wake-up call in an hour.
    - DOREEN: The ice machine stopped again. I kicked it low, like Dot showed me.
    - DOREEN: My advisor wants another chapter by Friday. He's wanted it since spring.
    }
    -> night_talk
+ [Head back out to the lot. #back]
    # pose: doreen_neutral
    {desk_late():
        DOREEN: {~Good night. I'll be here till it's light.|Sleep well. Somebody around here should.}
    - else:
        DOREEN: {~See you. I'm here till ten if you need anything.|Take care. I've got forty more of these cards.}
    }
    -> END

// CURTIS: the desk's third (Mike, 2026-12-19): Tuesday to Saturday nights, ten till six. A
// walk-on. He's in his thirties and a little worn down (Mike, 2026-12-19),
// with a day job besides this one. He takes old radios apart and can't quite get them back together. Lines are drafts (Claude, 2026-12-19), for Mike to check.
= curtis_desk
~ met += curtis
# pose: curtis_neutral
{curtis_desk == 1:
    A tired-looking guy at the desk looks up from a radio in about thirty pieces.
    # pose: curtis_careful
    CURTIS: Don't lean on that side, please. Those are in order.
    # pose: curtis_neutral
    CURTIS: I'm Curtis. Dot, Doreen and I split the desk.
    CURTIS: It's my second job, so if I nod off, just ring the bell.
- else:
    {tired:
        CURTIS: You look how I feel. One of us should go lie down.
    - else:
        {shuffle:
        - # pose: curtis_puzzled
            CURTIS: Come in. Watch where you step, I dropped a spring.
        - CURTIS: Hello again. I've got it down to two spare parts.
        - CURTIS: Good, you can hold this wire. No, never mind, I've got it.
        }
    }
}
-> curtis_talk

= curtis_talk
+ [Ask when Dot's back.]
    # pose: curtis_neutral
    CURTIS: She's back {dot_back}. She'll want her desk clean, so I'd better hurry.
    -> curtis_talk
+ [Ask about the radio.]
    # pose: curtis_neutral
    {shuffle:
    - CURTIS: It was my grandpa's. It worked a little before I opened it.
    - # pose: curtis_puzzled
        CURTIS: I always end up with one screw left over. I've got a jar of them.
    - CURTIS: I got one going last winter. It only picks up the marine forecast.
    }
    -> curtis_talk
+ [Lean on the desk and ask what's new.]
    # pose: curtis_neutral
    {shuffle:
    - CURTIS: Somebody asked me for a late checkout. I said sure. I hope that's allowed.
    - CURTIS: The ice machine's humming in B flat tonight. Last night it was lower.
    - CURTIS: Somebody paid for a week in quarters. I've counted them twice.
    }
    -> curtis_talk
+ [Head back out to the lot. #back]
    # pose: curtis_neutral
    CURTIS: {~Take care. If you find a small spring out there, it's mine.|See you. Mind the door, it sticks.}
    -> END

// Your twenty comes back out of the coffee can, the one she put it in at check-in.
= coffee_can
~ dot_paid_can = true
# pose: dot_neutral
DOT: Hold on, hon. Before you say anything.
Dot pulls a coffee can out from under the desk.
DOT: Your twenty's still in here. Nobody else ever put one in.
DOT: Take it back. You'll put it in again when you can.
~ earn(20)
-> desk

// The flood: she let everyone sleep upstairs free, and the dockworkers brought the food.
= the_flood
~ dot_told_flood = true
# pose: dot_story
{told_dot != "twenty":
    DOT: Rosa? Union people. I've got a soft spot for every one of them.
}
DOT: The spring the river came over the wall, the whole first floor went under.
DOT: I put everybody upstairs, three to a room. Nobody paid a dime.
DOT: The dockworkers rowed over with a pot of chili. Fed us for a week.
DOT: When the water went down, one of them left a twenty on this desk.
# pose: dot_neutral
{told_dot == "twenty":
    DOT: Nobody else did, hon. Not till you.
- else:
    DOT: That's why their people never pay full rate here. Don't tell them.
}
-> desk

// She warns sideways, as at check-in. Once you've been over, she won't talk about it: that's his side.
= ask_rocket
~ dot_heard_rocket = dot_rocket_news()
{
- flare_visits > 0:
    # pose: dot_neutral
    DOT: You've been over there, then. I haven't crossed that bridge in years.
    DOT: Ask somebody who has, hon. I just see the sign from the lot.
- else:
    # pose: dot_warning
    DOT: That's over the water, hon. It's been lit as long as I can remember.
    DOT: I'd stay on this side of the river after dark. No reason.
}
-> desk

= ask_kasia
~ dot_heard_kasia = dot_kasia_news()
# pose: dot_story
DOT: Kasia's good people. She runs that bar the way my dad ran his crew.
{
- book > 0:
    # pose: dot_neutral
    DOT: She'll carry you a while, hon. Just don't make her ask twice.
- else:
    # pose: dot_neutral
    DOT: Eat the pierogi, pay your tab, and she'll look out for you.
}
-> desk

= ask_wedding
~ dot_heard_wedding = dot_wedding_news()
# pose: dot_story
{wedding_misses == 0:
    DOT: The mill foreman's daughter, up at Kasia's? Good. That hall's seen a lot of weddings.
- else:
    DOT: Another wedding up at Kasia's? Good. That hall's seen a lot of them.
}
DOT: Kasia's fed half of Backwater on credit. They'll eat well.
# pose: dot_neutral
DOT: Wear something nice, hon, and eat before you go.
-> desk

= ask_lanes
~ dot_heard_lanes = dot_lanes_news()
# pose: dot_story
DOT: My dad bowled Tuesdays at that alley, back before it was Millstone.
DOT: League night's still Tuesday. Some things in Backwater don't change.
# pose: dot_warning
DOT: That lot out back gets busy late. I wouldn't linger there, hon.
-> desk

// She stops warning you about the bridge if you kept Raffy's money or gave him up (dot.md).
= ask_bridge
~ dot_heard_bridge = dot_bridge_news()
{
- dot_warns_bridge():
    # pose: dot_warning
    DOT: Don't carry your winnings over the Long Bridge before dawn, hon. No reason.
- else:
    # pose: dot_neutral
    DOT: The Long Bridge gets you over the water. That's all I know about it.
}
-> desk

// Night one, sleepless, you ask about the bar you passed: she points you at it, and at your phone.
= the_bar
~ asked_dot_about_bar = true
# pose: dot_neutral
DOT: The bar up the block? That's Kasia's Tap.
DOT: It's open till midnight, and later on weekends.
# pose: dot_story
DOT: It's cold beer and hot pierogi, and nobody asks your business.
# pose: dot_neutral
DOT: Check your phone, hon. The map will show you the way.
-> desk

// Dot is the hint person (Mike, 2026-12-15): whenever you ask, she points at the next step of
// the story you're on, in her own sideways way, as motel gossip. Never a back room by name.
= hint
# pose: dot_neutral
{
- items ? coupon_box:
    DOT: That box won't walk itself to the Lanes, hon. Follow the big bowling pin.
- met !? juan && offered_coupons:
    DOT: Kasia says she had an errand for you. Ask her about it, hon.
// Night one, Kasia hasn't anything for you yet: she asks from day two (KasiasTap.OffersTheCoupons),
// so Dot sends you to bed (Mike, 2026-12-22, #26; line drafted by Claude, for Mike to check).
- met !? juan && day <= 1:
    DOT: Get some sleep, hon. Things look better in the morning.
- met !? juan:
    DOT: Kasia's always short a pair of hands. Stop in and see her.
- bar_back_day > 0 && not did_bar_back:
    DOT: You've got a shift at Kasia's at eight. Don't be late, hon.
- not back_room_open:
    DOT: Kasia's been asking after you. Go on up the block and see her.
- wedding_day > 0 && not wedding_over:
    DOT: You're working the wedding Saturday night. Wear something nice, hon.
- wedding_over && not juan_told_flare:
    # pose: dot_story
    DOT: You haven't been by the Lanes in a while. Juan hears everything first.
- juan_told_flare && met !? mitch:
    # pose: dot_warning
    DOT: If you're set on crossing, stop at Bridgehead first. Fill your tank.
- else:
    # pose: dot_story
    DOT: {~You'll find your way, hon. Backwater isn't that big.|Talk to people, hon. Everybody in this town knows something.}
}
-> desk

= news
{shuffle:
- # pose: dot_story
  DOT: Somebody left a single bowling shoe in room 3. It's been three years now.
- {dot_warns_bridge():
    # pose: dot_warning
    DOT: Don't carry your winnings over the Long Bridge before dawn, hon. No reason.
  - else:
    # pose: dot_neutral
    DOT: The TV says {wait_sky_phrase(forecast_sky)} tomorrow. They're right lately, hon.
  }
- # pose: dot_neutral
  DOT: Coffee's on at six. It isn't good, but it's hot and it's free.
- # pose: dot_story
  DOT: The lake wind took the M off my sign once.
  DOT: It said Slack Water Otel all winter long.
- # pose: dot_neutral
  DOT: The ice machine works if you kick it low.
  DOT: Not high, hon. It has to be low.
}
-> desk


// Going to your room on night one: you can't sleep, and you remember a bar you passed on the
// drive in, so you go ask Dot (A1.2). After that night the room is a place screen (SlackWaterMotel):
// sleep, TV or the internet, by the hour.
// Nothing open yet: how to move the day on (time redesign). Plays once.
=== nothing_open ===
~ taught_waiting = true
# plate: motel_room
Nothing in town you know of is open yet.
{next_open}.
The TV or the internet will pass the time until then.
-> END


=== turn_in ===
# plate: motel_room_night
{cant_sleep:
    Still awake. The radiator's still knocking.
    {asked_dot_about_bar:
        Kasia's Tap is on your phone's map.
    - else:
        That bar you passed on the drive in. Maybe ask Dot about it.
    }
    -> END
}
~ cant_sleep = true
The motel bed sags, and the radiator knocks like it wants in.
The motel sign buzzes outside the window.
# black
You can't sleep.
You passed a bar on the drive in, up the block. It looked open.
Maybe you should go ask Dot about the bar.
-> END


// Opening Raffy's envelope (A1.3), from its page in the phone's Items, any time after he leaves it
// with you (Mike, 2026-12-18; it was a row in your room). No plate: it plays wherever you are. The
// cash stays in the envelope: what happens to it is settled when Ray comes asking (A1.5).
// The drive is just a drive until then. The close-up stays up for every line about what's inside
// (Mike, 2026-12-18); an insert lasts one line, so each has the tag.
=== open_envelope ===
~ opened_envelope = true
The flap gives on the second try. It was never sealed very well.
# insert: raffy_envelope_open
A couple hundreds, fifties and some twenties, under a rubber band.
# insert: raffy_envelope_open
You count twice. Two thousand even.
# insert: raffy_envelope_open
Under the cash, a small black thumb drive. No label.
# black
// "Till Friday": the first Friday on or after the day he left it (day % 7 is the weekday, 5 a Friday).
{day > envelope_day + (12 - envelope_day % 7) % 7:
    It's past Friday. Nobody's come for it.
- else:
    Hold this till Friday, he said. Don't open it.
}
-> END


// What Dot has to say about each thing, as a number that goes up when it changes: 0 is nothing
// yet. Asking hears the current one (dot_heard_*); the question is back when it's higher.

// Dot has a scene for you, so she's at the desk whatever the hour (Mike, 2026-12-19): the same
// conditions the office opens on.
// Late enough for Dot to say "Night" (Mike, 2026-12-19): eight in the evening till six.
=== function at_night() ===
~ return hour >= 20 || hour < 6

=== function desk_late() ===
~ return hour >= 22 || hour < 6

=== function dot_has_a_word() ===
{
- ray_asking && items ? raffy_envelope && not dot_warned_envelope:
    ~ return true
- met ? pete && not dot_asked_after_gus:
    ~ return true
- told_dot == "twenty" && bankroll < DOT_CAN_BELOW && not dot_paid_can:
    ~ return true
}
~ return false

// The rocket: the warning, or, once you've been to the Flare, that she won't talk about it.
// Asking about it at check-in counts as hearing the warning.
=== function dot_rocket_news() ===
{flare_visits > 0:
    ~ return 2
}
~ return 1

=== function dot_rocket_heard() ===
{told_dot == "rocket" && dot_heard_rocket < 1:
    ~ return 1
}
~ return dot_heard_rocket

// Kasia's Tap once you've met her; again once you owe her.
=== function dot_kasia_news() ===
{
- met !? kasia:
    ~ return 0
- book > 0:
    ~ return 2
}
~ return 1

// The wedding, from when Kasia sets the date until it's over.
=== function dot_wedding_news() ===
{wedding_day > 0 && not wedding_over:
    ~ return 1
}
~ return 0

// The Lanes, once you've met Juan.
=== function dot_lanes_news() ===
{met ? juan:
    ~ return 1
}
~ return 0

// The bridge, once you've met Mitch: her warning, and again when she stops giving it (you kept
// Raffy's money or gave him up).
=== function dot_bridge_news() ===
{
- met !? mitch:
    ~ return 0
- not dot_warns_bridge():
    ~ return 2
}
~ return 1
