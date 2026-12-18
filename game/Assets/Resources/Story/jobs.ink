// JOBS: what the phone's Jobs says about each job on its page (2026-12-18). One function per job,
// `job_<id>`, named by its id in JobBook.cs, which works out the rest (which jobs you know of, when,
// where and the pay). It prints what the work is.
//
// The rules are contacts.ink's: only read variables, no sequences or shuffles, facts you've seen or
// been told, at most 15 words a line. Nothing about hidden standing.
//
// Drafted from what each scene says (Claude, 2026-12-18).

=== function job_errand()
{
- met ? juan:
    You took Kasia's box of drink coupons to Juan, for his Tuesday league.
- items ? coupon_box:
    Kasia's drink coupons, for Juan's Tuesday league. Take him the box.
    Millstone Lanes is up the block from the Tap. Follow the big bowling pin.
- else:
    Kasia has an errand she needs someone to run.
    You'd get to know the town. Ask her from a stool at the bar.
}

=== function job_bar_back()
{did_bar_back:
    You hauled cases, filled ice and washed glasses till close.
- else:
    Hauling cases, filling ice and washing glasses.
    {bar_back_day > 0: The apron's at the bar from 7:30. After nine, she's managed without you.}
    {bar_back_misses == 1: You've missed it once.}
    {bar_back_misses > 1: You've missed it more than once, and she's counting.}
}

=== function job_wedding()
{worked_wedding:
    You worked the hall upstairs{wedding_role == "server":, carrying trays|{wedding_role == "busser":, clearing tables}}, till one o'clock.
- else:
    A wedding in the hall upstairs at the Tap. She's short a pair of hands.
    {wedding_day > 0: Wear shoes you can stand in. The polka goes till one.}
}

=== function job_mornings()
Stocking the bar before Kasia opens.
{LIST_COUNT(mornings) > 0: The door will be locked, so knock when you get there.}
{LIST_COUNT(mornings) > 0: To change your days, ask her from a stool at the bar.|You pick your days, up to three a week.}
{mornings_lost: You missed three in a row, so she gave them to her cousin's kid.}
{mornings_worked == 1: You've worked one morning.}
{mornings_worked > 1: You've worked {mornings_worked} mornings.}

=== function job_lane_shift()
Spraying shoes, taking out the trash and wiping down, for Juan.
It runs four hours. Find him out on the lanes, any time from noon.
{lane_shifts_worked == 1: You've worked one afternoon.}
{lane_shifts_worked > 1: You've worked {lane_shifts_worked} afternoons.}
