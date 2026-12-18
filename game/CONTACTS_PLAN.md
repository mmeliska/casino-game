# Contacts app: implementation plan

Reviewed by Mike, 2026-12-18; his open questions are settled under [Decided](#decided-mike-2026-12-18).

## Status (Claude, 2026-12-18)

All five steps are done. The blurbs in `contacts.ink` are drafts: each person's first line, then
what you learn later behind the story's flags, checked against the scenes by `story-checker`.

Where the build differs from the plan below:

- **No "Clear conversations" debug button.** Restarting from a debug checkpoint starts with an
  empty history instead, since a checkpoint is a new game.
- **A conversation's page is titled with the person's name**, not its date: the date beside Back
  and Close didn't fit the app bar. The date and place head the page instead.
- **A choice is marked "›"**, not "▸", which the game's font doesn't have.
- **Ray's usual place is the Starflare**, because he tells you he's at its bar most nights.
- **Reading a blurb puts the story back as it was.** Ink's `EvaluateFunction` records the function
  as the last thing visited, which ink reads to count the next visit to a knot, so `StoryBridge.About`
  saves the story state before reading and restores it after. A test checks the save is unchanged.
- **The four two-name characters** (Chase / Brooke and the three Flare regulars) show both names
  in `Cast` for now. None of them can be met yet; their scenes need to pick one.

## What it does

The phone's Contacts tile opens a list of everyone you've met. Each row shows their face, name and
where they're usually found. Tapping a row opens their page, which shows:

- their face, name and where they're usually found (left blank if they have no usual place: Ray, for now);
- a short blurb of what you know about them right now. It is facts only and shows no hidden
  standing (GDD, Mike, 2026-12-16);
- **Conversations**: every scene you've had with them, newest first, each as one row showing the
  day, time and place. Tapping a row opens that scene's transcript: what was said, the narration,
  and the choices you took.

Back goes up one level (transcript, then their page, then the list, then the home screen). Close
shuts the phone, as in every other app.

```
 Contacts            Kasia                        Wed, May 6 · 9:40 PM
 ┌──────────────┐    ┌──────────────────────┐     ┌──────────────────────┐
 │ [face] Dot   │    │ [face]  Kasia        │     │ Kasia's Tap          │
 │  Slack Water │    │  Kasia's Tap         │     │ KASIA                │
 │ [face] Juan  │ →  │ Runs the tavern at   │  →  │ You look like you    │
 │  Millstone…  │    │ the mill gate. ...   │     │ need a drink.        │
 │ [face] Kasia │    │ ── Conversations ──  │     │ ▸ Take the stool     │
 │  Kasia's Tap │    │ Wed 9:40 PM · Tap    │     │ (narration, italic)  │
 └──────────────┘    │ Tue 8:15 PM · Tap    │     └──────────────────────┘
                     └──────────────────────┘
```

## Who's in it

The ink `met` LIST (Mike, 2026-12-03) is the only source: a person is a contact once a scene has
run `~ met += <id>`. In the prototype that's twelve people: Dot, Kasia, Rosa, Mitch, Juan, Raffy,
Gus, Pete, Jalen, Ray, Jeff and Kristi. Walk-ons (the trucker, Chuy, the wedding guests) and
crowd faces never become contacts. Their lines still show in the transcripts of conversations
they were part of.

## Data

There are three kinds of data, and each lives with what it depends on.

### 1. Name and face: design data in C#

A new `Game/Story/Cast.cs` is a static readonly table of `People` id → display name ("Kasia",
"Mr. ..." when needed). A test checks that every id in `StoryContract.People.All` has an
entry. The face is the pose `<id>_neutral`, which exists for all twelve. A person without one
shows their initial, the same way an app tile with no icon does.

### 2. Where they're found and what you know: story-aware, written in Ink

Both of these change as the story moves on (Raffy later hides at the Lanes, Rosa is found near
the Prairie Queen landing), so they belong in the story. The new file
`Resources/Story/contacts.ink` is included from `northlight.ink` and has **one function per
person**. The function *prints* the blurb and *returns* the id of the place they're found (or
`""` if they have none):

```ink
// Kasia: what you know of her, and where she's found.
=== function about_kasia()
Runs the tavern at the mill gate, and keeps a ledger behind the bar.
{book > 0: You're on it for ${book}.}
{did_bar_back: You've worked a shift behind her bar.}
{wedding_over: You were at the wedding upstairs at her place.}
~ return "kasias-tap"
```

C# calls `Ink.EvaluateFunction("about_kasia", out string blurb)`. That one call returns the place
id and captures the printed blurb, and the flags are the ones the scenes already set.

Rules for these functions (to be added to `writing.md`):

- Read variables only. **No `~` assignments, no sequences or shuffles** (`{~a|b}`, `{a|b}`
  advance their counters, which would be saved). A test enforces this (below).
- Each line is a fact the player saw or was told, in the panel rule's length (at most 15 words).
  There are no hints at hidden standing ("she's warming to you") and nothing you haven't learned.
