// RAFFY'S ENVELOPE COMES DUE (A1.5): Ray asks around. It crosses places, so it has its own
// file: Ray at Kasia's Tap, Dot's warning at the Slack Water (slack_water.ink), Raffy hiding at
// Millstone Lanes, your room, and Ray's spot at the Flare's bar. Included by northlight.ink.
//
// The envelope held $2,500 of Ray's; Raffy took $450 for his mom's rent and tipped you $50 when
// he left it with you at the Lanes (raffy_hands_off), so
// you hold $2,000 and Ray is $500 short whatever you do. Four ends (Mike, 2026-10-29): return
// it to Ray, keep it, cover the missing $500 for Raffy, or keep it and tell Raffy it's settled.
// The thumb drive stays with you whatever you pick. Ray only ever says "the envelope".

// The lie, found out: the $2,000 plus Ray's interest, which goes on what you owe him
// (proposed: ten percent; Mike, 2026-11-25 scoped it as its own debt until loans are built).
CONST ENVELOPE_DEBT = 2200

// Raffy at Millstone Lanes (Mike, 2026-12-14): you meet him on the lanes, where he asks you to
// bowl a friendly game (raffy_bowls, read by the code to seat you with him), and a couple of
// days later he's back, rattled, with the envelope. envelope_day starts Ray's count (A1.5).
VAR met_raffy_day = 0
VAR raffy_bowls = false
VAR envelope_day = 0

// Ray has been asking (the day he first did).
VAR ray_asking = false
VAR ray_asking_day = 0
VAR dot_warned_envelope = false
VAR found_raffy = false
// How it was settled: "returned", "kept", "helped" or "lied"; empty until it is.
VAR envelope_settled = ""
VAR envelope_settled_day = 0
// You told Ray where Raffy was hiding.
VAR gave_up_raffy = false
// What Raffy still owes you (the help path), and the day of his last payment.
VAR raffy_owes = 0
VAR raffy_paid_day = 0
VAR raffy_stopped_paying = false
VAR raffy_paid_off = false
// The lie path: Ray found Raffy, Raffy named you, and Ray came to your table.
VAR ray_named_you = false
// Ray never trusts you again (the lie found out).
VAR ray_burned = false
// Kasia has told you Raffy's mother called the bar.
VAR kasia_mom_called = false
// The drive, out of the envelope and in your pocket (items ? raffy_drive); plugged in at the motel (online, so it
// phoned home: Wren learns a decommissioned serial is alive, not who has it).
VAR drive_plugged_in = false
VAR drive_phoned_home = false


=== function settle(how) ===
~ envelope_settled = how
~ envelope_settled_day = day
~ items -= raffy_envelope
~ opened_envelope = true
~ items += raffy_drive

// Dot stops warning you about the bridge if you kept Raffy's cash or gave him up.
=== function dot_warns_bridge() ===
~ return envelope_settled != "kept" && envelope_settled != "lied" && not gave_up_raffy


// Meeting Raffy: your first time out on the lanes after the coupons. He's on the next lane, he's
// proud of his hook, and he wants a friendly game. Nothing about envelopes yet.
=== raffy_meets ===
~ met += raffy
~ met_raffy_day = day
~ raffy_bowls = false
# plate: lanes_lanes
# pose: none
On the next lane, a skinny kid in a grey hoodie throws a big hook.
It curls in late, and every pin goes down. He spins around grinning.
# pose: raffy_nervous_laugh
RAFFY: You see that? That's a hook. It took me all last summer.
RAFFY: I'm Raffy. You're new, right? I know everybody here, and I don't know you.
# pose: raffy_neutral
RAFFY: I do deliveries on the bike, so I bowl here between runs.
RAFFY: My mom works doubles at the hospital. Somebody's gotta make rent.
RAFFY: Want to bowl one? Just for fun, no money. I'll go easy. Probably.
* [Bowl a game with him.]
    ~ raffy_bowls = true
    # pose: raffy_nervous_laugh
    RAFFY: Cool. Cool. You're up first. Don't watch my hook, it gets in your head.
* [Tell him another time.]
    # pose: raffy_neutral
    RAFFY: Sure, no problem. I'm here most nights between deliveries. Ask Juan.
- -> END


// A couple of days after you met (A1.3, moved from night one; Mike, 2026-12-14): he's back, jittery,
// because you're new and nobody knows you. He slides you the envelope, tips you fifty out of it,
// and doesn't come back.
=== raffy_hands_off ===
~ items += raffy_envelope
~ envelope_day = day
# plate: lanes_lanes
# pose: none
Raffy's by the ball return, helmet still on. He comes straight over.
# pose: raffy_nervous_laugh
RAFFY: Hey! Hey. You're here. Good. That's good.
RAFFY: You're new, right? Nobody knows you yet. That's perfect, actually.
# pose: raffy_neutral
RAFFY: Hold this till Friday? Don't open it. Don't lose it.
# insert: raffy_envelope
A fat manila envelope, sealed, slides across the scorer's table.
~ earn(50)
RAFFY: Fifty bucks. Cool? Cool.
# pose: none
He tucks a fifty under the flap, and he's gone before the pins reset.
-> END


