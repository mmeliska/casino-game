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
Dot turns the register around. The pen's on a chain.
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
{cant_sleep && met !? kasia: -> the_bar}
{ray_asking && has_envelope && not dot_warned_envelope: -> dot_envelope_warning}
{met ? pete && not dot_asked_after_gus: -> asks_after_him}
# pose: dot_neutral
{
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

= desk
+ [Lean on the desk and ask what's new.]
    -> news
+ [Head back out to the lot.]
    # pose: dot_neutral
    {
    - raining():
        DOT: Night, hon. Mind the puddles.
    - snowing():
        DOT: Night, hon. The lot's slick, so take small steps.
    - temperature <= 32:
        DOT: Night, hon. The steps are icy, so hold the rail.
    - else:
        DOT: Night, hon. Lock your door.
    }
    -> END

// Night one, sleepless: she points you at the bar down the block, and at your phone.
= the_bar
{asked_dot_about_bar: -> the_bar_again}
~ asked_dot_about_bar = true
# pose: dot_neutral
DOT: You can't sleep? That radiator's louder than it is warm.
DOT: The bar up the block? That's Kasia's Tap.
DOT: It's open till midnight, and later on weekends.
# pose: dot_story
DOT: It's cold beer and hot pierogi, and nobody asks your business.
# pose: dot_neutral
DOT: Check your phone, hon. The map will show you the way.
-> END

= the_bar_again
# pose: dot_neutral
DOT: That's Kasia's Tap, hon. You'll find it on your phone's map. Go on.
-> END

= news
{shuffle:
- # pose: dot_story
  DOT: Somebody left a single bowling shoe in room 3. It's been three years now.
- {dot_warns_bridge():
    # pose: dot_warning
    DOT: Don't carry your winnings over the Long Bridge before dawn, hon. No reason.
  - else:
    # pose: dot_neutral
    DOT: They say it'll rain tonight, or maybe tomorrow. They never know.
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


// Opening Raffy's envelope (A1.2), from your room, any time after he leaves it with you. The
// cash stays in the envelope: what happens to it is settled when Ray comes asking (A1.5).
// The drive is just a drive until then.
=== open_envelope ===
~ opened_envelope = true
# plate: motel_room
The flap gives on the second try. It was never sealed very well.
# insert: raffy_envelope_open
A couple hundreds, fifties and some twenties, under a rubber band.
You count twice. Two thousand even.
Under the cash, a small black thumb drive. No label.
# black
{day > 5:
    It's past Friday. Nobody's come for it.
- else:
    Hold this till Friday, he said. Don't open it.
}
-> END
