## Darts at Kasia's Tap

A game of skill on the board past the bottles at [Kasia's Tap](#kasias-tap), any time she's open and from night one. Throw on your own for nothing, and now and then a regular comes over and puts money on it. It's to the Tap what [bowling](#bowling) is to the Lanes.

**Settled (Mike, 2026-12-31):** the throw is a steady hand (hold, drag to aim, let go) with a pulsing ring that sets how hard you throw; the games are 301 and Cricket; the money is challenges, as at the Lanes: the board is free, and a regular sometimes comes over and names a stake. The rest of this page is proposed (Claude, 2026-12-31) until stamped, and every number is a starting value to tune in playtests.

### The throw

One touch a dart, three darts a turn.

| Step | What you do | What it sets |
| --- | --- | --- |
| 1. **Hold** | Put a thumb down anywhere on the screen. The board comes closer, and a white dot shows where you're pointing | Nothing yet. Lift within a quarter of a second and the dart stays in your hand, so a stray tap never costs one |
| 2. **Aim** | Drag, and the dot moves with you. Your hand sways: loose as you pick up, steady after about a second, then looser again as your arm tires | Where the dart goes. The aim stays where you left it for the next dart |
| 3. **How hard** | A ring round the dot pulses wide and small, turning gold halfway | Let go as the ring turns gold and the dart goes where the dot is. A wide ring is a hard throw and lands high; a small one is soft and lands low |

- **What you let go is what you throw.** Nothing random is added after: a miss was your aim or your timing, and you saw which.
- **The ring turns gold twice while your hand is steady,** so you can let the first go by. Hold much longer and your arm tires.
- **One ring and the dot, nothing else** (Mike, 2026-12-31). The ring is gold and thicker when the throw is right, coral when it's too hard and teal when it's too soft. Its size and thickness say the same, so colour is never the only sign.

| Number | Starts at |
| --- | --- |
| Sway as you pick up, and at its steadiest | 26 mm, 8 mm |
| Time to steady; till your arm tires; from there to as loose as you began | 1.0 s; 2.4 s; 2.5 s |
| The ring's pulse, there and back | 1.5 s |
| How high the hardest throw lands, and how low the softest | 42 mm |

They're millimetres on a real board, where the triple and double rings are 8 mm deep. All but the last time (2.5 s) are on the debug panel under "Darts", along with how often a bet comes.

### The games

You pick the game each time, a bet included, and you throw first.

- **301.** Count down from 301 to exactly nothing, finishing on a double (the double bull counts). Go past it, leave one, or get there without a double and the turn is bust: you're back to what you had when it began. From 40 down on an even number, or on 50, the board says which double finishes it ("32 left. Double 16 finishes it.").
- **Cricket.** Only 20 to 15 and the bull count. Three hits close a number (a double is two hits, a triple three), and after that it scores for you until they close it too. Close everything with at least as many points and you've won. On your own, it's how few darts you need to close them all.
- **Out of time.** A game with a regular stops after 20 rounds each. At 301 whoever has less left wins it, at Cricket whoever has more points, then more hits. Level is a push.

### The regulars

Three are in any night: one easy, one decent, one sharp. They're faces from the Tap's crowd, each always as good as they were last time, and none of them is in the story.

| | Who | Darts land within | Starts at |
| --- | --- | --- | --- |
| Easy | Liam, Eddie, Sol, Manny | About 38 mm | $5 |
| Decent | Marcus, Lourdes, Duane, Leon | About 27 mm | $5 |
| Sharp | Russ, Alma | About 18 mm | $10 |

- **When they come over.** After about one game in four, never twice in a row. They name $5, $10 or $20: a step up if they're ahead of you tonight, a step down if they're behind, and never more than you have. Waving them off costs nothing.
- **Fair.** They aim at what anyone would and miss by their own spread, whatever the score and whatever the stake.
- **Done for the night.** Lose three running to you and a regular is done, and stays done if you go to the bar and come back.
- **Walking out** on a bet you've thrown at loses it. The board says so when you take it.
- **No heat.** It's a bet between two people in a bar, too small for Ed to care about, like the pull tabs.
- **Time.** A sitting like any other: the clock follows real time, and each finished game is a settled round.

### The screen

The board is drawn by the game from the same measurements that score it, never from a picture, so a dart counts for exactly what it looks stuck in. Upright, the scores are at the top, the board in the middle, and the foot is free for your thumb. On its side, the board takes the left and everything else stands beside it. The bar is behind, dimmed, with tonight's crowd in it.

### Art

One picture to make, in ChatGPT. Save it as `Images/Icons/darts.png` and run `python3 tools/import_icons.py`. Until then the Darts tile has no icon. Attach `Images/Icons/bowling.png` as the style reference.

`darts` (icon, square, transparent background)

```
A game icon in exactly the drawing style of the attached picture: a round bristle dartboard seen straight on, black and cream wedges with red and green rings and a red bull, with one brass dart with teal flights stuck in the bull at a slight angle. Bold black ink outlines, flat colour fills with hard-edged cel-shaded shadows, muted colours. The board fills most of the square, centred, on a fully transparent background. Avoid: numbers, letters, text, a wall, a cabinet, a hand, a glow, soft airbrushed shading.
```

### Open

- Should a beer from the stool loosen your hand? Not built.
- Should Kasia, Sam or Chris ever throw a game? Not built. They're working.
- Your own darts to buy, as the Lanes sells balls? Not built.
