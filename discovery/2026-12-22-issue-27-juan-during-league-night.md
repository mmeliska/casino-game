# Issue #27: Juan During League Night

Source: https://github.com/mmeliska/casino-game/issues/27

## Context
Juan's scenes out on the lanes hard-code `# plate: lanes_lanes_night` (or `lanes_lanes`), so during league night (Tuesday 7 to 10, `Hours.League`) the backdrop is the empty lanes. The place screen already switches to `lanes_league` with `MillstoneLanes.LanesView`. The scenes should match it until 10.

## Acceptance criteria
- [ ] While `Hours.League` is on, Juan's lanes scenes (`juan_comes_over`, the sub ask, the post-game "get-up" knots on `lanes_lanes*`) show the `lanes_league` plate.
- [ ] Outside league hours they show the everyday lanes as now.
- [ ] If a style has no league plate, it falls back to the lanes (as `Art.ViewOr` does).

## Approach
Make the plate tag resolve the way `LanesView` does, and avoid duplicating the clock logic in ink. Option A, preferred: a dynamic ink tag, `# plate: {lanes_view}`, with a `VAR lanes_view` that `MillstoneLanes` sets to `LanesView(clock)` before each `PlayScene` (the same way it already sets `LaneCost`/`LeagueHasLanes`). It is resolved through `Art.ScenePlate` as a bare view. Option B: a generic "view alias" in `Art.ScenePlate`. That is a wider change, so skip it unless more places need it. First confirm that ink-unity-integration evaluates `{}` inside tags (ink 1.1+).

## Affected files / areas
- `game/Assets/Resources/Story/millstone_lanes.ink`: a `VAR lanes_view`, and the `# plate:` tags on Juan's on-lane knots (lines ~417, 697, 844, 860, 875, 888, and `lanes_lanes` at 152/167/359/377/575/835, wherever the scene is out on the lanes).
- `game/Assets/Scripts/Game/Places/MillstoneLanes.cs`: set `lanes_view` before scenes play (one helper beside `GetLane`'s `story.Set` calls, or in the `PlayScene` wrapper).
- `game/Assets/Scripts/Game/Story/StoryContract.cs`: the `LanesView` variable name.

## Implementation checklist
- [ ] Spike: check that a dynamic tag works with the installed ink version.
- [ ] Add the var and set it centrally in `MillstoneLanes`.
- [ ] Swap the tags on every lanes-floor knot.
- [ ] Tests; run both suites.

## Tests
- Unit: a `MillstoneLanes` test checking that the var is `lanes_league` on Tuesday at 8 p.m. and `lanes_lanes` at 10:01 p.m. (with `hasPlate` injected). Extend `LanesView` tests if needed.
- E2E: a PlayMode test in `LanesVisitTests` that talks to Juan on Tuesday at 8 p.m. and asserts the scene's plate is the league one.

## Open questions / risks
- Some knots are "night" plates by design (`lanes_lanes_night`). Moving to a bare view means the time of day picks the day/night plate, so check that no knot relied on night art by day.
