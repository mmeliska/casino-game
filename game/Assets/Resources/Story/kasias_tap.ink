// KASIA'S TAP: Backwater, night. Night one (A1.2), her stool and her goodbye, her two jobs
// and the back room (A1.3), and the wedding upstairs (A1.4). Included by northlight.ink, which holds the externals and the
// variables the game sets.
// Tags: #plate (background), #pose (portrait swap), #insert (close-up), #black (text on black)

// Her credit starts around $50 (kasia.md); it grows or shrinks with the reliable scale later.
VAR book_limit = 50
VAR tipped_kasia = false
// The stool's questions (Mike, 2026-12-14): which answer to each you've last heard.
VAR kasia_heard_tap = 0
VAR kasia_heard_sign = 0
VAR kasia_heard_rosa = 0
VAR kasia_heard_juan = 0
VAR kasia_heard_book = 0
VAR kasia_heard_tabs = 0
VAR turned_down_book = false
// You borrowed from her book on this stool: your page is there to pay straight back (Mike,
// 2026-12-15), and she words it for a change of heart, not "cash again".
VAR just_borrowed = false
// You paid her back on this stool: the book's there to borrow from again straight away.
VAR just_paid = false
// "Nurse a beer" on her stool (Mike, 2026-12-17): the scene ends and the Tap passes the time,
// three dollars a beer. The code clears it before the stool and reads it after.
VAR nursing_beer = false
VAR offered_coupons = false
VAR offered_bar_back = false
VAR did_bar_back = false
// The bar-back shift is booked for a night (Mike, 2026-12-13): bar_back_day is the day number,
// 0 until you've said yes; bar_back_misses counts the nights you didn't show. The code sets
// shift_day (tomorrow night's day number, as she'd book it) before her scenes, and
// shift_hours (hours till she closes) as the shift starts. A morning ends on the stroke of noon,
// so it's timed to the minute: shift_minutes.
VAR bar_back_day = 0
VAR bar_back_misses = 0
VAR shift_day = 0
VAR shift_hours = 4
VAR shift_minutes = 240
VAR kept_wallet = false
// The steady mornings (Mike, 2026-12-13): stocking the bar before she opens, on the weekdays you
// picked, up to three. mornings_checked is the last day already worked, missed or before you
// signed on, so a morning counts once; mornings_missed is how many in a row, and at three they go
// to someone else (mornings_lost) till you ask. The code counts the ones you've missed since
// (mornings_just_missed) before her scenes (KasiasMornings.cs).
LIST mornings = monday, tuesday, wednesday, thursday, friday, saturday, sunday
VAR offered_mornings = false
VAR mornings_checked = 0
VAR mornings_just_missed = 0
VAR mornings_missed = 0
VAR mornings_lost = false
VAR mornings_worked = 0
VAR back_room_open = false
VAR sat_with_rosa = false
// The wedding (A1.4). wedding_day is the day number it's booked for, 0 until it is.
VAR wedding_day = 0
VAR wedding_misses = 0
VAR wedding_asked_day = 0
VAR worked_wedding = false
VAR wedding_over = false
// "server" or "busser"; who you danced with ("maid_of_honor", "brides_brother" or nobody)
// sets which versions of the romance characters you meet, and dance_keen is whether you had
// your apron off before Kasia finished asking.
VAR wedding_role = ""
VAR danced_with = ""
VAR dance_keen = false
// Raffy's envelope (A1.3, the first seed): he leaves it with you at the Lanes, a couple of days
// after you meet him there (Mike, 2026-12-14), and you hold it
// until Ray comes asking (A1.5). opened_envelope is whether you've looked inside (its page in
// the phone's Items); Raffy made you promise not to.
VAR opened_envelope = false


// Night one: you can't sleep, so you walk to the Tap. A regular moment, not a beat yet.
=== night_one ===
~ met += kasia
# plate: kasia_bar_night
Kasia's Tap. Warm inside, and nearly empty.
# pose: kasia_neutral
KASIA: Come in or stay out, but shut the door behind you.
KASIA: That wind's coming straight off the lake.
KASIA: I'm Kasia, and this is the Tap.
KASIA: It was my dad's place before it was mine.
KASIA: Kitchen's open till ten. My mother's pierogi, if you're hungry.
* [Take a stool at the bar.]
    KASIA: I saw your plates when you pulled into the motel. You're from away.
    KASIA: Most people only see Backwater through a windshield on the way to somewhere else.
    KASIA: Nobody sleeps their first night in a new town.
    KASIA: Eat something, though. It helps more than you'd think.
    KASIA: May's supposed to be spring. Up here, spring takes its time.
* (machines) [Nod at the machines along the bar.]
    # pose: kasia_joke
    KASIA: That's video poker, licensed by the state.
    KASIA: The sticker's right there on the side, if you don't believe me.
    # pose: kasia_neutral
    KASIA: Backwater voted no on table games. A few bar machines is all we allow.
    KASIA: It's a dollar a hand, and you get five cards.
    KASIA: Keep the ones you like and draw new ones for the rest.
* {bankroll >= 5} [Leave a five on the bar for a beer. (-$5)]
    ~ spend(5)
    ~ tipped_kasia = true
    KASIA: Beer's three dollars. I'll remember the other two.
    KASIA: I remember every dollar that crosses this bar. Ask anybody in here.
- {not machines:
    KASIA: Those machines along the bar are video poker, a dollar a hand.
  }
KASIA: They run honest. I check them myself every morning before I open.
KASIA: If anybody tells you different, you send them to me.
// Pull tabs from night one (Mike, 2026-12-14): illegal, but too small for anyone to mind.
KASIA: I keep pull tabs under the counter too. A dollar a ticket, if you ask.
KASIA: Go on and try one if you like. I'll be down at the taps.
-> END


// Closing time with you inside (her hours: noon to midnight, Friday and Saturday till 2:00 a.m.).
// It plays at the next break point after she shuts: you finish, get up, then she puts you out.
// The first time, usually night one, teaches her hours.
// Straight after the bar-back shift it follows on from her paying you, so the empty room stays up
// (Mike, 2026-12-18).
=== kasia_closes ===
# plate: kasia_bar_night_closed
{kasia_closes > 1:
    # pose: kasia_neutral
    KASIA: That's closing time. Go on home, and I'll see you tomorrow.
- else:
    # pose: none
    Kasia flips the last chairs up onto the tables, one by one.
    # pose: kasia_neutral
    KASIA: That's closing time. I close at midnight most nights.
    KASIA: On Fridays and Saturdays I stay open till two.
    KASIA: I open again at noon. Go home and get some sleep.
}
{forecast_sky == "storm" || forecast_sky == "rain":
    KASIA: Storms tomorrow, the regulars keep telling me. Bring a coat.
}
-> END