// Ray, first on screen: at Kasia's Tap, asking about "the envelope". Kasia gives nothing, then
// tells you where a kid in a hood has been sweeping.
=== ray_asks ===
~ met += ray
~ ray_asking = true
~ ray_asking_day = day
# plate: kasia_bar
A big man at the bar, loud, buying rounds nobody asked for.
# pose: ray_neutral
RAY: Buddy! A new face, and I love a new face. I'm Ray.
RAY: I'm looking for a kid in a hoodie with one earbud. He talks fast.
RAY: He's got an envelope of mine. It has sentimental value.
# pose: kasia_stern
KASIA: I told him we don't keep envelopes here.
# pose: ray_pitch
RAY: Of course not. But if one turns up, I'm at the Starflare bar most nights.
RAY: A friend who finds my envelope never pays full price again. Ask anybody.
* [Say you haven't seen any envelope.]
    ~ lean("crooked")
    # pose: ray_neutral
    RAY: No? That's a shame. Keep your eyes open, buddy.
* [Say nothing and order a beer. (-$3)]
    ~ spend(3)
    # pose: ray_neutral
    RAY: You're the strong, silent type. I like that too.
* [Slide Raffy's envelope across to him.]
    -> ray_takes_it
- # pose: kasia_neutral
After he goes, Kasia wipes the same spot on the bar for a while.
KASIA: Juan's got that delivery kid sweeping lanes this week.
KASIA: He keeps his hood up, and he's there every hour they're open.
KASIA: It's not my business. Maybe it isn't yours either.
-> END


// Back at the Slack Water once Ray's been asking: Dot warns you, sideways.
=== dot_envelope_warning ===
~ dot_warned_envelope = true
# pose: dot_warning
DOT: A loud fella came by asking after an envelope. He called me "friend".
DOT: I told him I run a motel, not a post office.
DOT: I'd stay on this side of the river {at_night():tonight|today}, hon. No reason.
-> office.desk


// Millstone Lanes, while Ray's asking and you still hold it: Raffy, hiding with Juan.
=== raffy_hiding ===
~ found_raffy = true
# plate: lanes_lanes
A kid in a hood sweeps lane six. He sees you and freezes.
# pose: raffy_hiding
RAFFY: Oh no. Oh no no. Did he send you? Is he outside?
# pose: juan_flat
JUAN: He's sweeping. That's all he's doing here.
# pose: raffy_nervous_laugh
RAFFY: I took it outta his car. I thought it was just collection money. I swear.
RAFFY: My mom's rent was due, so I took four-fifty and gave you fifty.
RAFFY: It was dumb. It was so dumb.
RAFFY: He's gonna want twenty-five hundred. I don't have five hundred. I don't have five.
* {bankroll >= 500} [Cover the missing $500 and send it all back to Ray. (-$500)]
    -> helped
* [Tell him you'll take Ray the envelope yourself.]
    # pose: raffy_hiding
    RAFFY: Okay. Okay. Just don't tell him where I am. Please?
    -> END
* [Tell him it's settled, and he owes you $500.]
    -> lied
* [Tell him you're keeping the cash.]
    -> kept

= helped
~ spend(500)
~ settle("helped")
~ raffy_owes = 500
~ raffy_paid_day = day
~ lean("generous")
# pose: juan_flat
JUAN: I'll drive him over. Ray won't start anything with me in the car.
# pose: raffy_nervous_laugh
RAFFY: I'll pay you back, every dollar of it.
RAFFY: It'll be a little at a time, but you'll get every dollar.
# insert: raffy_envelope_open
Under the cash: a little black thumb drive. It stays with you.
-> END

= lied
~ earn(2000)
~ settle("lied")
~ raffy_owes = 500
~ raffy_paid_day = day
~ lean("crooked")
# pose: raffy_nervous_laugh
RAFFY: It's settled? For real? You paid him? Oh man. Oh man, thank you.
RAFFY: I owe you five hundred. I'll get it to you.
RAFFY: I can go home tonight.
# insert: raffy_envelope_open
Under the cash: a little black thumb drive. It stays with you.
-> END

= kept
~ earn(2000)
~ settle("kept")
~ lean("crooked")
# pose: raffy_hiding
RAFFY: ...
RAFFY: Yeah. Okay. Okay.
# pose: juan_flat
JUAN: The door's that way.
# insert: raffy_envelope_open
Under the cash: a little black thumb drive. It stays with you.
-> END


// Your room, while Ray's asking: count the cash into your own wallet.
=== keep_envelope ===
~ earn(2000)
~ settle("kept")
~ lean("crooked")
# plate: motel_room
# insert: raffy_envelope_open
You count it into your wallet. Two thousand, even. Nobody's coming for it but Ray.
# insert: raffy_envelope_open
The little black thumb drive goes in your pocket.
-> END


// Ray's spot at the Flare's bar, while you still hold it.
=== ray_return ===
# plate: {saw_notice:flare_bar_night_decline|flare_bar}
# pose: ray_neutral
RAY: Buddy! You came to see me. I'm touched. What are we drinking?
-> ray_takes_it

// Handing it over, at the Tap or the Flare. He counts it, looks at you, and says nothing.
=== ray_takes_it ===
{not opened_envelope:
    # insert: raffy_envelope_open
    You tear it open. Cash, and under it a little black thumb drive.
}
You hand him the cash. The drive stays in your pocket.
# pose: ray_flat
RAY: ...
He counts it under the bar, fast. Then he looks at you. A long time.
* [Say that's all there was.]
* {found_raffy} [Tell him the kid's sweeping lanes at Juan's.]
    ~ gave_up_raffy = true
    ~ lean("ruthless")
- ~ settle("returned")
~ lean("reliable")
He folds the cash into his coat and turns back to the bar.
-> END


// The lie found out, a few days on: Ray found Raffy, Raffy named you, and Ray comes to your table.
=== ray_names_you ===
~ ray_named_you = true
~ ray_burned = true
~ raffy_owes = 0
# plate: flare_floor
# pose: ray_hands_in_pockets
RAY: Buddy. We need to talk about an envelope.
RAY: I found the kid. He says, "They said they paid you."
RAY: That's funny. I don't feel paid.
RAY: It was two thousand, plus what the waiting cost me.
RAY: That makes twenty-two hundred.
~ owe_ray(ENVELOPE_DEBT)
RAY: I'll put it on your tab. Friends get tabs.
# pose: ray_flat
RAY: ...
# black
Nobody sees Raffy after that.
-> END


// After you kept the cash, lied, or gave him up: Raffy's mother called the Tap.
=== raffys_mother ===
~ kasia_mom_called = true
# plate: kasia_bar
# pose: kasia_stern
KASIA: Raffy's mother called the bar twice. Nobody's seen him.
KASIA: I told her you were the last one he talked to.
# pose: kasia_neutral
KASIA: The beer's cold, if you're staying.
-> END


// Raffy pays you back a little at a time, through Juan, then the last of it in person at the
// Lanes (the help path). On the lie path he pays a little too, until Ray finds him.
=== raffy_pays ===
~ raffy_paid_day = day
{raffy_owes > 100: -> through_juan}
-> last_payment

= through_juan
# plate: lanes_lanes
# pose: juan_flat
JUAN: The kid left this for you. He said you'd know what it's for.
A small envelope from Raffy. A hundred dollars inside, in fives and tens.
// His helmet comes with the first payment, if you covered him (raffy.md: "in case").
{envelope_settled == "helped" && items !? raffy_helmet:
    ~ items += raffy_helmet
    JUAN: He left you his spare helmet, too. He said, "In case."
}
+ [Take it.]
    ~ earn(100)
    ~ raffy_owes -= 100
    JUAN: He's delivering again. His bike's fixed.
+ [Tell Juan the kid can stop paying.]
    ~ raffy_stopped_paying = true
    ~ raffy_owes = 0
    ~ lean("generous")
    # pose: juan_shrug
    JUAN: I'll tell him. He won't like it.
- -> END

= last_payment
~ raffy_paid_off = true
# plate: lanes_lanes
# pose: raffy_last_payment
Raffy stands at the end of lane six, hood down. He waits till you're close.
{raffy_stopped_paying:
    RAFFY: Juan said to stop, so it's just the fifty.
    ~ earn(50)
- else:
    RAFFY: That's all of it. The fifty too.
    ~ earn(raffy_owes + 50)
}
~ raffy_owes = 0
RAFFY: The one I gave you with the envelope was Ray's. This one's mine.
-> END


// The drive, plugged into the motel's old laptop: a locked volume, and nothing else.
=== plug_in_drive ===
~ drive_plugged_in = true
~ drive_phoned_home = true
# plate: motel_room
# insert: raffy_drive_locked
A locked volume. REVARIS, and a long serial number. It wants a key.
No key. You pull it out and put it back in your pocket.
-> END
