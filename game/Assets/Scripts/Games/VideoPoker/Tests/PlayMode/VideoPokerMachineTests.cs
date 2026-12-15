using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.State;
using Starflare.Ui;
using Starflare.VideoPoker;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// The video poker machine at the glass, as the slots are: its screen (paytable over the
    /// cards) in the cabinet's window, or a painted cabinet until the picture's drawn, and the
    /// kit's glass bar along the bottom. A hand settles on the draw, and you can't get up mid-hand.
    /// </summary>
    public class VideoPokerMachineTests
    {
        readonly List<Object> _made = new List<Object>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var made in _made) Object.Destroy(made);
            _made.Clear();
        }

        [Test]
        public void AHand_SettlesOnTheDraw_AndYouCantGetUpMidHand()
        {
            var state = new PlayerState();
            var machine = MakeMachine(state);
            BreakPoint? reached = null;
            machine.BreakPointReached += point => reached = point;
            Assert.That(Text(machine, "Status"), Is.EqualTo("Pick a bet and deal"));

            Click(machine, "Deal Button");
            Assert.That(machine.Round, Is.Not.Null);
            Assert.That(Find(machine, "Deal Button").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Draw"));
            Assert.That(Find(machine, "Bet up Button").IsInteractable(), Is.False, "the bet's fixed once dealt");
            Click(machine, "Leave game Button");
            Assert.That(reached, Is.Null, "not mid-hand");
            Assert.That(state.RoundsPlayed, Is.EqualTo(0));

            Click(machine, "Deal Button");
            Assert.That(state.RoundsPlayed, Is.EqualTo(1));
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll + machine.Round.Net));
            Assert.That(Find(machine, "Deal Button").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Deal"));

            Click(machine, "Leave game Button");
            Assert.That(reached, Is.EqualTo(BreakPoint.GotUpFromTable));
        }

        [Test]
        public void TappingACard_HoldsIt_AndTheDrawKeepsIt()
        {
            var machine = MakeMachine(new PlayerState());
            Click(machine, "Deal Button");
            var first = machine.Round.Cards[0];
            Find(machine, "Card 1").onClick.Invoke();
            Assert.That(machine.Round.IsHeld(0), Is.True);
            Assert.That(machine.GetComponentsInChildren<TMP_Text>(true).Single(t => t.name == "Held 1").enabled, Is.True);

            Click(machine, "Deal Button");
            Assert.That(machine.Round.Cards[0], Is.EqualTo(first));
        }

        /// <summary>
        /// The hand's end is plain on the glass: a win blinks gold edges round the cards that
        /// make it and says WIN with the pay; a loss greys every card and says NO WIN.
        /// </summary>
        [Test]
        public void ASettledHand_LightsTheWinningCards_OrSaysNoWin()
        {
            var machine = MakeMachine(new PlayerState { BankrollNow = 10000 });
            var edges = machine.GetComponentsInChildren<Image>(true).Where(i => i.name.StartsWith("Win Edge")).OrderBy(i => i.name).ToArray();
            var result = machine.GetComponentsInChildren<TMP_Text>(true).Single(t => t.name == "Result");
            var faces = Enumerable.Range(1, 5).Select(n => Find(machine, $"Card {n}").GetComponent<Image>()).ToArray();
            Assert.That(edges, Has.Length.EqualTo(5));

            bool sawWin = false, sawLoss = false;
            for (int hand = 0; hand < 300 && !(sawWin && sawLoss); hand++)
            {
                Click(machine, "Deal Button");
                Assert.That(result.enabled, Is.False, "nothing said while you're holding");
                Assert.That(edges.Any(e => e.enabled), Is.False);
                Click(machine, "Deal Button");

                var round = machine.Round;
                Assert.That(result.enabled, Is.True);
                if (round.Rank == PokerHandRank.Nothing)
                {
                    sawLoss = true;
                    Assert.That(result.text, Is.EqualTo("NO WIN"));
                    Assert.That(edges.Any(e => e.enabled), Is.False);
                    Assert.That(faces.All(f => f.color.r < 0.8f), Is.True, "every card greys out");
                    Assert.That(Text(machine, "Status"), Is.EqualTo("No win. Deal again"));
                }
                else
                {
                    sawWin = true;
                    Assert.That(result.text, Is.EqualTo($"WIN {UiKit.Money(round.Payout)}"));
                    Assert.That(machine.WinShowing, Is.True, "lit as the hand settles");
                    for (int i = 0; i < 5; i++)
                    {
                        Assert.That(edges[i].enabled, Is.EqualTo(round.Scores(i)), $"card {i + 1}'s edge");
                        Assert.That(faces[i].color.r < 0.8f, Is.EqualTo(!round.Scores(i)), $"card {i + 1}'s grey");
                    }
                }
            }
            Assert.That(sawWin && sawLoss, Is.True, "the seeded deck dealt both a win and a loss");
        }

        [Test]
        public void TheBet_StepsWithMinusAndPlus_AndMaxSetsTheTopBetWithoutDealing()
        {
            var machine = MakeMachine(new PlayerState(), new VideoPokerRules { CreditValue = 5 });
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$5"));
            Assert.That(Find(machine, "Bet down Button").IsInteractable(), Is.False);

            Click(machine, "Bet up Button");
            Assert.That(machine.Credits, Is.EqualTo(2));
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$10"));

            Click(machine, "Max Button");
            Assert.That(machine.Credits, Is.EqualTo(5));
            Assert.That(machine.Round, Is.Null, "Max only sets the bet; Deal deals, as at the slots");
            Assert.That(Text(machine, "Bet"), Is.EqualTo("$25"));
            Assert.That(Find(machine, "Max Button").IsInteractable(), Is.False, "already at the top");

            Click(machine, "Bet down Button");
            Assert.That(machine.Credits, Is.EqualTo(4));
        }

        [Test]
        public void Short_MaxIsWhatYouCanCover()
        {
            var machine = MakeMachine(new PlayerState { BankrollNow = 3 });
            Click(machine, "Max Button");
            Assert.That(machine.Credits, Is.EqualTo(3));
        }

        [Test]
        public void TheBar_PutsTheButtonsYouPressMost_AtItsOuterEnds_AndHasNoPaysButton()
        {
            var machine = MakeMachine(new PlayerState());
            string[] Order(string part) => machine.GetComponentsInChildren<RectTransform>(true).Single(t => t.name == part)
                .Cast<Transform>().Select(t => t.name).Where(n => n.EndsWith(" Button") || n == "Bet Display").ToArray();

            Assert.That(Order("Bet Part"), Is.EqualTo(new[] { "Max Button", "Bet down Button", "Bet Display", "Bet up Button" }));
            Assert.That(Order("Play Part"), Is.EqualTo(new[] { "Zoom Button", "Deal Button" }));
            Assert.That(machine.GetComponentsInChildren<Button>(true).Any(b => b.name == "Pays Button"), Is.False,
                "the paytable is on the machine's glass the whole time");
        }

        [Test]
        public void WithNoPicture_TheCabinetIsPainted_WithItsNameOverTheScreen()
        {
            var machine = MakeMachine(new PlayerState(), look: VideoPokerLook.Bridgehead());
            var parts = machine.GetComponentsInChildren<RectTransform>(true);
            Assert.That(Text(machine, "Title"), Is.EqualTo("VIDEO POKER"));
            Assert.That(parts.Any(t => t.name == "Cabinet Picture"), Is.False);
            Assert.That(parts.Single(t => t.name == "Screen").IsChildOf(parts.Single(t => t.name == "Window")), Is.True);
        }

        [Test]
        public void ACabinetPicture_PutsTheScreenInItsWindow_ScaledToFit_UnderTheBezel()
        {
            var look = VideoPokerLook.Bridgehead();
            look.Art = new CabinetArt(Picture(400, 600), new Rect(0.25f, 0.45f, 0.5f, 0.25f), fullScene: true);
            var machine = MakeMachine(new PlayerState(), look: look);
            var parts = machine.GetComponentsInChildren<RectTransform>(true);

            var shown = parts.Single(t => t.name == "Cabinet Picture");
            var window = parts.Single(t => t.name == "Window");
            Assert.That(shown.GetComponent<Image>().sprite, Is.SameAs(look.Art.Picture));
            Assert.That(window.anchorMin.x, Is.EqualTo(0.25f).Within(0.01f));
            Assert.That(window.GetSiblingIndex(), Is.LessThan(shown.GetSiblingIndex()), "the picture's bezel lies over the glass");
            Assert.That(parts.Any(t => t.name == "Title"), Is.False, "the picture has its own name");
            Assert.That(machine.ShownArt, Is.SameAs(look.Art));

            Canvas.ForceUpdateCanvases();
            var glass = Corners(parts.Single(t => t.name == "Window Glass"));
            var screen = Corners(parts.Single(t => t.name == "Screen"));
            Assert.That(glass.width, Is.GreaterThan(0));
            Assert.That(screen.width, Is.EqualTo(glass.width).Within(1), "the glass's contents fill its width");
            Assert.That(screen.height, Is.EqualTo(glass.height).Within(1), "and its height");
        }

        [Test]
        public void AWideScreen_SetsThePaytableBesideTheCards_ATallOneOverThem()
        {
            var look = VideoPokerLook.Lanes();
            look.Art = new CabinetArt(Picture(1000, 400), new Rect(0.1f, 0.3f, 0.8f, 0.4f), fullScene: true);
            var wide = MakeMachine(new PlayerState(), look: look);
            Assert.That(Paytable(wide).parent.name, Is.EqualTo("Paytable Pane"));

            var tallLook = VideoPokerLook.Lanes();
            tallLook.Art = new CabinetArt(Picture(400, 600), new Rect(0.25f, 0.45f, 0.5f, 0.25f), fullScene: true);
            var tall = MakeMachine(new PlayerState(), look: tallLook);
            Assert.That(Paytable(tall).parent.name, Is.EqualTo("Play Pane"));
            Assert.That(Paytable(tall).GetSiblingIndex(), Is.EqualTo(0), "over the cards");
        }

        [UnityTest]
        public IEnumerator Zoom_BringsTheScreenOutOverTheCabinet_AsBigAsFits_AndBackAgain()
        {
            var machine = MakeMachine(new PlayerState());
            var parts = machine.GetComponentsInChildren<RectTransform>(true);
            var glass = parts.Single(t => t.name == "Window Glass");
            var window = parts.Single(t => t.name == "Window");
            var zoom = parts.Single(t => t.name == "Zoom");
            var space = parts.Single(t => t.name == "Machine");
            Assert.That(glass.parent, Is.SameAs(window), "in the cabinet to start");

            Click(machine, "Zoom Button");
            Assert.That(machine.Zoomed, Is.True);
            Assert.That(glass.parent, Is.SameAs(zoom));
            Assert.That(Find(machine, "Zoom Button").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Zoom out"));

            float waited = 0;
            while (waited < 1) { waited += Time.unscaledDeltaTime; yield return null; }
            var shown = Corners(glass);
            var room = Corners(space);
            Assert.That(Mathf.Max(shown.width / room.width, shown.height / room.height), Is.EqualTo(1).Within(0.01f), "as big as fits");

            Click(machine, "Deal Button");
            Find(machine, "Card 2").onClick.Invoke();
            Assert.That(machine.Round.IsHeld(1), Is.True, "the cards still hold when zoomed");

            Click(machine, "Zoom Button");
            waited = 0;
            while (waited < 1) { waited += Time.unscaledDeltaTime; yield return null; }
            Assert.That(glass.parent, Is.SameAs(window), "back in the cabinet");
            Assert.That(zoom.gameObject.activeSelf, Is.False);
        }

        static RectTransform Paytable(Component machine) =>
            machine.GetComponentsInChildren<RectTransform>(true).Single(t => t.name == "Paytable");

        Sprite Picture(int width, int height)
        {
            var texture = new Texture2D(width, height);
            var picture = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f));
            _made.Add(picture);
            _made.Add(texture);
            return picture;
        }

        VideoPokerMachine MakeMachine(PlayerState state, VideoPokerRules rules = null, VideoPokerLook look = null)
        {
            var go = new GameObject("Video Poker");
            _made.Add(go);
            var machine = go.AddComponent<VideoPokerMachine>();
            machine.Init(null, 0.5f, rules, look, new System.Random(3));
            machine.SitDown(state, new ClockPace());
            return machine;
        }

        static Rect Corners(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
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
