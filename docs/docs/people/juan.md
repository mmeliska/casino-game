*Supporting · Backwater · Millstone Lanes and its back lot*

## Look

Early 50s, white Mexican-American, thin (Mike, 2026-12-02; replaces early 40s, warm medium-brown skin and a solid build, Mike 2026-10-30), stubble going grey, a grease-stained work shirt with his name patch, a bowling-alley logo cap, a rag in his back pocket. As drawn (Mike, 2026-12-05): bald on top with close-cropped grey at the sides, black-rimmed glasses, a short grey goatee, no cap; a brown grease-stained work shirt with a "Juan" name patch, sleeves rolled, dark work pants, a red rag hanging from his back pocket, brown work boots.

## Portrait prompt

For ChatGPT (Mike, 2026-11-23). Every pose is full body and standing, facing the viewer or turned toward the viewer's left (the character's own right), with nothing in the hands; anything a character holds is an insert (Mike, 2026-10-30). The how-to, the single-pose template and the avoid list are on [Portrait prompts](#portraits). Each pose tag is also the image's file name and the scene's `# pose:` tag.

**Settled** (Mike, 2026-12-02): early 50s, white Mexican-American, thin. **Proposed, not settled:** his facial features and hair; the colours of the shirt and cap; the trousers and boots.

**Drawn** (Mike, 2026-12-02): `Images/Characters/juan_1.png` and `juan_2.png`, the two sheets below, sliced into all eight poses in `Resources/Poses`. Redrawn by Mike and sliced again on 2026-12-03, and again on 2026-12-05 (the look above: glasses and a goatee, no cap). They were drawn in the alt style, which is now the only style; the old early-40s sheet is in `Images/_old_style/`. To slice them again (the last pose on sheet 2 isn't used in the game, so its file can be deleted):

```
python3 tools/slice_sheet.py Images/Characters/juan_1.png juan_neutral juan_flat juan_shrug juan_back_lot --white-border --pocket-min 40 --pocket-match 0.5 --slivers-below 250 --floor-shadow 100 --out game/Assets/Resources/Poses
python3 tools/slice_sheet.py Images/Characters/juan_2.png juan_pointing juan_annoyed juan_still juan_unused --white-border --pocket-min 40 --pocket-match 0.5 --slivers-below 250 --floor-shadow 80 --out game/Assets/Resources/Poses
```

**Sheet prompt 1** (16:9, work outfit; the four poses already in the game):

```
Full-body expression sheet: 4 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Juan: a white Mexican-American man in his early 50s, thin and wiry, fair skin with a light tan, a narrow, lined face, a straight nose, dark brown eyes, black brows, short black hair going grey at the temples, grey-flecked stubble. A grey grease-stained work shirt with a name patch, sleeves rolled to the elbow, a navy cap with a bowling-pin logo, dark work pants, a rag in the back pocket, black work boots.
Panels: 1) thumbs hooked in his pockets, an easy, friendly grin; 2) arms crossed, a flat, indifferent look; 3) a shrug, palms up, a blank face; 4) leaning back, hands in pockets, quiet, looking off toward the viewer's left.
```

**Look** (paste as `[CHARACTER]` in the single-pose prompt):

```
Juan: a white Mexican-American man in his early 50s, thin and wiry, fair skin with a light tan, a narrow, lined face, a straight nose, dark brown eyes, black brows, short black hair going grey at the temples, grey-flecked stubble. A grey grease-stained work shirt with a name patch, sleeves rolled to the elbow, a navy cap with a bowling-pin logo, dark work pants, a rag in the back pocket, black work boots.
```

| Pose tag | Pose line | Used for |
| --- | --- | --- |
| `juan_neutral` | thumbs hooked in his pockets, an easy, friendly grin | With league bowlers |
| `juan_flat` | arms crossed, a flat, indifferent look | With casuals |
| `juan_shrug` | a shrug, palms up, a blank face | "Couldn't tell you." |
| `juan_back_lot` | leaning back, hands in pockets, quiet, looking off toward the viewer's left | The mirror line, after the last frame |
| `juan_pointing` | one arm out, pointing off toward the viewer's left with two fingers | "Move left two boards." Coaching the lane or the dice; "Door's that way." (sheet 2, proposed) |
| `juan_annoyed` | hands on his hips, a tired scowl, looking off toward the viewer's left | Casuals: wet shoes, rentals on the ball return (sheet 2, proposed) |
| `juan_still` | very still, arms at his sides, jaw tight, staring at the viewer | Ray, Umbra at the circle (R3); the night he says nothing (sheet 2, proposed) |
| ~~`juan_working`~~ | wiping his palms on his trousers, glancing up mid-job | Dropped: it looked odd; he points instead when he comes over to show you a shot (Mike, 2026-12-07) |

**Sheet prompt 2** (16:9, work outfit; four more poses, proposed, Claude, 2026-12-02):

```
Full-body expression sheet: 4 poses of one person, each in its own evenly spaced panel with clear gaps, no overlap. Standing, facing the viewer or turned toward the viewer's left, whole body in frame head to shoes, empty hands. Gritty graphic-novel art: bold black ink outlines, heavy shadows, cel shading, muted colours, realistic proportions, expressive face and hands. Flat light-grey background. No text, no speech bubbles.
Juan: a white Mexican-American man in his early 50s, thin and wiry, fair skin with a light tan, a narrow, lined face, a straight nose, dark brown eyes, black brows, short black hair going grey at the temples, grey-flecked stubble. A grey grease-stained work shirt with a name patch, sleeves rolled to the elbow, a navy cap with a bowling-pin logo, dark work pants, a rag in the back pocket, black work boots.
Panels: 1) one arm out, pointing off toward the viewer's left with two fingers, explaining, eyes on where he points; 2) hands on his hips, a tired scowl, looking off toward the viewer's left; 3) very still, arms at his sides, jaw tight, staring straight at the viewer; 4) wiping his palms on his trousers, glancing up at the viewer mid-job.
```

## Backstory

Started as a teenager clearing jammed pins and learned the machines from the old mechanic, so he's been there about 35 years (Mike, 2026-12-02, with his age; was about 25). About ten years ago the old owner, ready to retire, sold him the alley on a handshake payment plan, and the dice in the back lot after the last frame paid for it (Mike, 2026-10-30). The late game still keeps the ancient pinsetters running. He owns the place and still does his own repairs.

## Personality

Friendly with league bowlers, indifferent to everyone else, and annoyed by casuals (Superseded 2026-12-02, Mike: nicer than that. Polite and helpful with anyone; league bowlers still get more of him). Keeps his game fair, knows every Backwater rumor, and Ed leaves him alone. Wants the pinsetters running one more season. Needs to admit the Lanes are a casino with a bowling problem (Mike, 2026-10-29).

## Story

You meet him when Kasia sends you over with the Tuesday league's free-drink coupons, and he sends you back to her: he knows what's through her back door and won't say it (ask him where a person plays cards: "Go back and talk to Kasia. She'll point you in the right direction."). He's still the one who tells you about the Starflare across the river, but not until he comes over after Kasia's wedding, when you're free to go, and Bridgehead opens on your map with it (A1.6; Mike, 2026-12-15; it was on the coupons night). Raffy bowls at the Lanes between deliveries, and it's there you first meet him, your next time out on the lanes (Mike, 2026-12-14); later Raffy hides out with him. Millstone Lanes refuses Revaris cameras, for the late game and his regulars (Mike, 2026-10-30), so it's one of the few places where people say what they mean: Ed talks straight there. What happens inside reaches Wren only through her people, the Umbra crew included.

**The mirror, said once** (Mike, 2026-10-29). The first time you come back to the Lanes after meeting Gus, out in the back lot after the last frame, he says the one thing he's never said to anyone. He knows of Gus, not Gus himself: "Gus runs a casino that wishes it was a supper club. I run a bowling alley that's a dice game. Same thing."

**R3.** Umbra tries to muscle in with loaded dice, and you can help him push them out; as a machine guy he can teach you to spot a weighted die. The stake is stated in parts: "They take the late game, the parts money goes with it. Lane six is dead by the first snow." If R3 fails, lane six goes dark and the league bowls on five.

**The hearing (A3.2).** The league in their shirts (S1) are the Lanes' regulars standing up for the Flare's. Juan doesn't come; he's under a machine. Ask why: "Somebody's gotta keep the lights on where I am."

**Badly:** if you bring heat to the Lanes (a raid traced to you), the late game stops, the parts money stops, and next time there's a sign in the window about the pinsetters. He's still there. He doesn't say "Couldn't tell you." He says nothing.

## Voice

**Nicer** (Mike, 2026-12-02): he's polite and helpful with a casual, but short, and his advice stays general ("Find your mark and stick to it"). League bowlers, and anyone who's subbed or beaten his regulars, get more: the oil, the gossip, a joke at Chuy's expense, the late game. The preference shows in what he gives, not in being rude. He still never says "dice" inside and still lies with "Couldn't tell you." In the prototype he comes over a few lines at a time, by your standing with the league (Claude, 2026-12-02).

Friendly and easy with league bowlers, flat and indifferent with everyone else; talks while he works. Respects serious bowlers and grumbles about casuals who don't know the rules and leave a mess on the lanes (Mike's real-world detail). Never says "dice" inside the alley; it's "the late game". Lies with a shrug and "Couldn't tell you." While the lanes are running, that's all you get about the late game. It runs after the last frame (closing at midnight; league night ends at 10), late night, from midnight until it breaks up about 4:00 a.m. (Mike, 2026-12-13; was 10 p.m. to 3 a.m.), and the back lot is open to anyone any time. He runs the game from the edge of the circle without betting, and coaches your first turn as a practice roll with no money (Mike, 2026-11-20). Subbing for a short league team on a Tuesday is how you warm him up, and beating his regulars in a challenge game counts half as much; open bowling alone never does, and you're never in the league yourself (Mike, 2026-11-23; replaces bowling in the Tuesday league). "Lane six is running dry tonight. Move left two boards." (Settled 2026-10-23.)

### Voice sheet (settled 2026-10-18; write every line of dialogue to this)

| Rhythm | Says / never says | Lies by | Sample line |
| --- | --- | --- | --- |
| Friendly and easy with league bowlers, flat and indifferent with everyone else; talks while he works, half under a pinsetter | Machines, averages, who's on a hot streak in the league; respects serious bowlers, grumbles about casuals who don't know the rules and leave a mess on the lanes (Mike). Never says "dice" inside the alley; it's "the late game". Subbing for his league when a team's short is how the player warms him up; challenge wins count half (Mike, 2026-11-23) | A shrug and "Couldn't tell you" | To a casual: "Shoes go back on the counter. Not the ball return." / To a league bowler: "Lane six is running dry tonight. Move left two boards. And the late game's out back after the last frame." (Mike, 2026-10-23) |

More settled lines (Mike, 2026-10-29): "Gus runs a casino that wishes it was a supper club. I run a bowling alley that's a dice game. Same thing." / "They take the late game, the parts money goes with it. Lane six is dead by the first snow." / "Somebody's gotta keep the lights on where I am." Asking about Kasia, once a season (Mike, 2026-10-28): "She still keeping that book? Tell her lane six says hi."

## Jobs (proposal)

A lane shift for $50 (a league regular is short on fees). Built (2026-12-18): four hours from noon on Tuesdays, Fridays and Saturdays (days proposed, Claude, 2026-12-18), from the day after you meet him; see "Jobs in the game" in the [GDD](#gdd).

## Related

Raffy, Ed, Kasia (the coupons), the Tuesday league (S1), Umbra.

## Planning record

*From the cast table in task 6, with the date each detail was settled.*

**Juan (Millstone Lanes mechanic and dice runner; named 2026-10-17)**

- **Listed as:** Juan (Millstone Lanes mechanic and dice runner; named 2026-10-17) (Supporting)
- **Role:** Runs the street dice. The alley's mechanic (Mike, 2026-10-17): keeps the ancient pinsetters running with spare parts and stubbornness, and runs the dice in the back lot after the last frame; the owner looks the other way because the dice money pays for the parts that keep the lanes open. Started as a teenager clearing jammed pins and learned the machines from the old mechanic, so he's been there about 25 years; keeps the game fair, knows every Backwater rumor, and Ed leaves him alone. Who (settled 2026-10-17): a Mexican-American man in his early 40s (Superseded 2026-12-02: early 50s, white Mexican-American, thin); dark stubble, a grease-stained work shirt with his name patch, a bowling-alley logo cap, a rag in his back pocket; gruff, with a soft spot for the league regulars (Superseded 2026-10-30: Juan owns Millstone Lanes, bought on a handshake about ten years ago with the dice money; there is no separate owner.)
- **Ties to:** Backwater
- **Hangouts:** The back lot of Millstone Lanes (Superseded 2026-10-30: he owns the whole alley; the back lot is where the late game runs.)
- **Hook:** Fair in normal play. The opt-in loaded-dice story: Umbra tries to muscle in on his game, and you can help him push them out; as a machine guy he can show you how to spot a weighted die

## Proposals from the review

*From the 18 Oct 2026 Story and Character Review, not yet settled.*

- **Companion (proposal):** edge: Reads dice, hears every Backwater rumour, a safe place to hide someone; joins: Help push Umbra's loaded dice out of Millstone Lanes; you lose them: Bring heat to the Lanes (a raid traced to you)
