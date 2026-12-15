using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.PullTabs;
using Starflare.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// Pull tabs over the bar: a handful settles the moment it's bought and the box is kept with
    /// it, the tickets are a row you go through, each marked sealed, lost or won, a tab tears off
    /// when it's dragged far enough up, you can't walk off with tabs unpulled, the prize card
    /// follows the box but never gives a ticket away before its tab, and the box is the same one
    /// when you step up again.
    /// </summary>
    public class PullTabCounterTests
    {
        const string Box = "kasias-tap";

        readonly List<GameObject> _made = new List<GameObject>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var go in _made) Object.Destroy(go);
            _made.Clear();
        }

        [Test]
        public void SteppingUp_ShowsAFreshBox_AndTheHandfulsToBuy()
        {
            var counter = MakeCounter(new PlayerState());
            Assert.That(counter.Deal.Number, Is.EqualTo(1));
            Assert.That(Text(counter, "Tickets Left"), Is.EqualTo("300 of 300 tickets left"));
            Assert.That(Text(counter, "Card Title"), Does.Contain("BOX 1"));
            foreach (string label in new[] { "1 for $1", "5 for $5", "10 for $10" })
                Assert.That(Find(counter, label + " Button").gameObject.activeInHierarchy, Is.True, label);
            Assert.That(Find(counter, "Open the rest Button").gameObject.activeInHierarchy, Is.False);
        }

        [Test]
        public void Buying_SettlesAtOnce_KeepsTheBox_AndYouCantLeaveUntilTheTabsArePulled()
        {
            var state = new PlayerState();
            var counter = MakeCounter(state);
            BreakPoint? reached = null;
            counter.BreakPointReached += point => reached = point;

            Click(counter, "5 for $5 Button");

            Assert.That(counter.Tickets.Count, Is.EqualTo(5));
            Assert.That(state.RoundsPlayed, Is.EqualTo(1), "one handful, one round");
            int won = counter.Tickets.Sum(t => t.Prize);
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll - 5 + won));
            Assert.That(Text(counter, "Cash"), Is.EqualTo($"${PlayerState.StartingBankroll - 5}"), "the price gone, no prize showing yet");
            Assert.That(state.BoxAt(Box).TicketsLeft, Is.EqualTo(295), "the box is saved with the sale");
            Assert.That(Text(counter, "Tickets Left"), Is.EqualTo("295 of 300 tickets left"));

            Click(counter, "Leave game Button");
            Assert.That(reached, Is.Null, "not with tabs still on");
            Assert.That(Find(counter, "1 for $1 Button").gameObject.activeInHierarchy, Is.False, "no buying more till these are open");

            Click(counter, "Open the rest Button");
            Assert.That(counter.AllOpen, Is.True);
            Assert.That(Text(counter, "Cash"), Is.EqualTo($"${state.BankrollNow}"));
            Assert.That(Text(counter, "Status"), Does.Contain(won > 0 ? "Winners" : "No winners"));

            Click(counter, "Leave game Button");
            Assert.That(reached, Is.EqualTo(BreakPoint.GotUpFromTable));
        }

        [Test]
        public void ATab_TearsOffWhenDraggedFarEnough_AndAWinShowsItsPrize()
        {
            var state = new PlayerState();
            var counter = MakeCounter(state, seed: 1);
            PullTabView winner = null;
            string cardBefore = null;
            for (int i = 0; i < 40 && winner == null; i++)
            {
                string[] lines = Lines(counter);
                Click(counter, "1 for $1 Button");
                if (counter.Current.Ticket.IsWinner)
                {
                    winner = counter.Current;
                    cardBefore = Text(counter, $"Left ${winner.Ticket.Prize}");
                    Assert.That(Lines(counter), Is.EqualTo(lines), "the card waits for the tab");
                }
                else Click(counter, "Open the rest Button");
            }
            Assert.That(winner, Is.Not.Null, "a winner within forty tickets");

            int before = state.BankrollNow - winner.Ticket.Prize;
            int tab = winner.Ticket.WinningTab;
            var peel = winner.Tab(tab);
            peel.DragTo(TabPeel.TearsAt / 2);
            peel.Release();
            Assert.That(winner.IsOpen(tab), Is.False, "not far enough: it lies back down");

            peel.DragTo(TabPeel.TearsAt + 0.1f);
            peel.Release();
            Assert.That(winner.IsOpen(tab), Is.True);
            Assert.That(peel.Torn, Is.True);
            Assert.That(winner.Rect.Find($"Win {tab + 1}").gameObject.activeSelf, Is.True, "the winning row is framed");
            Assert.That(Text(counter, "Cash"), Is.EqualTo($"${before + winner.Ticket.Prize}"), "the prize shows once its tab is pulled");
            Assert.That(Text(counter, $"Left ${winner.Ticket.Prize}"), Is.Not.EqualTo(cardBefore), "and comes off the card");
        }

        [Test]
        public void AHandful_IsARowYouGoThrough_EachMarkedSealedLostOrWon()
        {
            var counter = MakeCounter(new PlayerState(), seed: 7);
            Click(counter, "5 for $5 Button");
            Assert.That(counter.Index, Is.EqualTo(0));
            Assert.That(Text(counter, "Ticket Count"), Does.StartWith("Ticket 1 of 5"));
            Assert.That(counter.Hand[0].Focused, Is.True);
            Assert.That(counter.Hand[1].Focused, Is.False, "only the ticket in front tears");

            counter.Next();
            Assert.That(counter.Index, Is.EqualTo(0), "not till it's open");

            counter.GoTo(3);
            Assert.That(counter.Index, Is.EqualTo(3), "swiped, or tapped, to another");
            Assert.That(counter.Hand[3].Focused, Is.True);

            counter.Current.PullAll();
            Assert.That(Marker(counter, 4), Is.EqualTo(counter.Tickets[3].IsWinner ? $"${counter.Tickets[3].Prize}" : "\u2013"));
            Assert.That(Marker(counter, 1), Is.Empty, "still sealed");
            counter.Next();
            Assert.That(counter.Index, Is.EqualTo(4), "the next sealed one");
            counter.Current.PullAll();
            counter.Next();
            Assert.That(counter.Index, Is.EqualTo(0), "round to the first still sealed");

            Click(counter, "Open the rest Button");
            Assert.That(counter.AllOpen, Is.True);
            int shown = counter.Tickets.Sum(t => t.Prize);
            Assert.That(Text(counter, "Ticket Count"), Is.EqualTo($"Ticket 1 of 5" + (shown > 0 ? $"   \u00b7   won ${shown}" : "")));
        }

        static string Marker(Component on, int number) =>
            on.GetComponentsInChildren<Transform>(true).First(t => t.name == $"Marker {number}").GetComponentInChildren<TMP_Text>(true).text;

        [Test]
        public void TappingTheCard_ShowsItUpClose_TillATapAnywhere()
        {
            var counter = MakeCounter(new PlayerState());
            Click(counter, "10 for $10 Button");
            string[] onTheCounter = Lines(counter);
            Click(counter, "Prize Card");
            Assert.That(counter.ShowingCloseUp, Is.True, "the card, up close");
            var closeUp = counter.GetComponentsInChildren<Transform>(true).First(t => t.name == "Card Close Up");
            var lines = closeUp.GetComponentsInChildren<TMP_Text>(true).Where(t => t.name.StartsWith("Left $")).Select(t => t.text);
            Assert.That(lines, Is.EqualTo(onTheCounter), "saying what the card on the counter says");

            closeUp.GetComponent<Button>().onClick.Invoke();
            Assert.That(counter.ShowingCloseUp, Is.False);
        }

        [Test]
        public void SteppingUpAgain_FindsTheSameBox()
        {
            var state = new PlayerState();
            var counter = MakeCounter(state);
            Click(counter, "10 for $10 Button");
            Click(counter, "Open the rest Button");
            Click(counter, "Leave game Button");

            var again = MakeCounter(state, seed: 4);
            Assert.That(again.Deal.TicketsLeft, Is.EqualTo(290));
            Assert.That(again.Deal.WinnersLeft, Is.EqualTo(counter.Deal.WinnersLeft));
        }

        [Test]
        public void TheCard_CrossesOffABigPrizeOnceItsCashed()
        {
            var state = new PlayerState();
            // The hundred is the only winner left, in the box's last ticket.
            state.ApplyBoxSale(new TicketBox { Id = Box, Number = 2, TicketsLeft = 1, WinnersLeft = new[] { 1, 0, 0, 0 } }, 0, 0);
            var counter = MakeCounter(state);
            Assert.That(Struck(counter, "$100"), Is.False);
            Assert.That(Text(counter, "Left $100"), Is.EqualTo("still in"));
            Assert.That(Struck(counter, "$20"), Is.True, "both twenties are gone");

            Click(counter, "1 for $1 Button");
            Assert.That(counter.Tickets[0].Prize, Is.EqualTo(100));
            Assert.That(counter.Deal.Number, Is.EqualTo(3), "the last ticket: Kasia opens a new box");
            Click(counter, "Open the rest Button");
            Assert.That(Text(counter, "Status"), Does.Contain("Kasia opens a new one"));
            Assert.That(Struck(counter, "$100"), Is.False, "the new box's card is clean");
            Assert.That(counter.TopPrizesCashed(state), Is.EqualTo(2), "box 1's and box 2's");
        }

        [Test]
        public void ABrokePlayer_CantBuy()
        {
            var state = new PlayerState();
            state.Spend(state.BankrollNow);
            var counter = MakeCounter(state);
            Assert.That(Find(counter, "1 for $1 Button").interactable, Is.False);
            Click(counter, "1 for $1 Button");
            Assert.That(counter.Tickets, Is.Empty);
            Assert.That(Text(counter, "Status"), Does.Contain("broke"));
        }

        PullTabCounter MakeCounter(PlayerState state, int seed = 3)
        {
            var go = new GameObject("Pull Tabs");
            _made.Add(go);
            var counter = go.AddComponent<PullTabCounter>();
            counter.Init(PullTabGame.LastCall(), Box, null, 0.5f, PullTabLook.LastCall(), new System.Random(seed));
            counter.SitDown(state, new ClockPace());
            return counter;
        }

        static bool Struck(Component on, string amount) =>
            on.GetComponentsInChildren<Transform>(true).First(t => t.name == $"Line {amount}")
                .GetComponentsInChildren<Transform>(true).Any(t => t.name == "Cashed" && t.gameObject.activeSelf);

        /// <summary>What the prize card says is left on each line.</summary>
        static string[] Lines(Component on) =>
            on.GetComponentsInChildren<TMP_Text>(true).Where(t => t.name.StartsWith("Left $")).Select(t => t.text).ToArray();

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
