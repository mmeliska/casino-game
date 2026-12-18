using System;
using System.Collections.Generic;
using Starflare.Phone;
using Starflare.State;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// What the phone's Wallet shows besides your cash (Mike, 2026-12-18): who you owe and who owes
    /// you. A debt is here from the scene that makes it until it's paid. It never shows what Kasia
    /// would lend, since her limit moves with your hidden standing (gdd.md, "Jobs, the phone and
    /// inventory").
    /// </summary>
    public static class DebtBook
    {
        const string NoDueDate = "No due date", NoInterest = "None";

        /// <param name="placeName">A place id's name.</param>
        /// <param name="face">The pose to cut someone's face from, by its tag; null where there's none.</param>
        public static List<PhoneWallet.Debt> Build(PlayerState state, StoryBridge story, Func<string, string> placeName, Func<string, Sprite> face)
        {
            var debts = new List<PhoneWallet.Debt>();
            void Add(string id, string name, PhoneWallet.Side side, string who, int amount, string interest, string place)
            {
                if (amount <= 0) return;
                debts.Add(new PhoneWallet.Debt(id, name, side, Cast.NameOf(who), face(Cast.FacePose(who)), amount, interest, NoDueDate,
                    place, place == null ? "" : placeName(place), story.AboutDebt(id)));
            }

            Add(StoryContract.Debts.Kasia, "Kasia's ledger", PhoneWallet.Side.YouOwe, StoryContract.People.Kasia, state.KasiasBook, NoInterest, KasiasTap.PlaceId);
            // Nowhere to go: there's no paying Ray until his loans are built. His interest is in the
            // amount already, which is what his words say.
            Add(StoryContract.Debts.Ray, "Ray's tab", PhoneWallet.Side.YouOwe, StoryContract.People.Ray, state.RayOwed, null, null);
            Add(StoryContract.Debts.Raffy, "Raffy's $500", PhoneWallet.Side.OwedToYou, StoryContract.People.Raffy,
                story.Int(StoryContract.RaffyOwes), NoInterest, MillstoneLanes.PlaceId);
            return debts;
        }
    }
}
