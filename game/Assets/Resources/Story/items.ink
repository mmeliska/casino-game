// ITEMS: what the phone's Items says about each thing you're carrying (Mike, 2026-12-18). One
// function per item, `about_<id>`, named by its id in the `items` list. It prints what it is and
// why you have it, and returns where it came from, as the page shows it.
//
// The rules are contacts.ink's: only read variables, no sequences or shuffles, facts you've seen or
// been told, at most 15 words a line. An item someone gave you says who, and why.
//
// Drafted from what each scene shows or says (Claude, 2026-12-18).

=== function about_coupon_box()
Drink coupons for Juan's Tuesday league, good at the Tap.
She asked you to take them to Juan at Millstone Lanes.
~ return "From Kasia, at Kasia's Tap"

=== function about_raffy_envelope()
He asked you to hold it till Friday, and not to open it.
{opened_envelope: You opened it. Two thousand in cash, and a small black thumb drive.|It's fat, and it's sealed.}
{ray_asking: Ray's been asking around about an envelope.}
{found_raffy: Raffy took it from Ray's car.}
~ return "From Raffy, at Millstone Lanes"

=== function about_raffy_drive()
It was under the cash in the envelope Raffy asked you to hold.
{drive_plugged_in: It's locked. It says REVARIS, with a long serial number.|Small and black, with no label.}
~ return "From Raffy, at Millstone Lanes"

=== function about_raffy_helmet()
His spare, for the delivery bike. He said, "In case."
He left it with Juan, along with the first of what he owes you.
~ return "From Raffy, by way of Juan"

=== function about_urethane_ball()
A used ball. It rolls straighter, with a little hook at the end.
You can switch balls before any throw.
~ return "Bought at Millstone Lanes"

=== function about_reactive_ball()
It skids through the oil, then hooks hard where the oil ends.
You can switch balls before any throw.
~ return "Bought at Millstone Lanes"

=== function about_bowling_shoes()
Your own pair. No more two-dollar rentals.
~ return "Bought at Millstone Lanes"
