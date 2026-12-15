using System;
using System.Linq;
using NUnit.Framework;
using Starflare.PullTabs;

namespace Starflare.Tests
{
    /// <summary>
    /// Pull tabs: a box holds a fixed set of winners drawn without replacement, so a whole box
    /// pays exactly its prize list; a ticket shows its prize behind one tab and nothing behind
    /// the rest; a box retuned since the save is put aside for a fresh one.
    /// </summary>
    public class PullTabTests
    {
        static readonly PullTabGame Game = PullTabGame.LastCall();

        [Test]
        public void LastCall_PaysBackLikeARealDeal()
        {
            Assert.That(Game.Price, Is.EqualTo(1));
            Assert.That(Game.Prizes.Select(p => p.Amount), Is.Ordered.Descending, "the flare reads biggest first");
            Assert.That(Game.ReturnToPlayer, Is.InRange(0.65, 0.80));
            Assert.That(Game.OddsOneIn, Is.InRange(3.0, 8.0));
            Assert.That(Game.TopPrize, Is.EqualTo(100));
        }

        [Test]
        public void AWholeBox_PaysExactlyItsPrizeList()
        {
            var deal = PullTabDeal.Open(Game);
            var random = new Random(11);
            int paid = 0, winners = 0;
            for (int i = 0; i < Game.BoxSize; i++)
            {
                int prize = deal.Draw(random);
                paid += prize;
                if (prize > 0) winners++;
            }
            Assert.That(deal.SoldOut, Is.True);
            Assert.That(paid, Is.EqualTo(Game.PaidPerBox));
            Assert.That(winners, Is.EqualTo(Game.Winners));
            Assert.That(deal.WinnersLeft, Is.All.EqualTo(0));
            Assert.Throws<InvalidOperationException>(() => deal.Draw(random));
        }

        [Test]
        public void TheOdds_MoveAsTheBoxEmpties()
        {
            var deal = PullTabDeal.Open(Game);
            Assert.That(deal.ReturnNow, Is.EqualTo(Game.ReturnToPlayer).Within(1e-9));

            // Ten tickets left and the hundred still in: worth more than they cost.
            var late = PullTabDeal.Resume(Game, 1, 10, new[] { 1, 0, 0, 2 });
            Assert.That(late.PrizesLeft, Is.EqualTo(102));
            Assert.That(late.ReturnNow, Is.GreaterThan(1));

            // The same ten without it: hardly anything left to win.
            var picked = PullTabDeal.Resume(Game, 1, 10, new[] { 0, 0, 0, 2 });
            Assert.That(picked.ReturnNow, Is.LessThan(0.5));
        }

        [Test]
        public void Drawing_TakesTheTicketAndItsPrizeOutOfTheBox()
        {
            var deal = PullTabDeal.Resume(Game, 1, 2, new[] { 1, 0, 0, 0 });
            var random = new Random(5);
            int first = deal.Draw(random), second = deal.Draw(random);
            Assert.That(new[] { first, second }, Is.EquivalentTo(new[] { 100, 0 }), "the one winner, and the one loser");
            Assert.That(deal.TicketsLeft, Is.EqualTo(0));
            Assert.That(deal.WinnersLeft[0], Is.EqualTo(0));
        }

        [Test]
        public void SellingOutTheBox_OpensTheNextOne()
        {
            var deal = PullTabDeal.Resume(Game, 1, 3, new[] { 0, 0, 1, 0 });
            var sale = deal.Sell(5, new Random(2));

            Assert.That(sale.Tickets.Count, Is.EqualTo(5));
            Assert.That(sale.BoxesOpened, Is.EqualTo(1));
            Assert.That(sale.Tickets.Take(3).Sum(t => t.Prize), Is.EqualTo(5), "the old box's last three hold its last $5");
            Assert.That(sale.Cost, Is.EqualTo(5));
            Assert.That(sale.Net, Is.EqualTo(sale.Won - 5));
            Assert.That(deal.Number, Is.EqualTo(2));
            Assert.That(deal.TicketsSold, Is.EqualTo(2));
            Assert.That(sale.FromThisBox, Is.EqualTo(2), "the last two came out of the new box");
        }

        [Test]
        public void ASaleFromOneBox_IsAllFromThatBox()
        {
            var sale = PullTabDeal.Open(Game).Sell(10, new Random(5));
            Assert.That(sale.BoxesOpened, Is.EqualTo(0));
            Assert.That(sale.FromThisBox, Is.EqualTo(10));
        }