// Walking in on a regular night: Kasia says hello before you sit down.
=== walk_in ===
// The bare view, so the bar behind her has the rain or snow she's talking about.
# plate: kasia_bar
# pose: kasia_neutral
{
- day == wedding_day && hour >= 18:
    KASIA: The family's already upstairs. Your apron's on the hook by the stairs.
- day == wedding_day:
    KASIA: The wedding's tonight, upstairs at six o'clock.
    KASIA: Make sure you eat something first.
- day == bar_back_day && not did_bar_back:
    KASIA: Your shift's tonight at eight. The apron's on the hook when you're ready.
- book > 0:
    KASIA: {slot == "afternoon":Afternoon|Evening}. Your page in the book is still open, but there's no rush.
- tired:
    KASIA: {~You look like you haven't slept. I'll put some coffee on.|When did you last sleep? Your eyes are half shut.}
- sky == "storm":
    KASIA: {~The lights have flickered twice already. The machines don't seem to care.|Shut that door before it takes the sign with it.}
- raining():
    KASIA: {~Shake off by the door, please, not all over my floor.|Rain always brings people in. Sit anywhere you like.|Hang your coat on the hooks. The floor's slick enough already.}
- snowing():
    KASIA: {~Stamp your boots off, would you? I just mopped.|It's coming down sideways out there. Sit by the radiator and thaw out.|The plows won't get to this street till spring.}
- bitter():
    KASIA: {~Get in, you're letting the heat out.|Cold enough for you? The furnace is working, for once.}
- sweltering():
    KASIA: {~The fan's on, and the beer's colder than the fan.|It's a hot one. The stools by the door get the breeze.}
- else:
    KASIA: {~{slot == "afternoon":Afternoon|Evening}. The machines are warmed up and the beer's cold.|Back again? Your stool's right where you left it.|Did the wind blow you in? Sit anywhere you like.}
}
-> END


// SAM: the third behind the bar (Mike, 2026-12-19). She and Chris share the shifts Kasia's off, and on Friday and
// Saturday nights one of them is on with her (bar_with). Either might greet you, and you can ask for the other. A walk-on.
// Samantha, called Sam: late 20s and spunky, always poking jabs at you, but deep
// down she likes you (Mike, 2026-12-19), so a kind word slips out now and then and she covers for it. She takes
// what you owe Kasia, as Chris does; only Kasia lends. Lines are drafts (Claude, 2026-12-19), for Mike to check.
=== sam_walk_in ===
~ met += sam
# plate: kasia_bar
# pose: sam_neutral
{sam_walk_in == 1 && sam_stool.asked == 0:
    The woman behind the bar looks you over, slowly, and starts to grin.
    SAM: So you're the new one. I'm Samantha. Call me Sam.
    SAM: I'm here most of the week, so you'll have to get used to me.
    SAM: {bar_with == "":Kasia's back {kasia_back}. She's the nice one.|That's Kasia at the other end. She's the nice one.}
    -> END
}
{
- tired:
    # pose: sam_soft
    SAM: {~Wow. Did you sleep in a hedge? Sit down before you fall down.|You look awful. I mean it. Go to bed, and then come bother me.}
- sky == "storm":
    SAM: {~You came out in this? For our beer? Sit down, you lunatic.|You're not leaving till that stops. Don't flatter yourself, it's the paperwork.}
- raining():
    SAM: {~They make umbrellas now, you know. Look into it.|You look like something the river gave back. Here, sit by the radiator.}
- snowing():
    SAM: {~Is that your winter coat? That's a windbreaker with ambitions.|Boots, mat, stamp. It's three steps. I believe in you.}
- bitter():
    SAM: {~Were you born in a barn? Door. Then get over here and warm up.|Your nose is bright red. It suits you. Come in.}
- sweltering():
    SAM: {~You're melting on my floor. Drink some water before you order.|I'd say you look cool, but we'd both know I was lying.}
- bar_with != "":
    # pose: sam_jab
    SAM: {~You picked my end of the bar. Kasia will be crushed.|Full house, and you still got me. Lucky you.|Kasia's got the nice customers. I've got you.}
- else:
    # pose: sam_jab
    SAM: {~Oh good, it's you. I was worried we'd get somebody interesting.|Look who found the door all by themselves.|You again? I only just got the stool cooled off.}
}
-> END

=== sam_stool ===
~ met += sam
# plate: kasia_bar
# pose: sam_neutral
SAM: {~What'll it be? Take your time, I've only got my whole life.|I saved you that stool. Nobody else wanted it, but still.|Sit. Talk. Try to be funnier than last time.}
-> talk

// You asked Kasia for her. The first time you ever see her, she says who she is.
= asked
~ talking_to = "sam"
~ met += sam
# pose: sam_jab
{sam_walk_in == 0 && asked == 1:
    SAM: I'm Samantha. Call me Sam. You asked for me sight unseen. Brave.
- else:
    SAM: {~You asked for me? On purpose?|Couldn't stay away, could you?|Kasia was being too nice to you, wasn't she?}
}
-> talk

= talk
+ {bar_with != ""} [Ask for Kasia.]
    # pose: sam_jab
    SAM: Kasia! Your favorite's here, and I'm being replaced.
    -> stool.asked
+ {bar_with == ""} [Ask when Kasia's back.]
    # pose: sam_neutral
    SAM: She's back {kasia_back}.
    # pose: sam_jab
    SAM: What, am I not enough for you? Don't answer that.
    -> talk
+ [Ask what she really thinks of you.]
    -> verdict
// Like Chris, she writes a payment in the book but never opens a page.
+ {book > 0} [Ask about your page in the book.]
    -> page
+ {book == 0} [Ask about the book.]
    # pose: sam_neutral
    SAM: That's Kasia's book. She decides who goes in it, not me.
    SAM: If you're short, {bar_with == "":come back when she's in|ask for her, she's right there}. Comb your hair first.
    -> talk
+ [Ask what the regulars are saying.]
    -> regulars
+ [Nurse a beer.]
    ~ nursing_beer = true
    -> END
+ [Get up from the stool. #back]
    # pose: sam_neutral
    SAM: {~Finally. I was running out of material.|I'm not going anywhere, if you miss being insulted.|Go on, then. I'll guard your stool with somebody else's life.}
    -> END

// The jab, and sometimes what's under it.
= verdict
{shuffle:
- # pose: sam_jab
  SAM: You play cards like my grandmother drives. Slow, and everybody's nervous.
- # pose: sam_jab
  SAM: I had you down as trouble. Turns out you're just lost.
- # pose: sam_jab
  SAM: You're my favorite customer so far today. Look around before you get excited.
- # pose: sam_soft
  SAM: Honestly? You're all right. Repeat that and I'll deny it.
- # pose: sam_soft
  SAM: I told Kasia you'd last a week. I'm glad I was wrong. Drink up.
}
-> talk

= page
{bankroll < book:
    # pose: sam_neutral
    SAM: It says ${book} here. No rush, it's not going anywhere.
    # pose: sam_soft
    SAM: Kasia will wait. She likes you too. Forget I said "too".
    -> talk
}
# pose: sam_neutral
SAM: It says ${book} here. I can take it and write it in for her.
+ [Settle your debt. (-${book})]
    ~ repay(book)
    # insert: kasia_ledger
    # pose: sam_jab
    SAM: Paid in full. Look at you, all grown up.
    -> talk
+ [Tell her you'll pay Kasia yourself.]
    SAM: You don't trust me with it? Smart. I wouldn't either.
    -> talk

= regulars
# pose: sam_neutral
{shuffle:
- SAM: Two of them aren't speaking. It's the best shift I've had all month.
- SAM: One of them says he's retiring. He's said so for six years.
- SAM: They asked who you were. I said a duke. Try to act like it.
}
-> talk

=== sam_goodbye ===
~ met += sam
# plate: kasia_bar
# pose: sam_soft
SAM: {~Try not to walk into anything on the way out.|Leaving already? I had three more about your shoes.|Get home safe. That wasn't a joke, so don't laugh.}
-> END


=== sam_closes ===
~ met += sam
# plate: kasia_bar_night_closed
# pose: sam_neutral
Sam puts the last chair up and flicks the lights at you.
SAM: {~That's it, we're closed. You must have a home. Go and look.|Closing time. I'd say I'll miss you, but I'm back on soon.}
-> END


// CHRIS: shares the shifts Kasia's off with Sam (Mike, 2026-12-19). A walk-on. He does
// the crossword and wants help with it. He takes what you owe her; only Kasia lends. Lines are
// drafts (Claude, 2026-12-19), for Mike to check.
=== chris_walk_in ===
~ met += chris
# plate: kasia_bar
# pose: chris_neutral
{chris_walk_in == 1 && chris_stool.asked == 0:
    The bartender looks up from a folded newspaper. Dark beard, towel on his shoulder.
    CHRIS: Come on in. I'm Chris. I help out on the busy nights.
    CHRIS: The rest of the time, I cover for Kasia when she's off.
    CHRIS: {bar_with == "":She's back {kasia_back}. The beer's the same either way.|She's down the other end tonight. The beer's the same either way.}
    -> END
}
{
- tired:
    CHRIS: {~You look worse than my crossword. Go home and sleep.|I'd offer you coffee, but I think you need a bed.}
- sky == "storm":
    CHRIS: {~The lights went out for a second. I lost my place in the crossword.|That's some storm. Sit down till it passes.}
- raining():
    CHRIS: {~Keep the rain off my newspaper, please. I'm nearly done.|It's wet out there. Hang your coat up and sit down.}
- snowing():
    CHRIS: {~Knock the snow off, would you? I'm the one who mops.|They said two inches. That looks like six to me.}
- bitter():
    CHRIS: {~Shut that door, please. The ink's freezing in my pen.|It's too cold for people out there. Come in.}
- sweltering():
    CHRIS: {~I've got the fan pointed at me, but I'll share it.|It's hot enough to curl my newspaper. Have a cold one.}
- bar_with != "":
    CHRIS: {~Kasia's got that end, and I've got this one.|It's packed, but there's room for you here.|The crossword's losing tonight. I haven't sat down since six.}
- else:
    CHRIS: {~Kasia's back {kasia_back}. Until then, you've got me.|Have a seat. I'm stuck on nine down anyway.|Good, a customer. I was about to start talking to the machines.}
}
-> END

=== chris_stool ===
~ met += chris
# plate: kasia_bar
# pose: chris_neutral
CHRIS: {~Sit down. Are you any good with words?|What can I get you? I've got all the time in the world.|Pull up a stool. The crossword's winning.}
-> talk

// You asked Kasia for him. The first time you ever see him, he says who he is.
= asked
~ talking_to = "chris"
~ met += chris
# pose: chris_neutral
{chris_walk_in == 0 && asked == 1:
    CHRIS: I'm Chris. I help out on the busy nights, and cover when she's off.
- else:
    CHRIS: {~You asked for me? Good. I'm stuck on nine down.|What can I do for you?|That's a first. They usually ask for Kasia.}
}
-> talk

= talk
+ {bar_with != ""} [Ask for Kasia.]
    # pose: chris_laugh
    CHRIS: Kasia! Somebody down here wants the boss.
    -> stool.asked
+ {bar_with == ""} [Ask when Kasia's back.]
    # pose: chris_neutral
    CHRIS: She's back {kasia_back}.
    CHRIS: She says she rests on her days off. I don't believe her.
    -> talk
+ [Help him with the crossword.]
    -> crossword
// He writes a payment in her book, but he never opens a page (Mike, 2026-12-19).
+ {book > 0} [Ask about your page in the book.]
    -> page
+ {book == 0} [Ask about the book.]
    # pose: chris_neutral
    CHRIS: That's Kasia's book. She's the only one who puts people on it.
    CHRIS: If you're short, {bar_with == "":come back when she's in|ask for her, she's right there}.
    -> talk
+ [Ask what the regulars are saying.]
    -> regulars
+ [Nurse a beer.]
    ~ nursing_beer = true
    -> END
+ [Get up from the stool. #back]
    # pose: chris_neutral
    CHRIS: {~I'll be right here with nine down.|Shout if you think of a word.|Take your time. I'm not going anywhere.}
    -> END

= crossword
# pose: chris_stuck
{shuffle:
- CHRIS: Six letters, "lake vessel". I had "bottle", but it doesn't fit the down.
  CHRIS: Barges? No, that's more than one. I'll leave it.
- CHRIS: Five letters, "stays put". I wrote "Chris". Kasia says that's cheating.
- CHRIS: Seven letters, "late arrival". I keep thinking of my brother-in-law.
- CHRIS: I finished one in March. I've still got it on the refrigerator.
}
-> talk

= page
{bankroll < book:
    # pose: chris_neutral
    CHRIS: It says ${book} here, in her handwriting. She'll wait, but she won't forget.
    -> talk
}
# pose: chris_neutral
CHRIS: It says ${book} here. I can take it and write it in for her.
+ [Settle your debt. (-${book})]
    ~ repay(book)
    # insert: kasia_ledger
    CHRIS: There, paid in full. I wrote it neatly, because she checks.
    -> talk
+ [Tell him you'll pay Kasia yourself.]
    CHRIS: That's fine by me. It's less writing.
    -> talk

= regulars
# pose: chris_laugh
{shuffle:
- CHRIS: They're all saying the ballclub needs a new pitcher. They said it last year.
- CHRIS: Somebody's nephew got on at the mill. They bought him a beer for it.
- CHRIS: One of them parked in front of the hydrant. He's calling it a short visit.
}
-> talk

=== chris_goodbye ===
~ met += chris
# plate: kasia_bar
# pose: chris_laugh
CHRIS: {~Take care{bar_with == "":. I'll tell Kasia you were in|, and watch your step out there}.|See you. If you think of nine down, come back.|Mind the curb. I've tripped on it twice this year.}
-> END

=== chris_closes ===
~ met += chris
# plate: kasia_bar_night_closed
# pose: chris_neutral
Chris folds his newspaper and puts the last chair up.
CHRIS: {~That's closing time. Kasia likes the lights off when she says so.|Time to lock up. The crossword beat me again.}
-> END


// Kasia's book (Mike, 2026-10-28): from the stool, not the machine (Mike, 2026-12-14: she only
// talks when you walk in, sit with her, or leave). Broke with nothing owed, she offers her
// credit; up enough to cover your page, you can square it. Both go back to the talk.
=== kasias_book ===
-> END

= credit
{just_paid: -> credit_after_paying}
{turned_down_book: -> credit_again}
# pose: kasia_stern
KASIA: Did the machine clean you out? It happens to the regulars too.
# pose: kasia_neutral
KASIA: I'll put you on the book for ${book_limit}.
KASIA: There's no interest and no due date. Pay me back when you can.
-> credit_choice

// Just paid her back on this stool, and you want it again (Mike, 2026-12-15).
= credit_after_paying
# pose: kasia_joke
KASIA: Need it again already? Your page is still here.
# pose: kasia_neutral
KASIA: I'll put you on the book for ${book_limit}, same as before.
-> credit_choice

= credit_again
# pose: kasia_neutral
KASIA: My offer's still good. I can put ${book_limit} on the book for you.
-> credit_choice

= credit_choice
+ [Put it on the book. (+${book_limit}, owed)]
    ~ borrow(book_limit)
    // Back on the stool in the same scene: keep its choices true to the book now (the code
    // brings bankroll and book up to date).
    ~ broke = false
    ~ kasia_heard_book = 1
    ~ just_borrowed = true
    ~ just_paid = false
    # insert: kasia_ledger
    KASIA: Your tab's in the book. The book never forgets. Neither do I.
    -> stool.talk
+ [Shake your head.]
    ~ turned_down_book = true
    KASIA: Suit yourself. The offer stands.
    -> stool.talk

= settle_up
# pose: kasia_neutral
{just_borrowed:
    KASIA: Changed your mind already? You can pay it back now, no harm done.
- else:
    KASIA: You've got cash again. Your page in the book is still open, though.
}
+ [Settle your debt. (-${book})]
    ~ repay(book)
    ~ just_paid = true
    ~ just_borrowed = false
    # insert: kasia_ledger
    KASIA: That makes us even.
    KASIA: I'll keep your page, in case you ever need it again.
    -> stool.talk
+ [Tell her you'll pay it tomorrow.]
    # pose: kasia_joke
    KASIA: Tomorrow. That's everybody's favorite day of the week.
    -> stool.talk


// Stepping back outside (Mike, 2026-12-14): her word as you go. Night one, the regulars'
// storm talk, which comes true: the day after the arrival always rains (Forecast.RainyDay).
// After that, a plain goodbye that doesn't mention storms, rain or snow, since by then the storms
// are here; the lake wind is fine, weather has no wind (Mike, 2026-12-17; lines proposed, Claude).
=== kasia_goodbye ===
# plate: kasia_bar
# pose: kasia_neutral
{day == 1:
    KASIA: The regulars say big storms are coming tomorrow. For once, I believe them.
- else:
    KASIA: {~The lake wind's coming up. Walk back quick.|Your stool will be here tomorrow. It's not going anywhere.|See you. Mind the curb out front, it's higher than it looks.|Take it easy out there.|Come back when you're bored. You know where to find me.|Go on. The machines will miss you more than I will.}
}
-> END


// The coupons (A1.3), one of her two jobs: offered once, when you walk in after night one.
// Say no and it waits for you on her stool, "Ask about the errand" (Mike, 2026-12-15).
// Taking the box opens Millstone Lanes; it's yours to carry until you meet Juan.
=== coupon_job ===
# plate: kasia_bar_night
~ offered_coupons = true
# pose: kasia_asks
KASIA: Looking to get to know the town?
KASIA: I have an errand I need someone to run. Interested?
-> choose

// From the stool, once you've said no.
= again
# pose: kasia_neutral
KASIA: The errand? It's still yours if you want it.
-> choose

= choose
+ [Ask what the errand is.]
    -> the_box
+ [Tell her you came to play.]
    # pose: kasia_joke
    KASIA: The machines it is. Ask me at the bar if you change your mind.
    -> END

= the_box
# pose: kasia_neutral
KASIA: I've got a box of drink coupons for Juan's Tuesday league.
KASIA: They're good here, and the drinks are on me.
KASIA: Take them to Millstone Lanes, up the block. Follow the big bowling pin.
+ [Tuck the box under your arm.]
    ~ items += coupon_box
    # pose: kasia_joke
    KASIA: Keep that out of sight. My regulars would start a league by Friday.
    -> END
+ [Tell her you came to play.]
    KASIA: The box will keep. Ask me about it when you're ready.
    -> END


// The bar-back shift (A1.3), her other job: offered when you walk in once Juan has his box.
// She books you for tomorrow night, eight till close, sixty cash (Mike, 2026-12-13). On the
// night, the bar has "Tie on the apron" from 7:30 to 9:00 (bar_back_shift).
=== bar_back_job ===
# plate: kasia_bar_night
{offered_bar_back: -> again}
~ offered_bar_back = true
# pose: kasia_asks
KASIA: Juan got his box, thanks to you.
KASIA: Now I need another pair of hands, because mine are full.
# pose: kasia_neutral
KASIA: It's a bar-back shift: hauling cases, filling ice, washing glasses.
KASIA: Tomorrow night, eight o'clock till close. It pays sixty, cash.
-> take_it

= again
# pose: kasia_neutral
KASIA: The shift's still yours if you want it. Tomorrow night, eight till close.
-> take_it

= take_it
+ [Tell her you'll be there at eight.]
    ~ bar_back_day = shift_day
    # pose: kasia_joke
    KASIA: Good. Wear shoes you don't mind getting wet.
    -> END
+ [Tell her you came to play.]
    # pose: kasia_joke
    KASIA: Machines first, then. The ice will wait. It's ice.
    -> END


// A booked night that came and went without you: she has a word and books you again for
// tomorrow night. Each miss leans flaky; the job is never taken away, as the back room waits on it.
=== bar_back_missed ===
~ bar_back_misses += 1
~ lean("flaky")
~ bar_back_day = shift_day
# plate: kasia_bar_night
# pose: kasia_stern
{bar_back_misses > 1:
    KASIA: That's another shift you didn't show up for. I'm counting.
- else:
    KASIA: You were due at eight, and the ice didn't fill itself.
}
# pose: kasia_neutral
KASIA: I'll put you down for tomorrow night instead. Eight o'clock, till close.
-> END


// The booked night: "Tie on the apron" at the bar. The shift runs till she closes.
=== bar_back_shift ===
# plate: kasia_bar_night
# pose: kasia_neutral
KASIA: There you are. The apron's yours, and the cases are in the basement.
# pose: none
Cases up from the basement. Ice into the well. Glasses, glasses.
# pose: kasia_joke
KASIA: You lift like a mill kid. That's a compliment.
# pose: none
Near close, a regular climbs off his stool. Something hits the floor.
# insert: kasia_wallet
A fat wallet, half under the rail. He's already at the door.
* [Run it out to him on the sidewalk.]
    ~ lean("straight")
    ~ lean("flaky")
    # pose: none
    He takes it without looking at you. The ice well's half melted.
    # pose: kasia_stern
    KASIA: That was Stan. I'd have kept it behind the bar for him.
    KASIA: Now the ice, please, before it all melts.
    -> paid
* [Thumb out two twenties, then hand Kasia the wallet. (+$40)]
    ~ earn(40)
    ~ kept_wallet = true
    ~ lean("crooked")
    ~ lean("reliable")
    # pose: kasia_neutral
    KASIA: That's Stan's. I'll keep it behind the till for him.
    KASIA: And you never left the ice. Good.
    -> paid

= paid
~ work(60, shift_hours)
~ did_bar_back = true
// After close: the room's empty and the chairs are up (Mike, 2026-12-18).
# plate: kasia_bar_night_closed
# pose: kasia_neutral
KASIA: Here's your sixty. You showed up and didn't break anything.
-> END


// Both jobs done: once, as you walk in, Kasia nods you toward the back door (A1.3).
=== back_room_invite ===
~ back_room_open = true
# plate: kasia_bar_night
# pose: kasia_neutral
KASIA: You took the box to Juan, and you worked a shift on the ice.
KASIA: You keep showing up. I notice that.
# pose: kasia_asks
KASIA: There's a game through the back door. Rosa deals it.
KASIA: She deals Wednesday to Sunday nights. Mind her.
-> wedding_ask.first


// Kasia's wedding (A1.4): she asks in the same talk as the back door. A no, or a booked
// Saturday you don't show up for, leaves one more chance: she asks again on a later day, or
// rebooks (Mike, 2026-11-06). The second no or no-show and the wedding's over without you.
=== wedding_ask ===
# plate: kasia_bar_night
# pose: kasia_asks
KASIA: Another wedding's booked the hall. I'm still short a pair of hands.
-> ask

= first
# pose: kasia_neutral
KASIA: The mill foreman's daughter is getting married upstairs on Saturday.
KASIA: I'm short a pair of hands.
-> ask

= ask
~ wedding_asked_day = day
KASIA: It pays eighty, cash, plus whatever tips you make.
KASIA: It's Saturday night, starting at six o'clock.
+ [Say you'll be there.]
    ~ wedding_day = next_saturday
    # pose: kasia_joke
    KASIA: Wear shoes you can stand in. The polka goes till one.
    -> END
+ [Tell her weddings aren't your thing.]
    ~ wedding_misses += 1
    {wedding_misses >= 2:
        ~ wedding_over = true
        # pose: kasia_joke
        KASIA: I'll ask my cousin's kid, then. He breaks glasses, but he says yes.
    - else:
        # pose: kasia_neutral
        KASIA: Suit yourself. Mill families get married a lot, so there'll be others.
    }
    -> END


// Walking in after a booked Saturday came and went without you.
=== wedding_missed ===
~ wedding_day = 0
~ wedding_misses += 1
~ lean("flaky")
# plate: kasia_bar_night
# pose: kasia_stern
KASIA: Saturday came, and so did the wedding. You didn't.
{wedding_misses >= 2:
    ~ wedding_over = true
    # pose: kasia_neutral
    KASIA: I hired my cousin's kid instead. He broke four glasses, and I'm keeping him.
    -> END
}
# pose: kasia_neutral
KASIA: Another family's booked the hall, so I'll give you one more try.
-> wedding_ask.ask


// THE WEDDING (A1.4): the hall upstairs, Saturday night, a Backwater mill family's reception.
// You work it as server (more tips) or busser (you overhear more). Mid-shift Kasia brings a
// dance offer from the opposite sex to the register box. Take it keenly or plainly, say you're
// on the clock, or look past them at the other one: only that brings the same-sex offer, which
// Kasia carries quietly (Mike, 2026-11-06). With no answer on the register, both at once.
// Saying no costs nothing. The shift runs till about one.
=== wedding ===
# plate: kasia_wedding_night
String lights over the beams. A polka band tuning up by the cake.
# pose: kasia_neutral
KASIA: There are two jobs tonight: carrying plates or busing tables.
KASIA: Plates tip better, but the bus tub hears more.
* [Take the tray.]
    ~ wedding_role = "server"
    # pose: none
    Pierogi, kielbasa, a tray of beers. Again. Again.
    An aunt tucks a five in your apron. Then another.
* [Take the bus tub.]
    ~ wedding_role = "busser"
    # pose: none
    Plates, bones, napkins. The tub fills faster than the floor clears.
    At table six, two mill uncles, louder than they think.
    UNCLE: He kept his job when the line went automatic.
    OTHER UNCLE: Must be nice. Some of us got a handshake and a ham.
    UNCLE: Took Marge to the Starflare for our twenty-fifth. The owner poured the coffee himself.
    OTHER UNCLE: It's half empty on a Saturday now, but he still pours it.
    By the window, somebody's grandpa squints toward the Bridges.
    GRANDPA: Bridgehead's got the worst machines in town.
    GRANDPA: Fella behind that counter bought a building the year of the vote.
    GRANDPA: Backwater voted no. He rings up gas these days.
- Toasts. A first dance. The band finds its second wind. # pose: none
{
- register_box == "mr": -> offer("maid_of_honor")
- register_box == "ms": -> offer("brides_brother")
- else: -> both
}

= offer(who)
# pose: kasia_asks
{who == "maid_of_honor":
    KASIA: The maid of honor asked if you'd dance. I'll cover your tables.
    Over by the cake table. # pose: maid_of_honor_neutral
- else:
    KASIA: The bride's brother asked if you'd dance. I'll cover your tables.
    Over by the cake table. # pose: brides_brother_neutral
}
+ [Have your apron off before Kasia finishes.]
    ~ dance_keen = true
    -> dance(who, false)
+ [Untie your apron.]
    -> dance(who, false)
+ [Look past {who == "maid_of_honor":her at the bride's brother|him at the maid of honor}.]
    # pose: kasia_neutral
    KASIA: I'll tell {who == "maid_of_honor":her|him} you're on the clock.
    {who == "maid_of_honor":
        -> quiet_offer("brides_brother")
    - else:
        -> quiet_offer("maid_of_honor")
    }
+ [Tell Kasia you're on the clock.]
    # pose: kasia_neutral
    KASIA: I'll tell {who == "maid_of_honor":her|him} you're on the clock.
    -> finish

// The same-sex offer, only if you looked past the first one at them. The asker went through
// Kasia so nobody else would hear, and she keeps it that way, whatever you say.
= quiet_offer(who)
# pose: none
Another tray, another round of toasts. Kasia finds you by the coffee urn.
# pose: kasia_neutral
{who == "maid_of_honor":
    KASIA: The maid of honor asked me to ask you, quietly.
- else:
    KASIA: The bride's brother asked me to ask you, quietly.
}
KASIA: Would you dance? Yes or no, it stays with me.
{who == "maid_of_honor":
    Over by the cake table. # pose: maid_of_honor_neutral
- else:
    Over by the cake table. # pose: brides_brother_neutral
}
+ [Have your apron off before Kasia finishes.]
    ~ dance_keen = true
    -> dance(who, true)
+ [Untie your apron.]
    -> dance(who, true)
+ [Tell Kasia you're on the clock.]
    -> quiet_no(who)
+ [Tell Kasia you're not that kind of {register_box == "ms":gal|guy}.]
    -> quiet_no(who)

= quiet_no(who)
# pose: kasia_neutral
KASIA: Fair enough. I'll tell {who == "maid_of_honor":her|him} you're on the clock.
-> finish

= both
# pose: kasia_asks
KASIA: The maid of honor and the bride's brother both asked if you'd dance.
KASIA: I'll cover your tables.
+ [Dance with the maid of honor.]
    -> dance("maid_of_honor", false)
+ [Dance with the bride's brother.]
    -> dance("brides_brother", false)
+ [Tell Kasia you're on the clock.]
    -> finish

= dance(who, quiet)
~ danced_with = who
{
- quiet && who == "maid_of_honor":
    MAID OF HONOR: I asked Kasia to ask you. It was easier that way. # pose: maid_of_honor_hand_out
- quiet:
    BRIDE'S BROTHER: I asked Kasia to ask you. It was easier that way. # pose: brides_brother_hand_out
- who == "maid_of_honor":
    MAID OF HONOR: I don't really dance. Nobody up here does. # pose: maid_of_honor_hand_out
- else:
    BRIDE'S BROTHER: I don't really dance. Nobody up here does. # pose: brides_brother_hand_out
}
# pose: none
{quiet:
    One slow song, near the edge of the floor. Nobody looks twice.
- else:
    One slow song. The string lights sway when the floor does.
}
The song ends.
{
- quiet && who == "maid_of_honor":
    MAID OF HONOR: Thanks. I wasn't sure anybody would say yes. # pose: maid_of_honor_neutral
- quiet:
    BRIDE'S BROTHER: Thanks. I wasn't sure anybody would say yes. # pose: brides_brother_neutral
- who == "maid_of_honor":
    MAID OF HONOR: Thanks. You didn't step on me once. # pose: maid_of_honor_neutral
- else:
    BRIDE'S BROTHER: Thanks. You didn't step on me once. # pose: brides_brother_neutral
}
# pose: none
The band kicks back into a polka.
-> finish

= finish
~ worked_wedding = true
~ wedding_over = true
# pose: none
One o'clock. Chairs up. The bride's asleep with her shoes in her lap.
# pose: kasia_neutral
{wedding_role == "server":
    ~ work(120, 25 - hour)
    KASIA: That's eighty from me and forty in tips. The family says thank you.
- else:
    ~ work(95, 25 - hour)
    KASIA: That's eighty from me and fifteen in tips. The family says thank you.
}
# pose: kasia_joke
KASIA: Go get some sleep. That's what Sundays are for.
-> END


// THE MORNINGS: the steady job (Mike, 2026-12-13), stocking the bar before the doors open. She
// offers it the first time you walk in on a day after she's sent you through the back door. Lines
// drafted (Claude, 2026-12-18), but for "I've got nights covered..." (Mike, 2026-12-19).
=== mornings_offer ===
~ offered_mornings = true
# plate: kasia_bar
# pose: kasia_asks
KASIA: Have you got a minute? There's a steady job going, if you want one.
KASIA: I've got nights covered, but I could use more help in the mornings.
# pose: kasia_neutral
KASIA: It's stocking the bar before I open, from eight o'clock till noon.
KASIA: It pays ${morning_pay} a morning, cash. Come in half asleep and it's ${morning_pay_tired}.
KASIA: You can have up to three mornings a week. You pick which.
+ [Pick your mornings.]
    -> mornings_days
+ [Tell her you don't do mornings.]
    # pose: kasia_joke
    KASIA: Nobody does. That's why I asked. Find me here if you change your mind.
    -> END

// From the stool: you said no, you gave them up, or she gave them away.
=== mornings_ask ===
{mornings_lost:
    # pose: kasia_stern
    KASIA: I gave those mornings to my cousin's kid, because he was here.
    # pose: kasia_joke
    KASIA: He's broken six glasses since. You can have them back.
    ~ mornings_lost = false
- else:
    # pose: kasia_neutral
    KASIA: The mornings? They're still yours if you want them. Eight till noon.
}
-> mornings_days

// Your week, a day at a time, up to three. What you pick starts with the next morning.
=== mornings_days ===
# pose: kasia_neutral
KASIA: Which mornings do you want? Three's the most I can give you.
-> pick

= pick
+ {mornings !? monday && LIST_COUNT(mornings) < 3} [Take Mondays.]
    ~ mornings += monday
    -> pick
+ {mornings !? tuesday && LIST_COUNT(mornings) < 3} [Take Tuesdays.]
    ~ mornings += tuesday
    -> pick
+ {mornings !? wednesday && LIST_COUNT(mornings) < 3} [Take Wednesdays.]
    ~ mornings += wednesday
    -> pick
+ {mornings !? thursday && LIST_COUNT(mornings) < 3} [Take Thursdays.]
    ~ mornings += thursday
    -> pick
+ {mornings !? friday && LIST_COUNT(mornings) < 3} [Take Fridays.]
    ~ mornings += friday
    -> pick
+ {mornings !? saturday && LIST_COUNT(mornings) < 3} [Take Saturdays.]
    ~ mornings += saturday
    -> pick
+ {mornings !? sunday && LIST_COUNT(mornings) < 3} [Take Sundays.]
    ~ mornings += sunday
    -> pick
+ {mornings ? monday} [Drop Mondays.]
    ~ mornings -= monday
    -> pick
+ {mornings ? tuesday} [Drop Tuesdays.]
    ~ mornings -= tuesday
    -> pick
+ {mornings ? wednesday} [Drop Wednesdays.]
    ~ mornings -= wednesday
    -> pick
+ {mornings ? thursday} [Drop Thursdays.]
    ~ mornings -= thursday
    -> pick
+ {mornings ? friday} [Drop Fridays.]
    ~ mornings -= friday
    -> pick
+ {mornings ? saturday} [Drop Saturdays.]
    ~ mornings -= saturday
    -> pick
+ {mornings ? sunday} [Drop Sundays.]
    ~ mornings -= sunday
    -> pick
+ {LIST_COUNT(mornings) > 0} [Shake on it.]
    // Today's morning is behind you: she's open.
    ~ mornings_checked = shift_day - 1
    ~ mornings_missed = 0
    KASIA: That's {LIST_COUNT(mornings) == 1:one morning|{LIST_COUNT(mornings) == 2:two mornings|three mornings}} a week. Be here at eight.
    KASIA: The door will be locked, so knock. Miss one and there's no pay for it.
    -> END
+ {LIST_COUNT(mornings) == 0} [Tell her no mornings for now.]
    # pose: kasia_neutral
    KASIA: All right. You know where I am if you want them.
    -> END


// Walking in after a morning, or more, that you didn't show up for. Three in a row and they're gone.
=== mornings_skipped ===
# plate: kasia_bar
~ lean_flaky(mornings_just_missed)
~ mornings_missed += mornings_just_missed
~ mornings_just_missed = 0
~ mornings_checked = shift_day - 1
# pose: kasia_stern
{
- mornings_missed >= 3:
    ~ mornings = ()
    ~ mornings_missed = 0
    ~ mornings_lost = true
    KASIA: That's three mornings in a row. I stocked every one of them myself.
    KASIA: I've given them to my cousin's kid. Ask me if you want them back.
- mornings_missed == 2:
    KASIA: That's two mornings you've missed now. I can't stock a bar with two.
    KASIA: Miss the next one and I'll give them to somebody else.
- else:
    KASIA: I had cases on the sidewalk at eight, and nobody to carry them.
    # pose: kasia_neutral
    KASIA: You don't get paid for the ones you miss. Come to the next one.
}
-> END


// A morning: you knock, stock the bar, and finish as she opens. The first is a short event, and so
// is every third one after while her pool lasts; the rest pay out in a panel with a line of flavour.
=== morning_shift ===
# plate: kasia_bar
~ mornings_checked = day
{mornings_just_missed > 0:
    ~ lean_flaky(mornings_just_missed)
    # pose: kasia_stern
    KASIA: You weren't here last time, and those cases didn't carry themselves.
    # pose: kasia_neutral
    KASIA: You're here now, so let's get going.
- else:
    # pose: kasia_neutral
    {mornings_worked == 0:
        KASIA: You knocked. Good. The last kid I hired stood out there till nine.
        KASIA: Cases come up from the basement. Anything empty goes out back.
    - else:
        KASIA: {~Morning. The truck's early and the coffee's late.|Come in. Mind the mop bucket.|There you are. Start with the coolers, please.}
    }
}
~ mornings_just_missed = 0
~ mornings_missed = 0
{tired:
    # pose: kasia_stern
    KASIA: You haven't been to bed, have you? Then it's ${morning_pay_tired} today.
}
{
- mornings_worked == 0: -> driver
- mornings_worked == 3: -> stan
- mornings_worked == 6: -> bottles
}
# pose: none
{shuffle:
- Cases up, empties down. The mill whistle goes, and nobody walks past.
- You fill the coolers. Upstairs, somebody's stacking chairs in the hall.
- Kasia checks the machines one by one, and bets a dollar on none of them.
- The kitchen smells of onions by ten. By eleven you've stopped noticing.
}
-> paid(0)

// The first morning. The delivery's a case short, and it's the driver who'd pay for it.
= driver
# pose: none
The beer truck backs up. You count nineteen cases. The sheet says twenty.
DRIVER: I must've left one at the last stop. They take it out of my check.
DRIVER: Just sign for the twenty, would you? I'll bring it Thursday.
+ [Sign for twenty.]
    ~ lean("soft")
    ~ lean("crooked")
    DRIVER: You're all right. Thursday, I promise.
    # pose: kasia_stern
    KASIA: This says twenty. I count nineteen.
    # pose: kasia_neutral
    KASIA: That's Len. He'll bring it. Next time, ask me before you sign my name.
+ [Write down nineteen.]
    ~ lean("straight")
    ~ lean("ruthless")
    He looks at the number, then at you. He drives off without the radio on.
    # pose: kasia_neutral
    KASIA: Nineteen. That's what I count too.
    KASIA: Len's got three kids. I'll call his boss and say it was me.
- -> paid(0)

// Stan, whose wallet it was in the bar-back shift, two hours early.
= stan
# pose: none
Ten o'clock. Somebody tries the door, then knocks. It's Stan, in his good coat.
STAN: I know she's not open. It's just quiet at my place.
+ [Let him sit while you work.]
    ~ lean("generous")
    ~ lean("flaky")
    He takes his stool and tells you about the mill. The coolers wait.
    # pose: kasia_neutral
    KASIA: You're two coolers behind, and I've got a customer at ten in the morning.
    # pose: kasia_joke
    KASIA: Put some coffee on for him. He'll only tell you how to stack.
+ [Tell him she opens at noon.]
    ~ lean("reliable")
    ~ lean("tight")
    He nods and stands under the awning. He's still there at noon.
    # pose: kasia_neutral
    KASIA: The coolers are full, and the floor's done. That's a good morning's work.
    KASIA: Stan's been out there two hours, though. I'd have let him in.
- -> paid(0)

// A dropped case, and nobody saw.
= bottles
# pose: none
On the basement stairs a case slips. Four bottles break. Nobody's around.
+ [Tell her to take it out of your pay. (-$12)]
    ~ lean("straight")
    # pose: kasia_neutral
    KASIA: That's twelve dollars, then. Everybody drops one. Not everybody tells me.
    -> paid(12)
+ [Sweep it up and say nothing.]
    ~ lean("crooked")
    ~ lean("tight")
    # pose: kasia_neutral
    KASIA: I'm four bottles short this week. I'll have to talk to Len.
    -> paid(0)

= paid(less)
{tired:
    ~ work_minutes(morning_pay_tired - less, shift_minutes)
- else:
    ~ work_minutes(morning_pay - less, shift_minutes)
}
~ mornings_worked += 1
# pose: kasia_neutral
KASIA: {~That's noon. Here's your pay.|That's the door open. Here's your money.|Noon already. This is yours.}
{tired:
    KASIA: Now go home and sleep, please. You're scaring the regulars.
}
-> END


// KASIA'S BACK ROOM: night, one lamp. Rosa deals blackjack, a dollar to fifty.
// Walking in: the first time, you meet her.
=== back_room ===
# plate: kasia_backroom_night
{met ? rosa: -> again}
~ met += rosa
One lamp over green felt. Folding chairs. Beer cases to the ceiling.
# insert: kasia_meeting_sign
The door swings shut behind you.
# pose: rosa_neutral
ROSA: You're Kasia's friend. Sit down.
ROSA: It's a dollar minimum and fifty maximum.
ROSA: I deal the rules as written. Ask, and I'll tell you them.
-> END

= again
# pose: rosa_neutral
ROSA: {~The seat's open.|The rules are the same as last time.|It's a dollar minimum, fifty maximum.}
-> END


// Your first hand at her table: a practice hand on the house, played over the table so you
// see the cards. She coaches it, and each "# point:" line is an instruction: you press that
// button for real (BlackjackControls names them). Your eighteen against her ace, a six under it,
// so the insurance she has you take loses: she shows how it works and leaves the call to you.
=== rosa_first_hand ===
# pose: rosa_neutral
ROSA: Your first hand is practice, on the house. No money changes hands.
ROSA: Deal yourself in. # point: deal
ROSA: You have eighteen. I have an ace, face up.
ROSA: With an ace up, the rules say I offer insurance.
# pose: rosa_teaching
ROSA: It's a side bet, half your bet, that I have blackjack.
ROSA: If I do, it pays two to one. Your hand still loses.
ROSA: Take it this time, so you see how it works. # point: insurance
# pose: rosa_neutral
ROSA: Now your hand: eighteen against an ace. Stand on it. # point: stand
ROSA: There's a six under the ace. No blackjack, so the insurance is gone.
ROSA: That's seventeen, and I stand on seventeen. Your eighteen wins.
# pose: rosa_teaching
ROSA: With an ace up, the house makes blackjack under a third of the time.
# pose: rosa_one_finger
ROSA: Whether you take insurance is your call, every time.
# pose: rosa_neutral
ROSA: That's the practice done. From here on it's your money.
ROSA: Place your bet.
~ sat_with_rosa = true
-> END


// Getting up from her table: a break point.
=== rosa_get_up ===
# plate: kasia_backroom_night
# pose: rosa_neutral
{
- broke: ROSA: Kasia keeps the book, not me.
- sitting_net >= 50: ROSA: You're getting up ahead. Most people can't.
- else: ROSA: {~The game will be here next time.|Push your chair in on your way out.|The rules will be the same next time.}
}
-> END


// A stool at the bar, any time she's open (Mike, 2026-12-14): Kasia comes over and talks. Like
// Dot's desk, the questions you haven't asked yet, each gone once asked and back when she has
// something new to say (kasia_*_news below), and what's new with the regulars. Talking moves no time.
=== stool ===
~ just_borrowed = false
~ just_paid = false
# plate: kasia_bar
# pose: kasia_neutral
KASIA: {~Pull up a stool. What's on your mind?|Sit down. The machines can wait a minute.|You look like you want to talk. I've got a minute.}
-> talk

// You asked Sam or Chris for her.
= asked
~ talking_to = "kasia"
~ just_borrowed = false
~ just_paid = false
# pose: kasia_neutral
KASIA: {~Here I am. What do you need?|You wanted me? Go ahead, I've got a minute.|I'm here. What's on your mind?}
-> talk

= talk
+ {kasia_tap_news() > kasia_heard_tap} [Ask how the Tap got started.]
    -> ask_tap
// The machines, the pull tabs and the book are always there to ask about (Mike, 2026-12-16).
+ [Ask about the poker machines.]
    -> ask_machines
+ [Ask about the pull tabs.]
    -> ask_tabs
+ {kasia_sign_news() > kasia_heard_sign} [Ask about the old sign on the back door.]
    -> ask_sign
+ {kasia_rosa_news() > kasia_heard_rosa} [Ask about Rosa.]
    -> ask_rosa
+ {kasia_juan_news() > kasia_heard_juan} [Ask about Juan.]
    -> ask_juan
// Her book is one question (Mike, 2026-12-15): off it, ask about it (broke, she offers to put
// you on it; otherwise she says how it works); on it, ask about your page, and settle up
// there when you can.
+ {book == 0} [Ask about the book.]
    -> ask_book
+ {book > 0} [Ask about your page in the book.]
    -> ask_book
+ {offered_coupons && items !? coupon_box && not (met ? juan)} [Ask about the errand.]
    -> coupon_job.again
// Her steady mornings: to take them up, get them back, or change your days.
+ {offered_mornings && LIST_COUNT(mornings) == 0 && not mornings_lost} [Ask about the mornings.]
    -> mornings_ask
+ {mornings_lost} [Ask for the mornings back.]
    -> mornings_ask
+ {LIST_COUNT(mornings) > 0} [Change your mornings.]
    -> mornings_days
+ [Ask what the regulars are saying.]
    -> regulars
// Two behind the bar on Friday and Saturday nights: you can always ask for the other one (Mike, 2026-12-19).
+ {bar_with == "sam"} [Ask for Sam.]
    # pose: kasia_joke
    KASIA: Sam! Somebody down here wants to be insulted.
    -> sam_stool.asked
+ {bar_with == "chris"} [Ask for Chris.]
    # pose: kasia_joke
    KASIA: Chris! Put the pencil down, you're wanted.
    -> chris_stool.asked
+ [Nurse a beer.]
    ~ nursing_beer = true
    -> END
+ [Get up from the stool. #back]
    # pose: kasia_neutral
    KASIA: {~Holler if you need me.|I'll be at the taps.|Your stool will keep.}
    -> END

= ask_tap
~ kasia_heard_tap = kasia_tap_news()
# pose: kasia_neutral
KASIA: My dad sold restaurant supply out of a van. He watched that mill gate.
KASIA: Three shifts a day walked past a block with no bar on it.
KASIA: So he bought this corner on credit and called it the Tap.
# pose: kasia_neutral
KASIA: My mother ran the kitchen and the books. The pierogi are hers.
-> talk

// The video poker along the bar: what night one told you, for whenever you want it again.
= ask_machines
# pose: kasia_joke
KASIA: That's video poker, licensed by the state. The sticker's right on the side.
# pose: kasia_neutral
KASIA: It's a dollar a hand. Keep the cards you like and draw the rest.
KASIA: A pair of jacks or better gets your dollar back.
KASIA: Bet all five if you're chasing a royal. It pays a lot more that way.
KASIA: They run honest. I check them myself every morning before I open.
-> talk

// Her pull tabs: how a box works, or, when a hundred's been cashed since you last asked and
// she's crossed it off the card (tabs_top_cashed, set by the Tap), that news.
= ask_tabs
{kasia_heard_tabs == 0 || kasia_tabs_news() <= kasia_heard_tabs:
    ~ kasia_heard_tabs = kasia_tabs_news()
    # pose: kasia_neutral
    KASIA: Every box comes sealed, with the winners already printed inside.
    KASIA: The prize card's on the mirror. I cross off the big ones when they go.
    KASIA: When the hundred's still up there and the box is light, people line up.
    # pose: kasia_joke
    KASIA: Strictly speaking, they're not legal. Nobody's ever minded a dollar ticket.
    KASIA: Besides, they're for charity. The Keep the Lights On charity.
- else:
    ~ kasia_heard_tabs = kasia_tabs_news()
    # pose: kasia_neutral
    KASIA: The hundred came out of the box. I crossed it off the card myself.
    KASIA: When a box runs out, I open a new one with a new hundred.
}
-> talk

// Once you're through the back door: the vote was counted in that room.
= ask_sign
~ kasia_heard_sign = kasia_sign_news()
# pose: kasia_neutral
KASIA: That's the mill local's sign. My dad rented them the room for meetings.
KASIA: Backwater voted no on table games back there. I was fifteen.
# pose: kasia_joke
KASIA: It's a card game now. Don't make anything of that.
-> talk

= ask_rosa
~ kasia_heard_rosa = kasia_rosa_news()
# pose: kasia_neutral
KASIA: Rosa deals Wednesday to Sunday. She's union, and that room was the local's.
KASIA: So I pay her properly. My dad would've wanted it that way.
-> talk

// Her settled line (kasia.md): a joke, and a message all the same.
= ask_juan
~ kasia_heard_juan = kasia_juan_news()
# pose: kasia_joke
KASIA: Tell Juan his Tuesday crowd owes me for the coupons.
KASIA: He'll know it's a joke. Tell him anyway.
-> talk

= ask_book
{
- book > 0 && bankroll >= book:
    -> kasias_book.settle_up
- book > 0:
    # pose: kasia_neutral
    KASIA: Your tab's in the book. The book never forgets. Neither do I.
    KASIA: There's no interest and no due date. I just remember.
    {broke:
        # pose: kasia_stern
        KASIA: Your page is still open, and I don't start a second one.
    }
- broke || just_paid:
    -> kasias_book.credit
- else:
    ~ kasia_heard_book = 1
    # pose: kasia_neutral
    KASIA: The book's where I keep the regulars' tabs. Every page is somebody.
    KASIA: If the machine ever cleans you out, I'll put you on it.
    KASIA: There's no interest and no due date. I just remember.
}
-> talk

= regulars
# pose: kasia_neutral
{shuffle:
- KASIA: They're arguing about the ballgame again. Nobody's ever won that argument.
- KASIA: The stacks still smoke, but it's a handful of men over there now.
- KASIA: That man's nursed the same beer since noon. He calls it pacing himself.
- KASIA: The cheese pierogi are going fast {tonight()}. The potato ones never do.
}
-> talk

// What Kasia has to say about each thing, as a number that goes up when it changes: 0 is
// nothing yet. Asking hears the current one (kasia_heard_*); the question is back when it's higher.
=== function kasia_tap_news() ===
~ return 1

// Her pull tabs: there from night one, and news again each time a hundred is cashed.
=== function kasia_tabs_news() ===
~ return 1 + tabs_top_cashed

// The sign, once she's let you through the back door; she doesn't talk about that room before.
=== function kasia_sign_news() ===
{back_room_open:
    ~ return 1
}
~ return 0

=== function kasia_rosa_news() ===
{back_room_open:
    ~ return 1
}
~ return 0

=== function kasia_juan_news() ===
{met ? juan:
    ~ return 1
}
~ return 0

// Your page, while you owe her.
