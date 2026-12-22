# Issue #26: Dot's Referral to Kasia

Source: https://github.com/mmeliska/casino-game/issues/26

## Context
On night one Dot's hint (`slack_water.ink`, `= hint`, the `met !? juan` branch) says "Kasia's always short a pair of hands." Kasia only offers the coupon job (`coupon_job`) from day two, so the line promises something that doesn't happen. Decided (Mike, 2026-12-22): until Kasia has offered anything, Dot sends you to bed instead.

## Acceptance criteria
- [ ] On day 1, before `offered_coupons`, Dot's hint is a get-some-sleep line, e.g. "Get some sleep, hon. Things look better in the morning."
- [ ] From day 2 on, the "short a pair of hands" line plays as before.
- [ ] The other hint branches are unchanged.

## Approach
Add a branch above `- met !? juan:` that applies on `day == 1 && not offered_coupons` (or `not offered_coupons && day == 1`, whichever reads best in the chain). Check the night-one case where you haven't met Kasia yet: `the_bar` / `cant_sleep` handle that, so confirm which branch Dot reaches first and keep the bar directions ahead of the new line.

## Affected files / areas
- `game/Assets/Resources/Story/slack_water.ink`: the `= hint` stitch.
- `docs/docs/pages/changelog.md`: entry.

## Implementation checklist
- [ ] Add the day-1 branch with the new line, marked as drafted by Claude.
- [ ] Add a test; run both suites; changelog.

## Tests
- Unit: a Game-module story test that runs `office.hint` (or whatever Dot's hint is called) on day 1 after Kasia, expecting the sleep line, and on day 2, expecting "short a pair of hands".
- E2E: none.

## Open questions / risks
- Coordinate the wording with #25's Kasia line so the two don't repeat each other.
