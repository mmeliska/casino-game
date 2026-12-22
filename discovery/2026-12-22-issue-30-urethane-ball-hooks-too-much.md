# Issue #30: Urethane ball hooks too much.

Source: https://github.com/mmeliska/casino-game/issues/30

## Context
The urethane ball (`OilGrip 1.2, BareGrip 1.0`) grips early and hooks the most of the three. Mike wants its hook between the house ball (0.8 / 0.15) and the reactive (0.7 / 1.4): it should go straighter, with a hook at the end.

## Acceptance criteria
- [ ] With the same throw, the urethane ball's total turn is between the house ball's and the reactive's.
- [ ] The urethane ball goes straighter through the oil than it does now, and most of its turn comes late (in the back end).
- [ ] The text matches: the `about_urethane_ball` item page, the `BowlingBall` doc comment, the docs (`bowling.md`, `millstone-lanes.md`, `gdd.md` where they describe it), and the changelog.

## Approach
Retune the two numbers. As a starting point, lower `OilGrip` to about 0.85 so it skids through the oil, and set `BareGrip` to about 1.1, under the reactive's 1.4. Fit the exact values with the existing `BowlingTuning` harness rather than by hand. They stay as data (`BowlingBall` constructor arguments), to be tuned further in playtests. Update the test assertions that encode the old ordering (`BallSimTests` line ~94–97: "the pearl skids longer" may still hold; add "urethane turns less than reactive").

## Affected files / areas
- `game/Assets/Scripts/Games/Bowling/Rules/BowlingBall.cs`: the Urethane grip values and the doc comment.
- `game/Assets/Scripts/Games/Bowling/Tests/EditMode/BallSimTests.cs`: the ordering assertions.
- `game/Assets/Resources/Story/items.ink`: "It grips early and hooks in a long arc" becomes a straighter-with-a-late-hook line.
- `game/Assets/Resources/Story/millstone_lanes.ink`: check Juan's "The ball's going to hook early" (~line 439) to see whether it's about urethane.
- `docs/docs/pages/bowling.md`, `docs/docs/places/millstone-lanes.md`, `docs/docs/pages/gdd.md`, `changelog.md`.

## Implementation checklist
- [ ] Run `BowlingTuning` for the current turn and turn-by-36 for all three balls.
- [ ] Pick values that put urethane between the other two, with a later break.
- [ ] Update the tests; check that `LaneTests`/`PinSimTests` still pass (they use urethane as the reference ball).
- [ ] Update the text and docs; run both suites.

## Tests
- Unit: `BallSimTests`. `house.Turn < urethane.Turn < reactive.Turn` on the same throw. Urethane's `TurnShareBy(36)` is lower than it is now (a later hook).
- E2E: none.

## Open questions / risks
- `LaneTests` and `PinSimTests` use urethane as the default ball, so retuning may move their expected numbers. Treat any drift as expected, not a regression.
