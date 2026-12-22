// NORTHLIGHT: the one story the game loads. Each place's scenes are an include, so every
// scene shares the same variables and the save holds one story state.
// Tags: #plate (background), #pose (portrait swap), #insert (close-up), #black (text on black)

INCLUDE slack_water.ink
INCLUDE kasias_tap.ink
INCLUDE millstone_lanes.ink
INCLUDE bridgehead.ink
INCLUDE the_flare.ink
INCLUDE envelope.ink
INCLUDE waiting.ink
INCLUDE contacts.ink
INCLUDE items.ink
INCLUDE jobs.ink
INCLUDE wallet.ink
INCLUDE messages.ink
INCLUDE objectives.ink

EXTERNAL spend(amount)
EXTERNAL earn(amount)
EXTERNAL borrow(amount)
EXTERNAL repay(amount)
EXTERNAL work(pay, hours)
EXTERNAL work_minutes(pay, minutes)
EXTERNAL lean(pole)
EXTERNAL owe_ray(amount)

// Everyone you've met, one list for the whole cast (Mike, 2026-12-03). The items are the
// characters' ids on the docs site (docs/data/story.js), so the code, the docs and the story
// all name a person the same way. A scene marks the meeting with `~ met += juan` as it opens and
// asks with `met ? juan` or `met !? juan`. A new character is one more name on this line;
// because these names are global in ink, no knot or stitch can share one.
LIST met = dot, kasia, rosa, mitch, juan, raffy, gus, stella, pete, jalen, chase, ray, wren, bennett, richard, mayor, vivian, tae, ed, kiran, troy, jeff, kristi, miles, felix, graham, sam, chris, doreen, curtis

// Everything you're carrying, one list (Mike, 2026-12-18): what the phone's Items shows, with no
// limit. A scene gives with `~ items += raffy_envelope`, takes with `-=` and asks with
// `items ? raffy_envelope` or `items !? raffy_envelope`. A new item is one more name here, its
// words in items.ink and its name and picture in ItemCatalog.cs. As with `met`, no knot or stitch
// can share a name.
LIST items = coupon_box, raffy_envelope, raffy_drive, raffy_helmet, urethane_ball, reactive_ball, bowling_shoes

// Set by the game before each scene.
VAR player_name = ""
VAR bankroll = 200
VAR book = 0
VAR broke = false
VAR sitting_net = 0
// The top prizes cashed out of Kasia's pull tabs, every box together (she crosses them off the card).
VAR tabs_top_cashed = 0
// The calendar: today's day number, the day number of the next Saturday after today (day 1 is
// a Monday), the hour, 0 to 23, and the slot of the day: "morning" (6:00 a.m. to noon),
// "afternoon" (to 6:00 p.m.), "evening" (to midnight) or "late_night" (to 6:00 a.m.), which
// belongs to the day before (Mike, 2026-12-13).
VAR day = 1
VAR next_saturday = 6
VAR hour = 20
VAR slot = "evening"
// Kept by the game: hours since you last woke, and whether the tired mark is showing (about 18
// hours). People can remark on it; it never changes the cards, the dice or the odds.
VAR hours_awake = 12
VAR tired = false
// The box on Dot's register (A1.1): "mr", "ms" or "none".
VAR register_box = "none"
// Who's in (Mike, 2026-12-19): Kasia at the bar and Dot at her desk, and when they're next on, as
// their stand-ins Sam, Chris, Doreen and Curtis say it ("at six", "tomorrow at noon"). Kept by the game (Rosters.cs).
VAR kasia_in = true
VAR kasia_back = "tomorrow"
// Friday and Saturday nights there are two behind the bar (Mike, 2026-12-19): who's alongside Kasia,
// "sam" or "chris", or "" when she isn't in or has it to herself; and who you're talking to on the stool.
VAR bar_with = ""
VAR talking_to = "kasia"
VAR dot_in = true
VAR dot_back = "at six"
// With Dot off, the desk is Curtis's rather than Doreen's.
VAR curtis_in = false
// The weather right now: the sky ("clear", "partly_cloudy", "cloudy", "rain", "storm" or
// "snow") and the temperature in °F. Snow only falls at 34° or colder, rain only above it.
// People notice it in their greetings: a storm, rain, snow, a bitter cold or a hot day, in that
// order, and otherwise their usual lines (Mike, 2026-11-25).
VAR sky = "clear"
VAR temperature = 60
// The forecast for the next daytime (today's before 6:00 a.m., else tomorrow's), as the TV gives
// it: the day's wettest sky if it rains, snows or storms, otherwise its sky at noon, and the
// high. It comes true (Mike, 2026-12-13).
VAR forecast_sky = "clear"
VAR forecast_high = 60
// Kept by the game (WaitPieces): the wait pieces you've had lately, newest last, and the
// once-only ones you've heard, as space-separated knot names. Scenes leave them alone.
VAR wait_recent = ""
VAR wait_heard = ""
// What the repeat jobs pay (Wages.cs, where they're tuned), pushed before every scene so a scene
// always pays what the phone's Jobs says: Kasia's mornings, rested and tired, and Juan's shift.
VAR morning_pay = 60
VAR morning_pay_tired = 40
VAR lane_shift_pay = 50

-> END

// Rain or a thunderstorm.
// "Tonight" or "today", for lines that can come at any hour (Mike, 2026-12-19).
=== function tonight() ===
{hour >= 17 || hour < 5:
    ~ return "tonight"
}
~ return "today"

=== function raining() ===
~ return sky == "rain" || sky == "storm"

=== function snowing() ===
~ return sky == "snow"

// Cold enough that people say so: 15° or colder.
=== function bitter() ===
~ return temperature <= 15

// A lean for each shift you didn't show up for.
=== function lean_flaky(times) ===
{times > 0:
    ~ lean("flaky")
    ~ lean_flaky(times - 1)
}

// Hot enough that people say so: 85° or warmer.
=== function sweltering() ===
~ return temperature >= 85
