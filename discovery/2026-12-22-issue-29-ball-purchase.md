# Issue #29: Ball Purchase

Source: https://github.com/mmeliska/casino-game/issues/29

## Context
After buying the urethane ball you can't buy the reactive one. `BowlingRules.BallsForSale` still offers it, but `MillstoneLanes.ForSale` lists only what you can afford: urethane is $40 and reactive is $120. Decided (Mike, 2026-12-22): list every unowned ball and pair of shoes with its price, greyed out (not tappable) while you're short.

## Acceptance criteria
- [ ] Every ball you don't own, and shoes if you don't own them, are always listed at the counter with the price.
- [ ] Items you can't afford show greyed out and do nothing when tapped.
- [ ] Buying the urethane ball leaves the reactive ball listed (greyed if you're short).
- [ ] Owned items still disappear from the list.

## Approach
The place action bar takes `(string label, UnityAction action)` pairs and has no disabled state; `Ui/Checklist.cs` already uses `button.interactable`. Add a disabled entry to the action bar. The simplest version: a `null` action means a greyed, non-interactable button, built where `City.ShowPlace` makes the buttons. That stays out of `IPlaceHost`'s signature, and fake hosts in tests keep compiling. Then `ForSale` adds unaffordable items with a `null` action instead of skipping them. Check the bar layout rules (full-width buttons, most-used outermost; see memory) so that greyed entries don't push "That's all, thanks" out of thumb reach.

## Affected files / areas
- `game/Assets/Scripts/Game/Places/MillstoneLanes.cs`: `ForSale`.
- `game/Assets/Scripts/Game/City/City.cs` (and the Ui action-bar builder it uses): a null action shows as a greyed, non-interactable button.
- `game/Assets/Scripts/Game/Places/IPlaceHost.cs`: update the doc comment to cover null actions.

## Implementation checklist
- [ ] Support a greyed action in the place action bar (uGUI `interactable = false`, dim label).
- [ ] `ForSale` lists unaffordable items as greyed.
- [ ] Tests; run both suites; changelog.

## Tests
- Unit: none in Rules (`BallsForSale` is already right). Add a regression test that `BallsForSale({Urethane})` yields Reactive, if none exists.
- E2E: `LanesVisitTests`. With $60, buy the urethane ball; the reactive is listed and not interactable. With $200 it's interactable.

## Open questions / risks
- Whether other places would want greyed actions too. This change makes that possible but doesn't adopt it anywhere else.
