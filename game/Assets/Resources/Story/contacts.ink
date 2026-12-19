// CONTACTS: what the phone's Contacts says about each person you've met, and where they're
// usually found (Mike, 2026-12-18). One function per person, `about_<id>`, named by their id in
// the `met` list. It prints what you know of them and returns the id of the place where they're
// found ("" if nowhere in particular); the game reads both when the phone opens.
//
// Rules (docs: writing.md, "Contacts"):
// - Only read variables. No `~` assignments and no sequences or shuffles ({~a|b}, {a|b}): they'd
//   move the story's counters every time the phone opens.
// - Facts only, each one something you've seen or been told, at most 15 words a line. Nothing
//   about hidden standing ("she likes you"), and nothing you haven't learned yet.
// - The first line is who they are as you first met them; later facts follow in story order,
//   and one that replaces an earlier one is written {flag: new|old}.
//
// Drafted from what each scene shows or says (Claude, 2026-12-18); to be checked against the voice
// sheets.

=== function about_dot()
Owns the Slack Water Motel, runs it, and fixes the ice machine.
{dot_paid_can: She handed your twenty back out of the coffee can when you were short.|{told_dot == "twenty": Your twenty went in her coffee can.}}
{dot_heard_lanes > 0: Her dad bowled Tuesdays at the Lanes, back before it was Millstone.}
{dot_told_flood: When the river flooded, she put everyone upstairs and charged nobody.}
{dot_heard_rocket >= 2: She hasn't crossed the Long Bridge in years.}
{office.night_desk > 0: Doreen sits the desk for her some afternoons, and two nights a week.}
{office.curtis_desk > 0: Curtis has the desk most nights, while Dot sleeps.}
{dot_asked_after_gus: She asked how the big fella in the red jacket is doing.}
~ return "slack-water"

=== function about_kasia()
Runs Kasia's Tap in Backwater. It was her dad's place before it was hers.
{kasia_heard_tap > 0: Her dad watched the mill gate, then bought the corner on credit.}
{kasia_heard_tabs > 0: She keeps pull tabs under the counter. Not strictly legal.|She keeps pull tabs under the counter, a dollar a ticket.}
{book > 0: You're on her book for ${book}. No interest, no due date.}
{did_bar_back: You've worked a bar-back shift for her.}
{back_room_open: She sent you through the back door to Rosa's game.}
{kasia_heard_sign > 0: The back room used to be where the mill local met.}
{worked_wedding: You worked a wedding upstairs for her.}
{sam_walk_in + chris_walk_in + sam_stool.asked + chris_stool.asked > 0: She's off Sundays and Wednesdays. Sam and Chris cover the bar between them.}
{LIST_COUNT(mornings) > 0: You stock the bar for her some mornings, before she opens.}
{mornings_lost: You missed three mornings in a row, and she gave them away.}
~ return "kasias-tap"

=== function about_rosa()
Deals blackjack in Kasia's back room, Wednesday to Sunday nights.
A dollar to fifty, by the rules as written.
{kasia_heard_rosa > 0: She's union. Kasia makes a point of paying her properly.}
~ return "kasias-tap"

=== function about_mitch()
Works the counter at Bridgehead Fuel & Food, the last stop before the Long Bridge.
~ return "bridgehead"

=== function about_juan()
Owns Millstone Lanes. Tuesday nights, the league has the place.
{saw_late_game: He runs a dice game out back after the last frame. He doesn't bet it.}
{rolled_with_juan: He takes a dollar of every ten a bet wins, for pinsetter parts.}
{sub_nights > 0: You've bowled for Chuy's team in the league.}
{lane_shifts_worked > 0: You've worked afternoons for him, on shoes and trash.}
{juan_told_flare: He's the one who told you about the Starflare.}
~ return "millstone-lanes"

=== function about_raffy()
A kid in a grey hoodie who bowls at the Lanes between bike deliveries.
His mom works doubles at the hospital.
{envelope_day > 0: He left an envelope with you to hold, and fifty dollars.}
{ray_asking && not found_raffy: Kasia says he's been sweeping lanes at Juan's with his hood up.}
{found_raffy: He took the envelope from Ray's car, and $450 of it for rent.}
{
- envelope_settled == "helped": You covered the missing $500 for him.
- envelope_settled == "lied": You told him Ray was paid. He wasn't.
- envelope_settled == "kept": You kept Ray's cash.
}
{gave_up_raffy: You told Ray where he was hiding.}
{raffy_stopped_paying: You told Juan that Raffy could stop paying you back.}
{raffy_paid_off && not raffy_stopped_paying: He paid you back, every dollar.|{raffy_owes > 0: He still owes you ${raffy_owes}.}}
{ray_named_you: Ray found him. Nobody has seen him since.}
{kasia_mom_called: His mother has called Kasia's looking for him.}
{ray_named_you:
    ~ return ""
}
~ return "millstone-lanes"

=== function about_gus()
Runs the Starflare, over the Long Bridge. It was his dad's place.
He wears a red dinner jacket.
{saw_notice: A past-due power notice sat on his desk.}
{saw_notice: He asked you not to mention it to Pete.}
{told_pete: You told Pete anyway.}
{gus_asked_after_dot: He asked you whether Dot, at the Slack Water, is all right.}
~ return "the-flare"

=== function about_pete()
Runs the pit at the Starflare. Wears a gold rocket pin.
He rates every player on a little card. Count everything, say nothing.
{told_pete: You told him about the power notice on Gus's desk.}
{pete_said_name: He calls you by your name now.}
~ return "the-flare"

=== function about_jalen()
Buses tables at the Starflare. Keeps a little black notebook by his tray.
A handheld game and a fat textbook sit beside it.
~ return "the-flare"

=== function about_ray()
A big, loud man looking for a kid with an envelope.
He says he's at the Starflare bar most nights.
{dot_warned_envelope: He came asking Dot about the envelope too.}
{envelope_settled == "returned": You gave him the cash. He counted it and said nothing.}
{gave_up_raffy: You told him where Raffy was hiding.}
{ray_named_you: He found out you lied, and put the envelope on your tab with interest.}
~ return "the-flare"

=== function about_jeff()
Works the desk at Millstone Lanes. He bowled there thirty years, until his knee went.
~ return "millstone-lanes"

=== function about_kristi()
Works the desk at Millstone Lanes. She guesses your shoe size.
~ return "millstone-lanes"

=== function about_sam()
Tends bar at Kasia's Tap, some of the shifts Kasia's off.
{sam_walk_in + sam_stool.asked > 0: Her name's Samantha, but she goes by Sam.}
She pokes fun at you every chance she gets.
{sam_stool.page > 0: She can take what you owe and write it in Kasia's book.}
~ return "kasias-tap"

=== function about_chris()
Tends bar at Kasia's Tap, some of the shifts Kasia's off.
{chris_walk_in + chris_stool.crossword > 0: He does the newspaper crossword between customers.}
{chris_stool.page > 0: He can take what you owe and write it in Kasia's book.}
~ return "kasias-tap"

=== function about_doreen()
Works the desk at the Slack Water Motel. It pays for her books.
She's in grad school for lake biology, and studies from flash cards.
~ return "slack-water"

=== function about_curtis()
Works nights at the Slack Water Motel desk. It's his second job.
He takes old radios apart at the desk.
~ return "slack-water"
