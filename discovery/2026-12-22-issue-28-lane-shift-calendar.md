# Issue #28: Juan's lane shift comes up in the calendar before you know about it

Source: https://github.com/mmeliska/casino-game/issues/28

## Context
`MillstoneLanes.LaneShiftKnown` is true any day after the coupons, so the Calendar, Jobs and the "Work the lane shift" action all appear before Juan has told you about it. You only hear of it by choosing "Ask if he needs a hand." Decided (Mike, 2026-12-22): asking gates both the listings and the shift itself.

## Acceptance criteria
- [ ] New ink `VAR asked_lane_shift = false`, set by the "Ask if he needs a hand." choice.
- [ ] `LaneShiftKnown` requires it. That also covers the Calendar (`CalendarBook`), Jobs (`JobBook`) and the lanes action (`LaneShiftOn`).
- [ ] Old saves with `lane_shifts_worked > 0` count as asked.
- [ ] The debug checkpoints that land after the lane shift was offered set the flag.

## Approach
Add the flag in `millstone_lanes.ink` and set it in that choice. Add `StoryContract.AskedLaneShift` and change `LaneShiftKnown` to `story.Flag(AskedLaneShift)` (keeping the met-Juan / after-coupons-day guards for safety). Handle old saves in the save migration path described in `ARCHITECTURE.md`: if `lane_shifts_worked > 0`, set the flag. Check `ARCHITECTURE.md` for how ink-variable additions are migrated before choosing where that goes.

## Affected files / areas
- `game/Assets/Resources/Story/millstone_lanes.ink`: the VAR, and setting it in the choice (~line 521).
- `game/Assets/Scripts/Game/Places/MillstoneLanes.cs`: `LaneShiftKnown`.
- `game/Assets/Scripts/Game/Story/StoryContract.cs`: the variable name.
- `game/Assets/Scripts/Game/Save/…`: the migration for old saves.
- `game/Assets/Scripts/Game/Debug/…`: checkpoints.
- `docs/docs/pages/changelog.md`.

## Implementation checklist
- [ ] Flag in ink and the contract.
- [ ] Gate `LaneShiftKnown`.
- [ ] Save migration plus a test.
- [ ] Debug checkpoints.
- [ ] Run both suites; changelog.

## Tests
- Unit: CalendarBook, JobBook and LaneShiftOn tests. Day after the coupons without asking: absent. After asking: present. Migration: a save with `lane_shifts_worked = 2` loads with the flag on.
- E2E: `LanesVisitTests`. No "Work the lane shift" action until you've asked Juan.

## Open questions / risks
- Existing tests that assume "the day after the coupons, the shift is on" will need the flag set.
