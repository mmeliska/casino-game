// WALLET: what the phone's Wallet says about each debt on its page (2026-12-18). One function per
// debt, `debt_<id>`, named by its id in DebtBook.cs, which works out the rest (who, how much, the
// terms and where). It prints how the debt came about.
//
// The rules are contacts.ink's: only read variables, no sequences or shuffles, facts you've seen or
// been told, at most 15 words a line. Nothing about hidden standing, so never what Kasia would lend.
//
// Drafted from what each scene says (Claude, 2026-12-18).

=== function debt_kasia()
Kasia covered you when you were short at the Tap.
Pay her from a stool at the bar.

=== function debt_ray()
The two thousand from the envelope, plus two hundred for the waiting.
You told Raffy it was settled. Ray found out it wasn't.

=== function debt_raffy()
{envelope_settled == "lied":
    You told him Ray was paid, and that he owed you $500.
    He said he'd get it to you.
- else:
    You covered the $500 he was short with Ray.
    He said it would be a little at a time.
}
{raffy_owes < 500: He leaves it with Juan at Millstone Lanes.}