- The first line says who they are as you first saw them (that also covers the GDD's "where you
  met them"). Later facts follow in story order. A fact that replaces an earlier one uses
  `{flag: new|old}`.
- The returned id is a place id from `PlaceList` (a test checks it).

The text is drafted from each person's docs page and their scenes, then checked with the
`story-checker` agent before it lands (CLAUDE.md: after any drafting pass).

### 3. Conversation history: game state, saved

The history is a record of what was actually shown on screen, so it's kept as text. Ink can't
replay a scene the same way twice: the money, the time and the shuffles will all have moved on.
Losing it on a restart would be a bug, so it's game state and is saved.

New file `Core/State/ConversationLog.cs` (no engine, `[Serializable]` for `JsonUtility`):

```csharp
[Serializable] public sealed class ConversationLog
{
    public const int CurrentVersion = 1;
    public const int MostKeptPerPerson = 40;     // tuning: data, not a decision for Mike
    public int Version = CurrentVersion;
    public List<Conversation> Conversations = new List<Conversation>();   // oldest first

    public void Add(Conversation talk);                       // drops what's past the cap
    public IEnumerable<Conversation> With(string person);     // newest first
}

[Serializable] public sealed class Conversation
{
    public int Stamp;            // GameClock.Stamp when the scene opened
    public string Place;         // place id where it happened
    public string Knot;          // which scene, for debugging and future use
    public List<string> People;  // cast ids who spoke in it
    public List<SaidLine> Lines;
}

[Serializable] public sealed class SaidLine
{
    public LineKind Kind;        // Said, Narration, Choice
    public string Speaker;       // "KASIA", "TRUCKER", "" for narration and choices
    public string Text;          // as shown, numbers and names already filled in
}
```

**What counts as a conversation:** one scene, meaning one `City.PlaySceneAway`/`PlaySceneOver`
call. It is filed under every cast member who **speaks** in it and is on the `met` list when it
ends. Scenes with no cast speaker (the TV and internet waiting pieces, a slot machine's get-up
line) aren't filed. The over-game coaching scenes (Kasia teaching video poker) are filed like any
other. A "help" replay isn't recorded twice.

**Speaker → id:** the speaker's label lowercased (`KASIA:` → `kasia`) and accepted only if it's
in `StoryContract.People.All`. Every label in the prototype's ink already follows this.

**Cap:** a conversation is dropped once it's older than the newest `MostKeptPerPerson` for
*every* person in it, so Kasia's stool chatter can never push out your one talk with Gus.
Estimate: about 40 conversations × 30 lines × 70 bytes per person, so a few hundred KB for a
full playthrough.

**Saving: its own file, `conversations.json`.** It isn't put in `PlayerState`, because the
player save is written after every settled blackjack round. Copying a growing transcript on each
of those writes is wasted work. The history changes only when a scene ends, and that is already
a save point (`City.SceneEnded` → `Playthrough.SaveAll`).

- `SaveStore` gets `LoadLog()` / `SaveLog()`. They use the same atomic `.tmp` write and their own
  `Version`, refuse a newer file, and treat a missing file as an empty log (so saves from before
  this feature load with no history; their blurbs still work, because the blurbs come from the
  story's flags). `Wipe`, `TakeSnapshot` and `RestoreSnapshot` include the file.
- `Playthrough` owns the log, hands it to `City.Init`, and writes it in `SaveAll`, but only when
  it has changed since the last write (`ConversationLog.Dirty`, cleared on save).
- `ARCHITECTURE.md`'s "Saves" section changes from two files to three.

## Code changes

### Core
- **New** `Core/State/ConversationLog.cs` (above), with EditMode tests
  (`Core/Tests/EditMode/ConversationLogTests.cs`): add and order, `With` newest first, the
  per-person cap including shared conversations, and a `JsonUtility` round trip.

### Ui
- **Move the face crop out of `StoryPlayer`** into Ui as a small `FaceSquare` helper (the
  `FaceCropTop`/`FaceCropHeight` maths that cuts head and shoulders from a full-body pose).
  `StoryPlayer`'s over-game face and the Contacts rows then cut faces the same way. Phone can use
  it because Phone already references Ui.

### Phone
- **New** `Phone/Contacts/PhoneContacts.cs`, a MonoBehaviour built on `PhoneFrame` like
  `PhoneCalendar`. It takes view structs only and never touches the story or the save
  (ARCHITECTURE, "Adding a phone app"):
  ```csharp
  public readonly struct Contact { Id, Name, Where, About; Sprite Face; IReadOnlyList<Talk> Talks; }
  public readonly struct Talk    { When /* "Wed, May 6 · 9:40 PM" */, Where; IReadOnlyList<Line> Lines; }
  public readonly struct Line    { Speaker, Text; LineKind Kind; }
  public void Show(IReadOnlyList<Contact> contacts, Action back, string clock);
  ```
  It has three levels in the one frame: the list, the person's page and the transcript. The app
  bar's title follows the level ("Contacts", "Kasia", the talk's date), and Back steps up a
  level. Each level is a scroll list like the Calendar's. A transcript's rows are built only when
  it's opened. Narration is italic and dimmed and choices are prefixed "›", the way the scene
  showed them. Portrait and landscape come from `PhoneFrame`, as for the Calendar.
- **New** `Phone/Tests/PlayMode/PhoneContactsTests.cs`: rows show name and place; a tap opens
  the person; their talks are listed newest first; a tap opens the transcript; Back walks up each
  level to home; a person with no place and no talks still shows ("No conversations yet.").

### Game
- **`Game/Story/StoryPlayer.cs`**: two events, `LineShown(speaker, text, black)` raised in
  `Advance` after the speaker split (not on a help replay), and `ChoiceTaken(label)` raised in
  `Choose`. It still knows nothing about contacts.
- **New** `Game/Story/Cast.cs`: names, `SpeakerId(label)` (label → cast id or null), and
  `FacePose(id)`.
- **`Game/Story/StoryBridge.cs`**: `public (string place, string about) About(string who)`,
  which wraps `EvaluateFunction(StoryContract.AboutFunction(who), out text)`. It returns empty
  strings if the function is missing, so a character added before their blurb doesn't break the
  phone.
- **`Game/Story/StoryContract.cs`**: `AboutFunction(id) => "about_" + id`.
- **New** `Resources/Story/contacts.ink`, included from `northlight.ink`, with the twelve
  `about_<id>` functions.
- **`Game/City/City.cs`**:
  - `Init` takes the `ConversationLog`.
  - `PlaySceneAway`/`PlaySceneOver` open a `Conversation` (stamp, place, knot), collect the
    player's `LineShown`/`ChoiceTaken` into it, and on done add it to the log if any met cast
    member spoke, *before* raising `SceneEnded`, so it's saved with the story.
  - `OpenPhone`: the Contacts tile opens `OpenContacts()`.
  - **New** `OpenContacts()` builds the contacts with `ContactBook` and shows them.
- **New** `Game/City/ContactBook.cs`, the same kind of class as `CalendarBook`:
  `Build(StoryBridge, ConversationLog, Func<string,string> placeName)` → the list. For each met id
  it gets the name and face from `Cast`, the place and blurb from `StoryBridge.About`, and the talks
  from `log.With(id)`, with times formatted by the clock's labels. It's sorted by name (Decided, 1).
- **`Game/Save/SaveStore.cs`** and **`Game/Playthrough/Playthrough.cs`**: the third file (above).
- **Debug** (`Playthrough.Debug.cs`): one button, "Clear conversations", for testing the empty
  state. No checkpoint changes are needed: checkpoints already set `met`.

### Game tests (EditMode unless noted)
- `ContactBookTests`: only met people; sorted; place id → place name; an unknown place id
  shows blank; talks newest first.
- `SceneRecordingTests`: a recorded scene is filed under its cast speakers only (walk-on labels
  kept in its lines but not filed); narration and choices recorded; a scene with no cast speaker
  isn't added; a help replay isn't recorded twice.
- `StoryContractTests`, extended:
  - every id that some `.ink` file adds with `~ met += <id>` has an `about_<id>` function (the
    test reads the ink sources, so a new character's first scene fails it until their blurb
    exists);
  - evaluating every `about_` function, at a fresh story and at each debug checkpoint, leaves
    `SaveJson()` unchanged (no side effects) and returns `""` or a `PlaceList` id.
- `SaveStoreTests`: the log round-trips, a missing file is an empty log, a newer version is
  refused, and wipe and snapshots include it.
- PlayMode `PlaythroughBootTests`: play a scene with Kasia, reload, and her conversation is
  still there.

### Docs
- `docs/docs/pages/gdd.md`: the Contacts row becomes face, name, where they're usually found,
  what you know (facts only, no hidden standing) and their conversations. It also gains a short
  "Contacts" paragraph with the blurb rules, the who's-in-it rule and the per-person cap. "Only
  Map and Calendar are built" is updated when it ships.
- `docs/docs/pages/writing.md`: the blurb rules above.
- `docs/docs/pages/changelog.md`: an entry.
- `game/ARCHITECTURE.md`: three save files; the state table gets the conversation log; the
  Phone row and `City/` description name Contacts.

## Order of work

1. `ConversationLog` + tests; `SaveStore`/`Playthrough` third file + tests.
2. `StoryPlayer` events, `Cast`, recording in `City` + tests. From here every scene is recorded.
3. `contacts.ink` with placeholder one-line blurbs, `StoryBridge.About`, `StoryContract` tests.
4. `FaceSquare` move; `PhoneContacts` + PlayMode tests; `ContactBook` + tests; wire the tile.
5. Write the twelve real blurbs, run `story-checker`, then update the GDD, `writing.md`, the
   changelog and `ARCHITECTURE.md`.
6. Both test suites (CLAUDE.md), and a look on device in portrait and landscape.

## Decided (Mike, 2026-12-18)

1. **List order:** alphabetical by name, as on a real phone.
2. **What a transcript holds:** everything the scene showed: spoken lines, narration (italic,
   dimmed) and the choices you took.
3. **Faces:** kept, on each row and on the person's page.
4. **Messages later:** when the Messages app is built, texts show in the same Conversations list,
   marked as texts (a `Kind` field on `Conversation` added then). Nothing to build now.
