# Architecture

How the Unity project's code is laid out, which way its dependencies point, who owns which
state, and the recipes for adding to it. These are the rules for new code; where existing
code falls short, the gap is listed under [Known gaps](#known-gaps). Settled 2026-11-06
(Mike); see the [decision log](#decision-log). It supersedes the two-layer `Core`/`Game`
layout in `REFACTOR_PLAN.md`, whose phases are otherwise done.

## The shape in one paragraph

The game is a set of modules under `Assets/Scripts`, each its own assembly. Each casino game
is a **vertical slice**: one folder with its rules, its table and its tests, so adding a game
doesn't touch another. Code that several modules share sits **below** them, at the lowest
folder that holds everything using it. The **playthrough** sits on top: it owns the save and
builds the **city**, which moves you between **places**, and each place seats you at games
and plays its own scenes. Dependencies only point down, and everything a module needs is
handed to it through `Init` or a constructor.

## Modules

| Folder | Assembly | Engine? | What's in it |
| --- | --- | --- | --- |
| `Core/` | `Starflare.Core` | no | The game state every module shares: `PlayerState`, `GameClock` (its four day slots and its weather, `Forecast`), `Schedule` (when something is on, by weekday and slot), `Sitting`, `ClockPace`, `Rest` (sleep and tiredness numbers), `TicketBox` (a venue's box of pull tabs, as saved), `ConversationLog` (the conversations Contacts shows), `Inbox` (the texts Messages shows), `BreakPoint`, the hidden scales |
| `Ui/` | `Starflare.Ui` | yes | `UiKit` and the shared screen pieces (`Hud`, `GameHeader`, `ScreenFader`, `SafeAreaFitter`, `OrientationLayout`, `CoverFit`, `CabinetArt` (a slot or video poker machine's picture and its window), `LookAround`, `Reveal`, `FaceSquare` (a face cut from a pose), `ChoiceList`, `Checklist` (boxes to tick, for Ink choices tagged `#tick:`) and `GameGrid` (a place's Games menu as tiles), `CountBadge` (the red unread count), `TalkPanel` (a regular's face and line under a game), `Shapes` (flat shapes for drawn views), `ClockRow`, the date, time and weather line), the picture grade (`Grade`, `PictureGrade` and its shader), `Tween`, `ReducedMotion` and `ICoachable` |
| `Games/Shared/<Kit>/` | `Starflare.<Kit>` | no | Kits used across many games, one assembly each. Today `Cards` (`Card`, `Shoe`) and `Regulars` (someone who comes over with a bet, the stake they name and when they're done for the night: bowling's and darts'); craps will add `Dice` |
| `Games/Shared/<Kit>/View/` | `Starflare.<Kit>.View` | yes | How a kit is drawn, for every game that uses it. Today `Cards/View`: the deck's art (`CardDeck`), a card flat or lying on a felt (`CardView`, `FeltPerspective`, `CardLighting`) and the layer that deals, turns and sweeps them (`CardLayer`) |
| `Games/<Game>/Rules/` | `Starflare.<Game>.Rules` | no | A game's rules: its round, its rule set, its hands |
| `Games/<Game>/Table/` | `Starflare.<Game>` | yes | The MonoBehaviour you sit at (`BlackjackTable`, `VideoPokerMachine`) |
| `Phone/` | `Starflare.Phone` | yes | The in-game phone: `PhoneFrame` (the phone every app shows on), the home screen (`Home/`), `Map/`, `Calendar/`, `Contacts/`, `Items/`, `Jobs/`, `Wallet/`, `Messages/` (and the banner a new text drops in on a place's screen), and its other apps as they come |
| `Game/` | `Starflare.Game` | yes | Everything story-aware, by feature: `Playthrough/`, `City/`, `Places/`, `Story/`, `Save/`, `Art/`, `Debug/` |
| `Editor/` | `Starflare.Editor` | editor only | The **Starflare > Rebuild Project Setup** menu and art import settings |

Every module keeps its tests beside it: `<Module>/Tests/EditMode/` and
`<Module>/Tests/PlayMode/`, each its own assembly named `Starflare.<Module>.Tests.EditMode`
(or `.PlayMode`). A module without tests yet has no `Tests/` folder; add it with the first test.

"Engine? no" means the `.asmdef` sets `noEngineReferences: true`, so the compiler refuses any
`UnityEngine` API there. That is what keeps rules and state testable without the engine.

## Dependencies

```
4   Editor
3   Game                 Playthrough, City, Places, Story, Save, Art, Debug
2   Games/<Game>/Table   Phone
1   Games/<Game>/Rules   Ui   Games/Shared/<Kit>/View
0   Games/Shared/<Kit>   Core
```

A module references only modules on lower layers, and only those the table below allows (a
game's `Rules` can't use `Ui`, for one: it has no engine):

| Assembly | May reference |
| --- | --- |
| `Core` | nothing |
| `Games/Shared/<Kit>` | nothing (or another kit, if it truly builds on it) |
| `Ui` | `Core` |
| `Games/Shared/<Kit>/View` | its kit, uGUI (never `Ui`, `Core` or a game: a table hands it what it draws) |
| `<Game>.Rules` | the kits it plays with |
| `<Game>` (table) | `Core`, `Ui`, its own `Rules`, its kits and their views, uGUI, TextMeshPro |
| `Phone` | `Core`, `Ui`, uGUI, TextMeshPro, Input System |
| `Game` | all of the above, plus Ink |
| `Editor` | `Game` and what it needs to build the scene |

The rules behind the table:

- **References only point down.** Nothing references `Game`; nothing below `Game` knows the
  story, the save or the city.
- **A game never references another game.** If two games need the same thing, it moves into a
  kit under `Games/Shared/`. If the city needs it too, it moves to the top level (`Core` or
  `Ui`).
- **A game takes what the city has through `Init`.** The video poker machine doesn't load
  Kasia's bar plate; `KasiasTap` hands it the plate. A table gets its rules and chips from its
  venue the same way.
- **Kits hold nothing game-specific.** A card's blackjack count lives in blackjack
  (`Hand.CountOf`), not on `Card`.
- **The `.asmdef` lists every reference directly.** A module that uses a type from `Core` lists
  `Core`, even if something it references already does. `tools/compile_check.sh` gives each
  assembly only what its `.asmdef` names, so it fails when one is missing.

## Where code goes

Ask in order:

1. **Can you reason about it without a screen?** (a rule, a payout, a clock step) Then it goes
   in a no-engine assembly: the game's `Rules`, a kit, or `Core` if it's state every module
   shares. If you need `UnityEngine` there, the class is doing two jobs; split it so the
   MonoBehaviour is thin (a humble object).
2. **Who uses it?** Put it at the lowest folder that holds every user. One game: in that game.
   Several games: `Games/Shared/`. Games and the city or phone: `Core` or `Ui`. The city alone:
   `Game/`.
3. **Is it story-aware?** (reads Ink, plays a scene, knows a place or event code) Then it's in
   `Game/`, whatever else it does.
4. **Is it a feature beside the city rather than shared code?** (the phone) Then it's its own
   top-level module that the city drives through arguments and callbacks.

Inside `Game/`, the features:

- `Playthrough/`: the scene's root. Loads the save, owns the state and story, builds the city,
  saves, starts over, attaches the debug panel (`Playthrough.Debug.cs`).
- `City/`: the city layer of the core loop. Holds the places, opens the phone (its home screen, map, Calendar, Contacts, Items, Jobs and Wallet), runs the
  trip, draws the place screen and plays the scenes places share. It is the `IPlaceHost`. It
  never saves.
- `Places/`: one class per place implementing `IPlace`, listed once in `PlaceList.cs`. A place
  owns its screens, its scene triggers (the Slack Water owns the arrival and Dot's register,
  A1.1) and the games it seats you at.
- `Story/`: the Ink boundary (`StoryContract`, `StoryBridge`), the scene player and its stage
  (`SceneStage`, `Staging`), and the conversation look (`SceneLook`, `SceneLooks`: design data,
  defaults with overrides by place and character). `Story/Figures/` is an experiment
  (Mike, 2026-12-22), off until the debug panel picks one: characters who move, in code. Everyone with
  painted poses is there in 3D, and Kasia as a drawing too. A pose tag is a set of joint numbers (`FigurePose`),
  `FigureSkeleton` puts the joints on the page, and `LiveFigure` moves them, with its numbers in
  `FigureMotion`. What's one person's own is their `FigureBuild` and their poses (`KasiaFigure`,
  `DotFigure` and so on). The look (`IFigureLook`) is `ModelFigure` (the paintings as skins on relief meshes,
  `FigureSkin`: the body, with its sleeves bent at the elbow, and whatever hands show, made from the poses by `tools/make_figure_3d.py` into `Resources/Figures`: run it
  again when a pose is redrawn, and read its outlines again first) or, for Kasia, `DrawnKasia` (ink
  shapes: `KasiaDrawing`, `InkMesh`, `InkPath`). Someone new is a build, their outlines in the tool,
  and a line in `FigureBuild.For`. Rosa's four table pictures have no skin: no scene uses them. In 3D a new pose is a cut and a small settle, on
  purpose (Mike, 2026-12-22): only the small movements within a pose are animated. `StageFigure` shows the texture where the painting stands. The
  Ink scenes are the same either way.
  `Story/Rooms/` draws the places in layers (Mike, 2026-12-24): `RoomView` lies over a plate's image,
  `RoomSkin` is what that plate is made of, `RoomPicture` draws it, `RoomMotion` holds how the lights
  flicker and the weather falls, and `RoomLights` marks where the lights are. The view itself holds
  still (Mike, 2026-12-22). The motel office is one
  room, see-through at the glass, with the view for the time and weather behind it and the rain or snow
  falling between (`RoomWindow`; how it falls is in `RoomMotion.FallAt`). Bridgehead's store is too, with a
  small picture of how the light inside differs for each time and weather and the wet floor sign as its own piece;
  your room at the motel is the same (Mike, 2026-12-26), with its half-drawn blind part of the view, a mask for each weather to keep it off the slats and the railing, and a light for the clear night too, since its lamps are out by day;
  Bridgehead's forecourt is outdoors, so the weather falls in front of the plate at three depths, and a mask keeps it off what
  the canopy covers and says where the ground's wet, for the rain to splash on. Every other place outdoors is the same in the rain and snow (Mike, 2026-12-25): the motel's lot, Kasia's front, Millstone's front and back lot, the Flare's front and the Prairie Queen's landing. Their paintings differ in who's parked and how the snow lies, so each weather has a mask of its own, and all six are cut one way from the outlines in `tools/outdoors/<place>.py` (its sky, what's under cover, its open ground, the splashes painted on it): read them again when one is redrawn. `tools/make_window_views.py` makes all of it from the paintings in `Images/`: run it again when one is redrawn. These places have no
  picture under `Resources/Plates` (but the forecourt on a clear day, which has nothing to move): `Art.Plate` hands out a stand-in
  with the plate's name and size, and whatever shows one lays a `RoomView` over it. `SceneStage` does for scenes and
  place screens. Behind a game the venue does (`Bridgehead`, for the scratcher counter); the store's two machines have cabinets
  that fill the screen, so nothing shows behind them.
  Kasia's bar has no windows, so its layers are its people: the bar painted once with nobody in it, and
  each group of customers a piece of its own where they sit (`RoomCrowd`, with the list in
  `kasia_bar_crowd.json`). `tools/make_crowd.py` cuts them out of the paintings: run it again when one is
  redrawn, and read its outlines again first. Who's in is drawn afresh from all the paintings for each visit
  (Mike, 2026-12-25): the city owns the `RoomVisit`, begins a new one when you arrive somewhere, and hands it to
  whatever shows a plate, so a scene, a game and the place screen all have the same people in. `CrowdSizes` is how
  many (on the debug panel). A group painted partly behind another has a `needs` in the list, and only comes with one
  of those; after changing an outline, look at it beside each neighbour with nobody in front. With no visit, a plate shows its own painting's crowd. The televisions'
  screens are marked in `RoomLights.Screens`, and `RoomMotion.ShotAt` cuts what's on them. Its pull tab counter shows the layers too; the video
  poker cabinet fills the screen.
  Putting another place in layers: a `Place` line in `RoomWindow`, a function in the tool (outdoors, a file of outlines in `tools/outdoors/` and its name in the tool's `OUTDOORS`), and its tags in `LAYERS` in `tools/import_plates.py`.
- `Save/`, `Art/`, `Debug/`: the save store, art lookup by tag, the debug panel and its
  checkpoints.

## State

There are four kinds of state. Each has one owner, and the kind decides where it lives and
whether it's saved. The test for which kind you have: *would losing it on a restart be a bug,
and do the game's rules read it?*

| Kind | Examples | Owner | Lives in | Saved? |
| --- | --- | --- | --- | --- |
| **Game state**: the truth about the playthrough | cash, the clock, where you are, the register, the scales, the story's flags, the conversations you've had, your texts | the `Playthrough` (`PlayerState`, the Ink story, the `ConversationLog` and the `Inbox`) | `Core` (`PlayerState`, `ConversationLog`, `Inbox`), Ink | yes, after every settled change (the conversations when a scene ends) |
| **In-progress game state**: a rule mid-flow | a blackjack hand being played, this sitting's minutes | the game module | the game's `Rules` | no: it settles into `PlayerState` (`ApplyRoundResult`) and a hand cut off by a quit is gone |
| **View state**: the truth about the screen right now | the fade's progress, the map's zoom, which panel is up, where you've panned a plate | the screen component that shows it | beside that screen (`Ui`, `Phone`, `Game`) | no |
| **Device settings** | the clock pace | the component that uses it | `PlayerPrefs` | per device, never in the save |

Design data (rules, paytables, table limits, plate framings, the story itself) isn't state: it's
read-only, lives in code constants and Ink, and never goes in the save.

The rules:

- **Game state changes only through its own methods**, and each change raises
  `PlayerState.Changed`. Never write a `PlayerState` field from outside it.
- **Only the `Playthrough` saves.** It saves on `PlayerState.Changed` and on the city's
  `SceneEnded` (a scene may have moved the story on), and on pause and quit. The city, places,
  games and screens never touch `SaveStore`; they raise an event and the playthrough acts.
- **No static mutable state.** Statics outlive a playthrough: `SceneManager.LoadScene` (start
  over, a debug reload) doesn't reset them. State belongs to an instance the playthrough or one
  of its children owns. Static readonly tables (design data) are fine.
- **View state never goes in `PlayerState`**, and game state never hides in a screen.

### Saves

- Four JSON files written together: the player state (`JsonUtility`) and the Ink story's own
  JSON, so the story's flags and the cash they refer to always agree, the conversations
  (`conversations.json`, `ConversationLog`). The conversations only change when a scene ends,
  so they're written only when they have; they're a file of their own so a growing history
  isn't copied out after every settled round. Their file has its own `Version` and the same
  rules; a missing file is an empty history. The texts (`messages.json`, `Inbox`) work the same
  way; a save without them starts the post at its own clock, so no backlog arrives.
- Every write is atomic: write a `.tmp` file, then move it over the old one.
- The player save carries a `Version`. A schema change bumps it and adds a migration step in
  `SaveStore.Migrate` with a fixture test. Never a silent reset; a newer save than the build
  understands is refused. Never `BinaryFormatter`.
- `JsonUtility` can't hold dictionaries, properties or polymorphic lists. When the model needs
  them (pockets, story keys, relationships), switch to Newtonsoft Json.NET
  (`com.unity.nuget.newtonsoft-json`), with a line in `README.md` saying why.

## How modules talk

- **Dependencies come in through `Init(...)` or a constructor.** No singletons, no static
  service locators, no `FindObjectOfType` in gameplay code. The one bootstrap lookup is
  `UiKit.MakeCanvas` finding the `EventSystem`.
- **Events go up.** A child tells its owner something happened with a C# event, and the owner
  decides what to do: `PlayerState.Changed`, `BreakPointReached` (a game's player got up),
  `City.SceneEnded`, `City.StartOverRequested`. Don't poll state in `Update` when an event can
  say it changed.
- **Callbacks answer one request.** When a caller asks for one thing and wants the answer,
  pass an `Action`: `PhoneMap.Show(..., go)`, `RegisterCard.Show(onSigned)`,
  `PlayScene(knot, then)`.
- **Every scene is written down for Contacts.** `StoryPlayer` raises `LineShown` and
  `ChoiceTaken`; the city's `SceneRecorder` collects a scene and files it in the
  `ConversationLog` before `SceneEnded`, so it's saved with the story. A speaker label is a cast
  id in capitals (`KASIA:` is `kasia`, `Cast.SpeakerId`); any other label is a walk-on.
- **An interface is what a child sees of its parent**, and no more: `IPlaceHost` (a place's
  view of the city), `IDebugHost` (the panel's view of the playthrough), `ICoachable` (a
  teacher's view of a game).
- **Games never read story state.** A table reports each settled round through
  `PlayerState.ApplyRoundResult` and raises `BreakPointReached` when you get up. Story beats
  fire only at break points, never mid-game.
- **The Ink/C# boundary is `Game/Story`.** Every variable, external function and knot the C#
  side touches is a constant in `StoryContract`, and `StoryContractTests` checks them against
  the compiled story. No `variablesState["..."]` literals anywhere else.
- **Who you've met is one ink LIST, `met`** (Mike, 2026-12-03), of the cast's ids from
  `docs/data/story.js` (`StoryContract.People`). A scene marks a meeting as it opens
  (`~ met += juan`) and asks `met ? juan`; C# asks `StoryBridge.Met(id)`. No per-person
  `met_<id>` flags. A new character is one name in the list in `northlight.ink` and one in
  `People`. No knot or stitch can share a cast id.
- **What you carry is one ink LIST, `items`** (Mike, 2026-12-18), the same way: a scene gives with
  `~ items += raffy_envelope`, C# asks `StoryBridge.Has(id)`, and a place that sells something
  calls `SetHas` before it takes the money, since the money is what saves. A new item is a name in
  the list in `northlight.ink` and in `StoryContract.Items`, its words in `items.ink`
  (`about_<id>`), and its name, picture and any button in `ItemCatalog`. A button plays a scene
  where you're standing; a scene that could happen anywhere names no plate.
- **A job is told in one place each** (2026-12-18): its scenes are its employer's ink, its pay is in
  `Places/Wages.cs` (pushed to the story by `StoryBridge.Sync`, so a scene pays what the phone
  shows), its hours are in `Places/Hours.cs`, its words are `job_<id>` in `jobs.ink`, and
  `City/JobBook` works out from the story whether it's yours, open or done. The employer's place
  starts the work; the phone's Jobs only shows it and makes the trip.
- **A debt's amount stays with its owner** (2026-12-18): `PlayerState` for what you owe, the story
  for what someone owes you. Its words are `debt_<id>` in `wallet.ink`, and `City/DebtBook` puts
  them together for the phone's Wallet, which moves no money. A new creditor in `Debts` needs its
  row there; a test checks the rows add up to `Debts`.
- **A text is an entry in `City/TextBook`** (2026-12-18): who sends it, its hour, and a rule for
  the days it's sent, read off the story. Nothing is queued, so nothing needs cancelling. Each
  time a place's screen comes up the city asks what's come due since `Inbox.CheckedAt` and
  delivers it. A new text is its entry, its id in `StoryContract.Texts` and its words in
  `messages.ink`. An invitation's entry also says what a yes does to the story.
- **Shared contracts get their own file** (`BreakPoint`, `IPlace`, `ICoachable`); nothing
  shared hides inside a module's file.

## Scene and lifecycle

- There is one scene, `Assets/Scenes/Main.unity`, generated by `ProjectSetup`: a camera and a
  `Playthrough` object. Any scene `ProjectSetup` doesn't produce is stale and gets deleted. The
  debug panel's checkpoints replace a test scene: they bring a new game to any beat.
- UI is built in code with `UiKit`, with a portrait and a landscape layout for every screen
  (`UiKit.OnTurn`). This is a deliberate exception to Unity's prefab workflow so the scene
  stays diffable.
- Boot: `Playthrough.Awake` loads the save and story and builds the city, which builds its
  screens and the places (`PlaceList`). `Start` calls `City.Begin`, which goes to the saved
  place; on a new game that's the Slack Water, whose `Arrive` plays the arrival.
- Restarting is rebuilding from the files: start over wipes the save, and a debug edit that
  changes what a screen offers saves first; then both reload the scene, which boots fresh from
  the save the way a player's next launch would. Nothing carries over in memory, which is why
  static state is banned.

## Recipes

### Adding a game

1. `Games/<Game>/Rules/` with `Starflare.<Game>.Rules.asmdef`: `noEngineReferences: true`,
   references the kits it plays with. Namespace `Starflare.<Game>`.
2. `Games/<Game>/Tests/EditMode/` with `Starflare.<Game>.Tests.EditMode.asmdef` (copy
   blackjack's). Test the rules as you write them.
3. `Games/<Game>/Table/` with `Starflare.<Game>.asmdef`: references `Starflare.Core`,
   `Starflare.Ui`, its `Rules`, its kits, `UnityEngine.UI`, `Unity.TextMeshPro`. Same namespace
   as the rules. The table:
   - takes its setup through `Init` (rules, chips, its backdrop plate) and you through
     `SitDown(PlayerState, ClockPace)`;
   - reports each settled round with `PlayerState.ApplyRoundResult` (story minutes from its
     `Sitting`);
   - raises `BreakPointReached` when you get up, and hides itself;
   - builds its own UI with `UiKit`, portrait and landscape, topped by the standard
     `GameHeader` (cash and owed, the date and time, Leave game), which it fills in on each
     refresh and whose Leave button it registers with its coach like its other controls;
   - implements `ICoachable` if a teacher will coach it.
4. Add `Starflare.<Game>` and `Starflare.<Game>.Rules` to `Starflare.Game.asmdef` (and its
   test assemblies if they use them), and seat the player at it from a place.
5. Run `tools/compile_check.sh`; it finds the new assemblies from their `.asmdef` files.

### Adding a kit

`Games/Shared/<Kit>/` with `Starflare.<Kit>.asmdef` (`noEngineReferences: true`, no
references), namespace `Starflare.<Kit>`, and `Tests/EditMode/`. Only things at least two
games use, and nothing specific to one of them.

### Adding a place

1. A class in `Game/Places/` implementing `IPlace`, built with the `IPlaceHost`. A plain class
   if it only shows screens and plays scenes (`MillstoneLanes`); a MonoBehaviour with `Init` if
   it owns components such as a table (`KasiasTap`). Components it needs are created in
   `PlaceList` on the playthrough's object and handed in (`SlackWaterMotel` gets its
   `RegisterCard`).
2. Its id from the place's docs page, and its pin from the pin table on the Northlight page.
   Its hours as a `Schedule` in `Places/Hours.cs` (the place page's "Hours" paragraph), read by
   `OpenHours`. If it closes, its front shows `ShowClosed` when shut, and the inside screen it
   always comes back to puts you out once shut (the next break point). Add it to
   `SomethingToDoTests`' list if it has a game.
3. One line in `PlaceList.Build`. `City.cs` doesn't change.
4. Its Ink file, included from `northlight.ink`; any variable or knot the code uses goes in
   `StoryContract`.
5. A checkpoint in `Debug/Checkpoints.cs` for each beat as it's built.

### Giving someone shifts

Their shifts are a `Schedule` in `Places/Hours.cs`, and `Places/Rosters.cs` answers "are they in?":
on shift, or needed by the story. `StoryBridge.Sync` hands the answer to Ink (`kasia_in`,
`dot_in`) with when they're next on (`kasia_back`). The stand-in's scenes are their own knots, and
the place picks whose to play. Every scene someone can have waiting must count as needing them
(`KasiasTap.SceneWaiting`, Ink's `dot_has_a_word()`), so a shift never holds up the story. Wait
pieces that person speaks in get `# if: kasia_in`.

### Adding a phone app

In `Phone/`, a subfolder per app (`Home/`, `Map/`, `Calendar/`), built on `PhoneFrame` so every
app is the same phone, with a tile on the home screen (`City.OpenPhone`). The city opens it
with what to show and gets the player's choice back through a callback; the app never reads
the save or the story. If an app needs story-aware data, the city computes it and passes it in.

### Adding a module

Any new top-level module follows the same pattern: a folder with an `.asmdef` whose name is
the assembly and whose namespace matches it, references that obey the table above, and
`Tests/EditMode` and `Tests/PlayMode` when it has tests. Test assemblies:

- EditMode: `includePlatforms: ["Editor"]`, PlayMode: `includePlatforms: []`.
- Both: `overrideReferences: true` with `precompiledReferences: ["nunit.framework.dll"]`,
  `defineConstraints: ["UNITY_INCLUDE_TESTS"]`, `autoReferenced: false`, and references to the
  module under test plus `UnityEngine.TestRunner` (and `UnityEditor.TestRunner` for EditMode).
- Test namespace `Starflare.Tests`, so `-testFilter` names stay short.

Copy an existing test `.asmdef` rather than writing one from scratch.

## Tests

- Every rule or state change lands with an EditMode test in the module that owns it.
- A MonoBehaviour flow gets a PlayMode smoke test in its module's `Tests/PlayMode`. Flows that
  cross modules (a teacher coaching a table, a playthrough booting) go in `Game/Tests/PlayMode`.
  PlayMode tests that boot a playthrough set `Playthrough.SaveFolder` to a temp folder so a
  real save is never touched.
- Prefer `[Test]`; use `[UnityTest]` only when a test must yield.
- Run both suites headless before review (commands in the repo's `CLAUDE.md`). While the
  editor has the project open, `tools/compile_check.sh` compiles every assembly from its
  `.asmdef` with only its declared references. It catches compile errors and missing
  references but doesn't run tests.

## Unity mechanics

- **`.meta` files are part of the asset.** Unity tracks every asset, folders included, by the
  GUID in the `.meta` beside it, not by path. Move and delete them together (`git mv` both, or
  move in the editor), and commit a new folder's `.meta`. A `.meta` without its asset is
  deleted by Unity; an asset without one gets a new random GUID, which breaks references.
- **An `.asmdef` owns its folder and every subfolder** down to the next `.asmdef`. That is how
  a module's `Tests/` folder is its own assembly inside the module's folder.
- **Reserved folder names:** `Editor`, `Resources`, `Plugins`, `StreamingAssets`, `Gizmos`.
  Unity ignores folders starting with `.` or ending in `~`. Don't use these for module folders
  (`Editor/` here is governed by its `.asmdef`).
- **Names:** namespace = assembly (`Starflare.Ui`, `Starflare.Blackjack`); a game's rules and
  table share its namespace. One class per file, the file named for the class; a MonoBehaviour's
  file must match its class name for Unity to attach it.
- **Generated, not hand-edited:** the scene and player settings come from `ProjectSetup`. If
  you have to touch the scene file (as when renaming its root), make it match what
  `ProjectSetup` generates and run **Rebuild Project Setup** to confirm.
- **Loading:** art loads through `Art` (which looks in the chosen art style's folder first, `ArtStyles`), the story through `StoryBridge`, the map through
  `PhoneMap`; no other `Resources.Load`. Addressables replace `Resources` before the first store
  build (`REFACTOR_PLAN.md`, "Later").
- **Packages:** keep `Packages/manifest.json` to what the game uses; each addition gets a line in
  `README.md` saying why.

## Known gaps

- **`Art` holds static view state.** `Art.Looked` (where you've panned each view) is view state
  in a static field, so it outlives a playthrough and any code can reach it; it's only right
  after a restart because `City.Begin` calls `ForgetLooks`. Fix: a small framing object the city
  owns and hands to the screens that frame plates, leaving `Art` a stateless lookup.
  (`Art.Reported`, the once-only missing-art warnings, is harmless.)
- **`JsonUtility` limits** will bite with pockets, story keys and relationships; see Saves.
- **`Resources`** until Addressables (see Unity mechanics).

## Decision log

Mike, 2026-12-01: **a kit's drawing is its own assembly**, `Games/Shared/<Kit>/View`, beside the
no-engine kit. Cards are drawn the same way by every card game (and flat in menus), so the deck's
art and the card on a felt sit below the games; the kit itself stays free of the engine. Its art
comes in from the venue (`Art.Deck`) like a table's picture.


All Mike, 2026-11-06:

1. **No standalone game scenes.** The blackjack test scene was deleted: it was a second owner of
   the save and wrote to the real save file. Debug checkpoints get you to any table.
2. **Vertical slices for games**, because many more games are coming: each game is
   `Games/<Game>/` with `Rules/`, `Table/`, `Tests/`, and tests live inside each module.
3. **Shared code at the lowest folder holding all its users.** Card code is a kit in
   `Games/Shared/Cards`, not top-level, because only games use it; `Games/Shared/` is for code
   used across many games.
4. **The phone is its own module**, `Phone/`, beside the city.
5. **`City` split in three.** `Playthrough` (the scene root, `Main.unity`) owns the save; `City`
   keeps places, travel and the place screen and never saves; the arrival and register moved to
   the Slack Water; the place list moved to `PlaceList`.
6. **`compile_check` reads the `.asmdef` files** so a new module needs no script change.
