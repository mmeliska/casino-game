// MESSAGES: the texts people send to your phone (Mike, 2026-12-18). One function per text,
// `text_<id>`, named by its id in TextBook.cs, which works out the rest: who it's from, when it
// comes and whether it still should. It prints the words, which are kept as they came.
//
// An invitation has two more: `yes_<id>` and `no_<id>`, each printing two lines, what you can
// text back and what they say to that. What saying yes does is TextBook's.
//
// The rules are contacts.ink's: only read variables, no sequences or shuffles, at most 15 words a
// line. A text that comes again and again picks its words by `day`. Write to the voice sheets.
// A job is agreed in person, so a text never offers one you can take on the phone.
//
// Lines drafted (Claude, 2026-12-18).

// ---- Kasia: work you've said yes to ----

=== function text_shift_today()
You're on with me at eight tonight. The apron's behind the bar.

=== function text_shift_missed()
It's half past nine, and I'm hauling my own cases. Come see me.

=== function text_wedding_today()
The hall's set up and the cake's here. I need you at six.

=== function text_wedding_missed()
The wedding went fine, but I could have used your hands. Come see me.

=== function text_morning_tomorrow()
{
- day % 3 == 0: I've got you in the morning. It's eight o'clock, so knock loud.
- day % 3 == 1: The truck comes early tomorrow, so I'll need you at eight.
- else: Don't stay out too late. You're stocking for me at eight tomorrow.
}

=== function text_morning_missed()
{
- day % 2 == 0: I stocked the bar myself today. You don't get paid for the ones you miss.
- else: The cases sat on the sidewalk till nine this morning. Where were you?
}

// ---- Juan: the lanes ----

// A game with him, for nothing, some Thursdays once you've bowled a few.
=== function text_juan_game()
I've got a lane at eight tonight. Do you want to bowl one? No money.

=== function yes_juan_game()
I'll be there.
Good. I'll have the lights on.

=== function no_juan_game()
Not tonight.
Another time, then.

=== function text_juan_game_missed()
I held a lane till nine. Somebody else has it now.

// Chuy's team is short, once you've subbed before.
=== function text_league_sub()
Chuy's team is short one tonight. Can you be here by seven?

=== function yes_league_sub()
Tell Chuy I'm in.
Good. He's on lane four. It's three games.

=== function no_league_sub()
Can't tonight.
I'll find somebody.

=== function text_league_sub_missed()
Chuy's team bowled one short tonight. He was counting on you.

// The Starflare (A1.6): he tells you in person, so this only brings you in.
=== function text_juan_news()
Stop by the lanes when you can. There's a place I should tell you about.

// ---- Raffy: his payments, through Juan, then the last in person ----

=== function text_raffy_pays()
{
- raffy_stopped_paying: Juan said I could stop. I've still got one for you, at the Lanes.
- raffy_owes <= 100: This is the last of it. I'm at the Lanes. I wanna hand it over.
- raffy_owes >= 500: Hey, it's Raffy. I left something with Juan for you. It's a start.
- else: Left another one with Juan. Can't talk, I've got three deliveries. Cool? Cool.
}

// ---- Rosa ----

=== function text_rosa_tonight()
I deal from six tonight. Bring what you learned, and leave the hunches at home.
