// OBJECTIVES: the story's goals on the phone's Objectives (Mike, 2026-12-21). One function per goal,
// `objective_<id>`, named by its id in ObjectiveBook.cs. The first printed line is the goal's name on the
// list, the rest its page. It returns where the goal stands:
//   ""      not yet, or not any more: it doesn't show
//   "open"  to do, with nowhere in particular to go
//   a place id, such as "kasias-tap": to do there
//   "done"  seen through
// Objectives is only for goals with no date or time (Mike, 2026-12-21): anything booked is the
// Calendar's, and work is Jobs'.
//
// The rules are contacts.ink's: only read variables, no sequences or shuffles, facts you've seen or
// been told, at most 15 words a line. A goal is only ever something a person has pointed you at,
// as Dot's hints do (slack_water.ink, `office.hint`), never a step the story hasn't given you.
//
// Drafted from what each scene says (Claude, 2026-12-21).

// Night one: you can't sleep, and remember a bar you passed on the drive in.
=== function objective_the_bar()
{
- met ? kasia:
    Find the bar you passed
    It was Kasia's Tap, up the block from the motel.
    ~ return "done"
- not cant_sleep:
    ~ return ""
- asked_dot_about_bar:
    Find the bar you passed
    Dot says it's Kasia's Tap. Cold beer, hot pierogi, and nobody asks your business.
    It's on your map.
    ~ return "kasias-tap"
- else:
    Find the bar you passed
    You passed a bar on the drive in. Dot at the desk would know it.
    ~ return "slack-water"
}

// Night one, Kasia sends you to bed and tells you to come see her tomorrow (Mike, 2026-12-22, #25).
// Seen through when she asks you about the coupons (coupon_job), which she does from day two.
=== function objective_see_kasia()
{
- not kasia_said_tomorrow:
    ~ return ""
- offered_coupons || met ? juan:
    See Kasia tomorrow
    She had an errand for you.
    ~ return "done"
- day <= 1:
    See Kasia tomorrow
    Kasia says play a few, then get some sleep. Come see her tomorrow.
    ~ return "slack-water"
- else:
    See Kasia tomorrow
    Kasia said to come see her today.
    ~ return "kasias-tap"
}

// Raffy's envelope, before Ray comes asking (A1.3). Once he asks, it's Ray's envelope below.
=== function objective_hold_envelope()
{
- ray_asking || items !? raffy_envelope:
    ~ return ""
- else:
    Hold Raffy's envelope
    He asked you to hold it till Friday. Don't open it. Don't lose it.
    {opened_envelope: You opened it. Two thousand in cash, and a small black thumb drive.}
    ~ return "open"
}

// Ray wants his envelope back (A1.5): where he is, and where Kasia says Raffy is.
=== function objective_ray_envelope()
{
- not ray_asking:
    ~ return ""
- envelope_settled != "":
    Ray's envelope
    {envelope_settled == "returned": Ray has his cash back.}
    {envelope_settled == "helped": Ray has his cash back, with your $500 to cover Raffy.}
    {envelope_settled == "kept" || envelope_settled == "lied": You kept the cash.}
    ~ return "done"
- items !? raffy_envelope:
    ~ return ""
- else:
    Ray wants his envelope
    Ray says he's at the Starflare bar most nights.
    {found_raffy: Raffy's hiding at the Lanes. He took four-fifty for his mom's rent.|Kasia says the delivery kid's been sweeping lanes at Millstone this week.}
    {
    - not found_raffy:
        ~ return "millstone-lanes"
    - met ? mitch:
        ~ return "the-flare"
    - else:
        ~ return "open"
    }
}

// After the wedding (A1.6): Juan tells you about the Starflare, across the river.
=== function objective_starflare()
{
- flare_visits > 0:
    See the Starflare
    You crossed the Long Bridge and walked in under the rocket.
    ~ return "done"
- not juan_told_flare:
    ~ return ""
- met ? mitch:
    See the Starflare
    Juan says the real tables are at the Starflare, across the river.
    Look for the little rocket, over the Long Bridge.
    ~ return "the-flare"
- else:
    See the Starflare
    Juan says the real tables are at the Starflare, across the river.
    Bridgehead is the last stop before the Long Bridge.
    ~ return "bridgehead"
}
