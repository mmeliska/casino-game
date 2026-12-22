# Issue #25: First Night Guidance

Source: https://github.com/mmeliska/casino-game/issues/25

## Context
After you meet Kasia on night one, the `the_bar` objective shows as done and nothing points you anywhere. The player should be nudged to play a few games, then sleep and come back tomorrow. Decided (Mike, 2026-12-22): do both. Kasia says it at the end of night one, and a new Objectives goal backs it up.

## Acceptance criteria
- [ ] Kasia's `night_one` ends with a line (15 words or fewer) telling you to play a few, get some sleep, and come by tomorrow.
- [ ] A new objective, "Get some sleep", is open from meeting Kasia on day 1, points at `slack-water`, and is done from day 2.
- [ ] It doesn't show on any later day, or before you've met Kasia.
- [ ] Changelog entry; the new line is marked as drafted by Claude for Mike to check.

## Approach
Add the line to the end of `night_one` in `kasias_tap.ink`, before the existing pull-tabs close. A suggested draft: "Play a few hands if you like. Then sleep. Come back tomorrow." Add `objective_get_some_sleep` to `objectives.ink`, keyed on `met ? kasia` and `day`. This meets the Objectives rule ("a person has pointed you at it") because Kasia just said it. Register the id in `StoryContract.Objectives` and `ObjectiveBook`. Check that the "nothing open" and turn-in text (`slack_water.ink` `turn_in`) still read well afterwards.

## Affected files / areas
- `game/Assets/Resources/Story/kasias_tap.ink`: the new closing line in `night_one`.
- `game/Assets/Resources/Story/objectives.ink`: `objective_get_some_sleep`.
- `game/Assets/Scripts/Game/Story/StoryContract.cs`: the objective id, next to `TheBar`.
- `game/Assets/Scripts/Game/City/ObjectiveBook.cs`: list the new id, if it lists ids explicitly.
- `docs/docs/pages/changelog.md`: entry.

## Implementation checklist
- [ ] Write the Kasia line (one panel, 15 words or fewer, no intent labels).
- [ ] Add the objective function and its id.
- [ ] Add EditMode tests in the Game module (see Tests).
- [ ] Run both suites; add the changelog entry.

## Tests
- Unit: ObjectiveBook / objectives tests. Day 1 before Kasia: not shown. Day 1 after Kasia: open at slack-water. Day 2: done.
- E2E: none (an existing night-one PlayMode flow should keep passing).

## Open questions / risks
- The line's exact wording is Mike's to approve.
- Watch for overlap with #26's Dot line. Both say "get some sleep" on night one, which is consistent but shouldn't read as a copy.
