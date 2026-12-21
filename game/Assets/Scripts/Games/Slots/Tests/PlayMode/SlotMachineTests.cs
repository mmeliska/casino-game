using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Slots;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// The slot machine at the glass: a pull settles at once and the reels only show it, you
    /// can't get up while they turn, a tap stops them, and a win lights the bulbs and counts in.
    /// The bar steps the bet and reads the pays; the cabinet is its picture when there is one.
    /// </summary>
    public class SlotMachineTests
    {
        readonly List<GameObject> _made = new List<GameObject>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var go in _made) Object.Destroy(go);
            _made.Clear();
        }

        /// <summary>Every stop is an A, and three A's pay 2 for 1, so every pull wins.</summary>
        static SlotRules AlwaysWins() => new SlotRules("always", "ALWAYS", 1,
            new[] { new[] { "A", "A" }, new[] { "A", "A" }, new[] { "A", "A" } },
            new[] { new[] { 0, 0, 0 } },
            new[] { new SlotPay("A A A", 3, 2, "A") });

        [Test]
        public void APull_SettlesTheMomentItsMade_AndYouCantGetUpWhileTheReelsTurn()
        {
            var state = new PlayerState();
            var machine = MakeMachine(state, SlotRules.TripleBar());
            BreakPoint? reached = null;
            machine.BreakPointReached += point => reached = point;

            Click(machine, "Spin Button");

            Assert.That(machine.Spinning, Is.True);
            Assert.That(state.RoundsPlayed, Is.EqualTo(1), "settled at the pull, so quitting mid-spin can't take it back");
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll + machine.LastSpin.Net));
            Assert.That(Text(machine, "Cash"), Is.EqualTo($"${PlayerState.StartingBankroll - 1}"), "the meter shows the bet gone, the win not yet in");
            Assert.That(machine.Lights, Is.EqualTo(LightPattern.Spinning));
            Assert.That(Find(machine, "Spin Button").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Stop"));
            Assert.That(Find(machine, "Bet up Button").IsInteractable(), Is.False);
            Assert.That(Find(machine, "Pays Button").IsInteractable(), Is.False);

            Click(machine, "Leave game Button");
            Assert.That(reached, Is.Null, "not while the reels turn");
        }

        [UnityTest]
        public IEnumerator TappingStop_LandsTheReels_AndAWinLightsUpAndCountsIn()
        {
            var state = new PlayerState();
            var machine = MakeMachine(state, AlwaysWins());
            Click(machine, "Max Button");
            Assert.That(machine.LastSpin, Is.Null, "Max only sets the bet; Spin pulls");
            Click(machine, "Spin Button");
            Assert.That(machine.LastSpin.Credits, Is.EqualTo(3));
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll + 3), "three credits back as six");

            Click(machine, "Spin Button");
            float waited = 0;
            while (machine.Spinning && waited < 2) { waited += Time.unscaledDeltaTime; yield return null; }
            Assert.That(machine.Spinning, Is.False);
            Assert.That(waited, Is.LessThan(SlotMachine.FirstStop + 2 * SlotMachine.NextStop), "the tap landed them early");
            Assert.That(machine.Lights, Is.EqualTo(LightPattern.Jackpot), "the machine's only pay is its top award");

            waited = 0;
            while (!Text(machine, "Cash").EndsWith($"${PlayerState.StartingBankroll + 3}") && waited < 3) { waited += Time.unscaledDeltaTime; yield return null; }
            Assert.That(Text(machine, "Cash"), Is.EqualTo($"${PlayerState.StartingBankroll + 3}"), "the win counted in");
            Assert.That(Text(machine, "Status"), Does.Contain("A A A").And.Contain("Win $6"));
        }

        [Test]
        public void GettingUp_BetweenPulls_RaisesTheBreakPoint()
        {
            var state = new PlayerState();
            var machine = MakeMachine(state, SlotRules.TripleBar());
            BreakPoint? reached = null;
            machine.BreakPointReached += point => reached = point;

            Click(machine, "Leave game Button");

            Assert.That(reached, Is.EqualTo(BreakPoint.GotUpFromTable));
            Assert.That(machine.GetComponentInChildren<Canvas>(true).gameObject.activeSelf, Is.False);
        }

        [Test]
        public void AnyGrid_BuildsItsReelsAndRows()
        {
            var rules = new SlotRules("five", "FIVE", 3,
                Enumerable.Repeat(new[] { "A", "B", "C", "D" }, 5).ToArray(),
                new[] { new[] { 1, 1, 1, 1, 1 }, new[] { 0, 1, 2, 1, 0 } },
                new[] { new SlotPay("A x3", 3, 5, "A") });
            var machine = MakeMachine(new PlayerState(), rules);
            var names = machine.GetComponentsInChildren<RectTransform>(true).Select(t => t.name).ToList();

            Assert.That(names.Count(n => n.StartsWith("Reel ")), Is.EqualTo(5));
            Assert.That(names.Count(n => n.StartsWith("Cell ")), Is.EqualTo(5 * (3 + 2)), "each reel's rows, and one above and below to turn in");
            Assert.That(names.Count(n => n.StartsWith("Payline ")), Is.EqualTo(0), "many lines draw none, or they'd strike through every row");
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$1"), "one credit on one line to start");
        }

        [Test]
        public void Broke_TheMachineWontTakeAPull()
        {
            var state = new PlayerState { BankrollNow = 0 };
            var machine = MakeMachine(state, SlotRules.TripleBar());
            Assert.That(Find(machine, "Spin Button").IsInteractable(), Is.False);
            Assert.That(Text(machine, "Status"), Does.Contain("broke"));
            Assert.That(Find(machine, "Leave game Button").IsInteractable(), Is.True);
        }

        [Test]
        public void TheBet_StepsDownAndUp_AndMaxSetsTheTopBetWithoutAPull()
        {
            var state = new PlayerState();
            var machine = MakeMachine(state, SlotRules.TripleBar());
            Assert.That(machine.Credits, Is.EqualTo(1));
            Assert.That(Find(machine, "Bet down Button").IsInteractable(), Is.False, "nothing under one credit");

            Click(machine, "Bet up Button");
            Assert.That(machine.Credits, Is.EqualTo(2));
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$2"));
            Click(machine, "Bet down Button");
            Assert.That(machine.Credits, Is.EqualTo(1));

            Click(machine, "Max Button");
            Assert.That(machine.Credits, Is.EqualTo(3));
            Assert.That(state.RoundsPlayed, Is.EqualTo(0));
            Assert.That(Find(machine, "Bet up Button").IsInteractable(), Is.False);
            Assert.That(Find(machine, "Max Button").IsInteractable(), Is.False);
        }

        [Test]
        public void Max_OnlyGoesAsHighAsYouCanCover()
        {
            var machine = MakeMachine(new PlayerState { BankrollNow = 2 }, SlotRules.TripleBar());
            Click(machine, "Max Button");
            Assert.That(machine.Credits, Is.EqualTo(2));
        }

        [Test]
        public void Pays_OpensTheGlass_ARowASymbol_AtYourBet_AndClosePutsItAway()
        {
            var machine = MakeMachine(new PlayerState(), SlotRules.TripleBar());
            Assert.That(machine.PaysShowing, Is.False);

            Click(machine, "Bet up Button");
            Click(machine, "Pays Button");
            Assert.That(machine.PaysShowing, Is.True);
            var texts = machine.GetComponentsInChildren<TMP_Text>(true).Select(t => t.text).ToList();
            Assert.That(texts, Does.Contain("In a row from the left, at your bet."), "one line, so no count of lines");
            Assert.That(texts, Does.Contain("$400"), "four 7s at two credits");
            var rows = machine.GetComponentsInChildren<RectTransform>(true).Where(t => t.parent != null && t.parent.name == "Paytable").Select(t => t.name).ToList();
            Assert.That(rows, Is.EqualTo(new[] { "Counts", "7 x4", "TRIPLE BAR x4", "DOUBLE BAR x4", "BELL x4", "SINGLE BAR x4", "CHERRY x4", "ANY BAR x4" }));

            Click(machine, "Close Pays Button");
            Click(machine, "Max Button");
            texts = machine.GetComponentsInChildren<TMP_Text>(true).Select(t => t.text).ToList();
            Assert.That(texts, Does.Contain("$1,200"), "four 7s at max bet, 400 a credit");
            Assert.That(machine.PaysShowing, Is.False);
        }

        [UnityTest]
        public IEnumerator BetweenPulls_TheCaptionReadsThePays_OneAtATime()
        {
            var machine = MakeMachine(new PlayerState(), SlotRules.TripleBar());
            Assert.That(Text(machine, "Status"), Is.EqualTo("7 x4 pays $200"));
            Click(machine, "Max Button");
            Assert.That(Text(machine, "Status"), Is.EqualTo("7 x4 pays $1,200"), "at the bet you've set");

            float waited = 0;
            while (Text(machine, "Status").StartsWith("7 x4") && waited < SlotMachine.CaptionSeconds + 1) { waited += Time.unscaledDeltaTime; yield return null; }
            Assert.That(Text(machine, "Status"), Is.EqualTo("7 x3 pays $120"));
        }

        [Test]
        public void ACabinetPicture_PutsTheReelsInItsWindow_AndDropsThePaintedCabinet()
        {
            var texture = new Texture2D(400, 500);
            var picture = Sprite.Create(texture, new Rect(0, 0, 400, 500), new Vector2(0.5f, 0.5f));
            var look = SlotLook.TripleBar();
            look.Art = new CabinetArt(picture, new Rect(0.2f, 0.3f, 0.6f, 0.4f));
            var machine = MakeMachine(new PlayerState(), SlotRules.TripleBar(), look);
            var parts = machine.GetComponentsInChildren<RectTransform>(true);

            var shown = parts.Single(t => t.name == "Cabinet Picture").GetComponent<Image>();
            Assert.That(shown.sprite, Is.SameAs(picture));
            Assert.That(parts.Single(t => t.name == "Cabinet").GetComponent<AspectRatioFitter>().aspectRatio, Is.EqualTo(0.8f).Within(1e-4));
            var window = parts.Single(t => t.name == "Window");
            Assert.That(window.anchorMin.x, Is.EqualTo(0.2f).Within(0.01f));
            Assert.That(window.anchorMax.y, Is.EqualTo(0.7f).Within(0.01f));
            Assert.That(window.GetSiblingIndex(), Is.LessThan(shown.transform.GetSiblingIndex()), "the picture's bezel lies over the reels");
            Assert.That(parts.Any(t => t.name == "Title" || t.name.StartsWith("Bulb ")), Is.False, "the picture has its own name and lamps");

            Object.Destroy(picture);
            Object.Destroy(texture);
        }

        [Test]
        public void AFullScene_HangsOverTheWholeScreen_InThePlatesPlace_WithTheReelsInItsWindow()
        {
            var texture = new Texture2D(400, 600);
            var picture = Sprite.Create(texture, new Rect(0, 0, 400, 600), new Vector2(0.5f, 0.5f));
            var look = SlotLook.LuckyLanes();
            look.Art = new CabinetArt(picture, new Rect(0.3f, 0.42f, 0.4f, 0.16f), fullScene: true);
            var machine = MakeMachine(new PlayerState(), SlotRules.LuckyLanes(), look);
            var parts = machine.GetComponentsInChildren<RectTransform>(true);

            var cabinet = parts.Single(t => t.name == "Cabinet");
            Assert.That(cabinet.parent.name, Is.EqualTo("Scene"), "not stood in the machine's space like a cutout");
            Assert.That(cabinet.GetComponent<AspectRatioFitter>().enabled, Is.False);
            Assert.That(parts.Single(t => t.name == "Window").anchorMin.x, Is.EqualTo(0.3f).Within(0.01f));
            Assert.That(machine.ShownArt, Is.SameAs(look.Art));

            Object.Destroy(picture);
            Object.Destroy(texture);
        }

        [Test]
        public void AWidePicture_IsTheOneShown_OnlyOnAWideScreen()
        {
            var texture = new Texture2D(60, 40);
            var tall = Sprite.Create(texture, new Rect(0, 0, 40, 40), new Vector2(0.5f, 0.5f));
            var wide = Sprite.Create(texture, new Rect(0, 0, 60, 40), new Vector2(0.5f, 0.5f));
            var look = SlotLook.LuckyLanes();
            look.Art = new CabinetArt(tall, new Rect(0.3f, 0.4f, 0.4f, 0.2f), fullScene: true);
            look.WideArt = new CabinetArt(wide, new Rect(0.35f, 0.4f, 0.3f, 0.2f), fullScene: true);
            var machine = MakeMachine(new PlayerState(), SlotRules.LuckyLanes(), look);

            var size = machine.GetComponentsInChildren<RectTransform>(true).Single(t => t.name == "Scene").rect.size;
            bool wideScreen = size.x > 0 ? size.x > size.y : Screen.width > Screen.height;
            Assert.That(machine.ShownArt, Is.SameAs(wideScreen ? look.WideArt : look.Art));

            Object.Destroy(tall);
            Object.Destroy(wide);
            Object.Destroy(texture);
        }

        [Test]
        public void WithNoPicture_TheCabinetIsPainted_WithItsNameAndBulbs()
        {
            var machine = MakeMachine(new PlayerState(), SlotRules.TripleBar());
            var parts = machine.GetComponentsInChildren<RectTransform>(true);
            Assert.That(Text(machine, "Title"), Is.EqualTo("TRIPLE BAR"));
            Assert.That(parts.Count(t => t.name.StartsWith("Bulb ")), Is.EqualTo(22));
            Assert.That(parts.Count(t => t.name.StartsWith("Payline ")), Is.EqualTo(4), "a one-line machine's line across each reel");
            Assert.That(parts.Any(t => t.name == "Cabinet Picture"), Is.False);
        }

        [Test]
        public void Lines_StepFromOneToFive_TheBetFollows_AndTheLiveLinesShow()
        {
            var machine = MakeMachine(new PlayerState(), SlotRules.LuckyLanes(), SlotLook.LuckyLanes());
            Assert.That(machine.LinesPlayed, Is.EqualTo(1), "the cheapest bet to start: one line");
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$1"));
            Assert.That(machine.LinesShowing, Is.False);
            Assert.That(Find(machine, "Lines Button").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Lines 1"));

            Click(machine, "Lines Button");
            Assert.That(machine.LinesShowing, Is.True, "the live lines are drawn across the reels");
            Click(machine, "Bet up Button");
            Assert.That(machine.LinesPlayed, Is.EqualTo(2));
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$4"), "two credits on each of two lines");

            var reels = machine.GetComponentsInChildren<RectTransform>(true).Single(t => t.name == "Reels");
            Assert.That(reels.GetComponent<HorizontalLayoutGroup>(), Is.Not.Null);
            foreach (var mark in new[] { "Line Flash", "Line Tabs" })
                Assert.That(reels.Find(mark).GetComponent<LayoutElement>().ignoreLayout, Is.True, "over the reels, not given a reel's room");
            var tabs = machine.GetComponentsInChildren<Image>(true).Where(i => i.name.EndsWith(" Tab")).ToList();
            Assert.That(tabs.Count, Is.EqualTo(10), "a tab at each end of each line");
            Assert.That(tabs.Count(t => t.name.StartsWith("Line 1 ") || t.name.StartsWith("Line 2 ")), Is.EqualTo(4));
            Assert.That(tabs.Where(t => t.name.StartsWith("Line 3 ")).All(t => t.color.g < 0.4f), Is.True, "an unplayed line's tabs are dim");
            Canvas.ForceUpdateCanvases();
            var strips = machine.GetComponentsInChildren<RectTransform>(true).Where(t => t.name.StartsWith("Reel ")).Select(Corners).ToList();
            foreach (var tab in tabs)
                Assert.That(strips.Any(s => s.Overlaps(Corners(tab.rectTransform))), Is.False, $"{tab.name} sits in the strip beside the reels, not over a symbol");
            var placed = tabs.Select(t => Corners(t.rectTransform)).ToList();
            for (int i = 0; i < placed.Count; i++)
                for (int j = i + 1; j < placed.Count; j++)
                    Assert.That(placed[i].Overlaps(placed[j]), Is.False, $"{tabs[i].name} and {tabs[j].name} stack, not overlap");

            Click(machine, "Max Button");
            Assert.That(machine.LinesPlayed, Is.EqualTo(5));
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$15"), "every line, then every credit");

            Click(machine, "Lines Button");
            Assert.That(machine.LinesPlayed, Is.EqualTo(1), "round to one after the last");
        }

        [Test]
        public void EverySitting_StartsOnTheCheapestBet()
        {
            var state = new PlayerState();
            var machine = MakeMachine(state, SlotRules.LuckyLanes(), SlotLook.LuckyLanes());
            Click(machine, "Max Button");
            Click(machine, "Leave game Button");
            machine.SitDown(state, new ClockPace());
            Assert.That(machine.LinesPlayed, Is.EqualTo(1));
            Assert.That(machine.Credits, Is.EqualTo(1));
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$1"));
        }

        [Test]
        public void APull_OnOneLine_CostsOneLine_AndPaysOnlyIt()
        {
            var state = new PlayerState();
            var machine = MakeMachine(state, SlotRules.LuckyLanes(), SlotLook.LuckyLanes());
            Click(machine, "Spin Button");
            Assert.That(machine.LastSpin.Lines, Is.EqualTo(1));
            Assert.That(machine.LastSpin.Bet, Is.EqualTo(1));
            Assert.That(machine.LastSpin.Wins.All(w => w.Line == 0), Is.True);
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll - 1 + machine.LastSpin.Payout));
            Assert.That(machine.LinesShowing, Is.False, "a pull clears the drawn lines");
        }

        [Test]
        public void Short_MaxPlaysTheLinesYouCanCover_AndLinesStopsThere()
        {
            var machine = MakeMachine(new PlayerState { BankrollNow = 3 }, SlotRules.LuckyLanes(), SlotLook.LuckyLanes());
            Click(machine, "Max Button");
            Assert.That(machine.LinesPlayed, Is.EqualTo(3), "Max plays the lines you can cover");
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$3"));
            Click(machine, "Lines Button");
            Assert.That(machine.LinesPlayed, Is.EqualTo(1), "four lines are past what you have, so back to one");
        }

        [UnityTest]
        public IEnumerator Zoom_BringsTheReelsOutOverTheCabinet_AsBigAsFits_AndBackAgain()
        {
            var machine = MakeMachine(new PlayerState(), SlotRules.TripleBar());
            var parts = machine.GetComponentsInChildren<RectTransform>(true);
            var glass = parts.Single(t => t.name == "Window Glass");
            var window = parts.Single(t => t.name == "Window");
            var zoom = parts.Single(t => t.name == "Zoom");
            var space = parts.Single(t => t.name == "Machine");
            Assert.That(glass.parent, Is.SameAs(window), "in the cabinet to start");
            Assert.That(zoom.gameObject.activeSelf, Is.False);

            Click(machine, "Zoom Button");
            Assert.That(machine.Zoomed, Is.True);
            Assert.That(Find(machine, "Zoom Button").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Zoom out"));
            Assert.That(glass.parent, Is.SameAs(zoom), "over the cabinet, under the header and bar");
            Assert.That(zoom.GetSiblingIndex(), Is.GreaterThan(space.GetSiblingIndex()));
            Assert.That(zoom.GetSiblingIndex(), Is.LessThan(parts.Single(t => t.name == "Bar").GetSiblingIndex()));

            float waited = 0;
            while (waited < 1) { waited += Time.unscaledDeltaTime; yield return null; }
            var shown = Corners(glass);
            var room = Corners(space);
            Assert.That(shown.xMin, Is.GreaterThanOrEqualTo(room.xMin - 1));
            Assert.That(shown.xMax, Is.LessThanOrEqualTo(room.xMax + 1));
            Assert.That(shown.yMin, Is.GreaterThanOrEqualTo(room.yMin - 1));
            Assert.That(shown.yMax, Is.LessThanOrEqualTo(room.yMax + 1));
            Assert.That(Mathf.Max(shown.width / room.width, shown.height / room.height), Is.EqualTo(1).Within(0.01f),
                "as big as fits, touching the space's sides or its top and bottom");
            Assert.That(shown.center.x, Is.EqualTo(room.center.x).Within(1), "centred");

            Click(machine, "Zoom Button");
            waited = 0;
            while (waited < 1) { waited += Time.unscaledDeltaTime; yield return null; }
            Assert.That(machine.Zoomed, Is.False);
            Assert.That(glass.parent, Is.SameAs(window), "back in the cabinet");
            Assert.That(zoom.gameObject.activeSelf, Is.False);
            Assert.That(Find(machine, "Zoom Button").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Zoom"));
        }

        [Test]
        public void TheBar_PutsTheButtonsYouPressMost_AtItsOuterEnds()
        {
            var machine = MakeMachine(new PlayerState(), SlotRules.LuckyLanes(), SlotLook.LuckyLanes());
            string[] Order(string part) => machine.GetComponentsInChildren<RectTransform>(true).Single(t => t.name == part)
                .Cast<Transform>().Select(t => t.name).Where(n => n.EndsWith(" Button") || n == "Bet Display").ToArray();

            Assert.That(Order("Bet Part"), Is.EqualTo(new[] { "Lines Button", "Max Button", "Bet down Button", "Bet Display", "Bet up Button" }));
            Assert.That(Order("Play Part"), Is.EqualTo(new[] { "Zoom Button", "Pays Button", "Spin Button" }));
        }

        static Rect Corners(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        [Test]
        public void AOneLineMachine_HasNoLinesButton()
        {
            var machine = MakeMachine(new PlayerState(), SlotRules.TripleBar());
            Assert.That(Find(machine, "Lines Button").gameObject.activeSelf, Is.False);
            Assert.That(machine.GetComponentsInChildren<Image>(true).Any(i => i.name.EndsWith(" Tab")), Is.False);
        }

        SlotMachine MakeMachine(PlayerState state, SlotRules rules, SlotLook look = null)
        {
            var go = new GameObject("Slots");
            _made.Add(go);
            var machine = go.AddComponent<SlotMachine>();
            machine.Init(rules, null, 0.5f, look ?? SlotLook.TripleBar(), new System.Random(3));
            machine.SitDown(state, new ClockPace());
            return machine;
        }

        static string Text(Component on, string name) =>
            on.GetComponentsInChildren<TMP_Text>(true).First(t => t.name == name).text;

        static Button Find(Component on, string name) => on.GetComponentsInChildren<Button>(true).First(b => b.name == name);

        /// <summary>A tap: it only lands on a button that's on screen and usable, as on a phone.</summary>
        static void Click(Component on, string name)
        {
            var button = Find(on, name);
            if (button.IsInteractable() && button.gameObject.activeInHierarchy) button.onClick.Invoke();
        }
    }
}