        [Test]
        public void TheLastTicket_LeavesAFreshBoxOnTheFlare()
        {
            var deal = PullTabDeal.Resume(Game, 4, 1, new[] { 0, 0, 0, 1 });
            var sale = deal.Sell(1, new Random(1));
            Assert.That(sale.Won, Is.EqualTo(1));
            Assert.That(sale.BoxesOpened, Is.EqualTo(1));
            Assert.That(sale.FromThisBox, Is.EqualTo(0), "the one ticket was the old box's last");
            Assert.That(deal.Number, Is.EqualTo(5));
            Assert.That(deal.TicketsLeft, Is.EqualTo(Game.BoxSize));
            Assert.That(deal.WinnersLeft, Is.EqualTo(Game.Prizes.Select(p => p.Count)));
        }

        [Test]
        public void TopPrizesCashed_CountsEveryBoxAtTheBar()
        {
            Assert.That(PullTabDeal.Open(Game).TopPrizesCashed, Is.EqualTo(0));
            Assert.That(PullTabDeal.Resume(Game, 1, 100, new[] { 0, 2, 8, 40 }).TopPrizesCashed, Is.EqualTo(1));
            Assert.That(PullTabDeal.Resume(Game, 3, 100, new[] { 1, 2, 8, 40 }).TopPrizesCashed, Is.EqualTo(2));
        }

        [TestCase(0, 0)]
        [TestCase(301, 0)]
        [TestCase(5, 9)]
        public void ABoxThatCantBeThisGames_IsntResumed(int ticketsLeft, int capsLeft)
        {
            Assert.That(PullTabDeal.Resume(Game, 1, ticketsLeft, new[] { 0, 0, 0, capsLeft }), Is.Null);
        }

        [Test]
        public void ABoxFromBeforeARetune_IsntResumed()
        {
            Assert.That(PullTabDeal.Resume(Game, 1, 100, new[] { 1, 2, 8 }), Is.Null, "a prize line fewer");
            Assert.That(PullTabDeal.Resume(Game, 1, 100, new[] { 2, 2, 8, 40 }), Is.Null, "more hundreds than a box holds");
        }

        [Test]
        public void AWinner_ShowsItsSymbolThreeTimesBehindOneTab_AndNothingElse()
        {
            var random = new Random(7);
            foreach (var line in Game.Prizes)
            for (int n = 0; n < 50; n++)
            {
                var ticket = PullTabTicket.Print(Game, line.Amount, random);
                Assert.That(ticket.Rows.Count, Is.EqualTo(Game.Tabs));
                Assert.That(ticket.Rows[ticket.WinningTab], Is.All.EqualTo(line.Symbol));
                for (int tab = 0; tab < ticket.Rows.Count; tab++)
                {
                    Assert.That(ticket.Rows[tab].Count, Is.EqualTo(PullTabGame.RowLength));
                    if (tab != ticket.WinningTab) Assert.That(ticket.Rows[tab].Distinct().Count(), Is.GreaterThan(1), "no second win");
                }
            }
        }

        [Test]
        public void ALoser_HasNoThreeAlikeAnywhere()
        {
            var random = new Random(9);
            for (int n = 0; n < 200; n++)
            {
                var ticket = PullTabTicket.Print(Game, 0, random);
                Assert.That(ticket.IsWinner, Is.False);
                Assert.That(ticket.WinningTab, Is.EqualTo(-1));
                Assert.That(ticket.Net, Is.EqualTo(-1));
                Assert.That(ticket.Rows, Has.All.Matches<System.Collections.Generic.IReadOnlyList<string>>(r => r.Distinct().Count() > 1));
            }
        }

        [Test]
        public void ATicket_OnlyPaysWhatsOnTheList()
        {
            Assert.Throws<ArgumentException>(() => PullTabTicket.Print(Game, 50, new Random(1)));
        }

        [Test]
        public void ADeal_CantHoldMoreWinnersThanTickets_OrShareASymbol()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new PullTabGame("x", "X", 1, 3, 5, new[] { new PullTabPrize(1, 6, "A"), new PullTabPrize(2, 1, "B") }));
            Assert.Throws<ArgumentException>(() =>
                new PullTabGame("x", "X", 1, 3, 50, new[] { new PullTabPrize(1, 6, "A"), new PullTabPrize(2, 1, "A") }));
            Assert.Throws<ArgumentException>(() =>
                new PullTabGame("x", "X", 1, 3, 50, new[] { new PullTabPrize(1, 6, "A") }), "one symbol can't make a losing row");
        }
    }
}
