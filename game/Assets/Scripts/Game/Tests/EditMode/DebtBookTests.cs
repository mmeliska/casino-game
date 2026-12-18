using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.Phone;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>The phone's Wallet follows the save and the story (Mike, 2026-12-18): a debt is there from the scene that makes it until it's paid.</summary>
    public class DebtBookTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static (PlayerState state, StoryBridge story) At(Checkpoint checkpoint)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            checkpoint?.Apply(state, story);
            return (state, story);
        }

        static List<PhoneWallet.Debt> Debts(PlayerState state, StoryBridge story) =>
            DebtBook.Build(state, story, id => id, _ => null);

        [Test]
        public void ANewGame_OwesNobody()
        {
            var (state, story) = At(null);
            Assert.That(Debts(state, story), Is.Empty);
        }

        [Test]
        public void KasiasLedger_IsThereUntilYouPayHer()
        {
            var (state, story) = At(Checkpoints.NightOneDone);
            state.Borrow(50);
            var debt = Debts(state, story).Single();
            Assert.That((debt.Id, debt.Side, debt.Amount, debt.Interest, debt.Due, debt.PlaceId),
                Is.EqualTo((StoryContract.Debts.Kasia, PhoneWallet.Side.YouOwe, 50, "None", "No due date", KasiasTap.PlaceId)));
            state.Repay(20);
            Assert.That(Debts(state, story).Single().Amount, Is.EqualTo(30));
            state.Repay(30);
            Assert.That(Debts(state, story), Is.Empty);
        }

        [Test]
        public void RaysTab_IsApartFromKasias_WithNowhereToPayItYet()
        {
            var (state, story) = At(Checkpoints.NightOneDone);
            state.Borrow(50);
            state.OweRay(2200);
            var debts = Debts(state, story);
            Assert.That(debts.Select(d => (d.Id, d.Amount)), Is.EqualTo(new[] { (StoryContract.Debts.Kasia, 50), (StoryContract.Debts.Ray, 2200) }));
            Assert.That(debts[1].PlaceId, Is.Empty);
        }

        [Test]
        public void WhatRaffyOwes_IsOwedToYou_AndGoesDownAsHePays()
        {
            var (state, story) = At(Checkpoints.HelpedRaffy);
            var debt = Debts(state, story).Single();
            Assert.That((debt.Id, debt.Side, debt.Amount, debt.PlaceId),
                Is.EqualTo((StoryContract.Debts.Raffy, PhoneWallet.Side.OwedToYou, 500, MillstoneLanes.PlaceId)));
            Assert.That(debt.About, Does.Contain("You covered").And.Not.Contain("Juan"), "nobody's said how he'll pay yet");
            story.Set(StoryContract.RaffyOwes, 400);
            debt = Debts(state, story).Single();
            Assert.That(debt.Amount, Is.EqualTo(400));
            Assert.That(debt.About, Does.Contain("Juan"));
            story.Set(StoryContract.RaffyOwes, 0);
            Assert.That(Debts(state, story), Is.Empty);
        }

        [Test]
        public void ToldItsSettled_ItSaysWhatYouToldHim()
        {
            var (state, story) = At(Checkpoints.ToldRaffySettled);
            Assert.That(Debts(state, story).Single().About, Does.StartWith("You told him Ray was paid"));
        }

        /// <summary>At every beat the rows add up to the top bar's "Owed", each has its words, and opening the app never moves the story on.</summary>
        [Test]
        public void TheRows_AddUpToWhatYouOwe_AndReadingThemChangesNothing()
        {
            foreach (var checkpoint in Checkpoints.All)
            {
                var (state, story) = At(checkpoint);
                string before = story.SaveJson();
                var debts = Debts(state, story);
                Assert.That(debts.Where(d => d.Side == PhoneWallet.Side.YouOwe).Sum(d => d.Amount), Is.EqualTo(state.Debts), checkpoint.Name);
                foreach (string id in StoryContract.Debts.All)
                {
                    Assert.That(story.Ink.HasFunction(StoryContract.DebtFunction(id)), Is.True, id);
                    Assert.That(story.AboutDebt(id), Is.Not.Empty, $"{id} at {checkpoint.Name}");
                }
                Assert.That(story.SaveJson(), Is.EqualTo(before), checkpoint.Name);
            }
        }
    }
}
