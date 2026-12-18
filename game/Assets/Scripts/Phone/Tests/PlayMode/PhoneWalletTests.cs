using System.Linq;
using NUnit.Framework;
using Starflare.Phone;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>The Wallet app (Mike, 2026-12-18): cash, what you owe and what you're owed, a debt's page and its way there, and Back to the list, then home.</summary>
    public class PhoneWalletTests
    {
        GameObject _go;

        [TearDown]
        public void CleanUp()
        {
            if (_go != null) Object.Destroy(_go);
        }

        PhoneWallet Make()
        {
            _go = new GameObject("Phone");
            return _go.AddComponent<PhoneWallet>();
        }

        static readonly PhoneWallet.Debt[] Three =
        {
            new PhoneWallet.Debt("raffy", "Raffy's $500", PhoneWallet.Side.OwedToYou, "Raffy", null, 400, "None", "No due date", "lanes", "Millstone Lanes", "You covered him."),
            new PhoneWallet.Debt("kasia", "Kasia's ledger", PhoneWallet.Side.YouOwe, "Kasia", null, 50, "None", "No due date", "tap", "Kasia's Tap", "She covered you."),
            new PhoneWallet.Debt("ray", "Ray's tab", PhoneWallet.Side.YouOwe, "Ray", null, 2200, null, "No due date", null, null, "The envelope."),
        };

        [Test]
        public void TheList_IsCash_ThenWhatYouOwe_ThenWhatYoureOwed()
        {
            var wallet = Make();
            wallet.Show(340, Three, "motel", "30 minutes.", _ => { }, () => { });
            // The single letters are the faces' initials, with no pictures here.
            Assert.That(wallet.Lines.Where(l => l.Length > 1), Is.EqualTo(new[]
            {
                "Cash", "$340", "Owed $2,250",
                "You owe", "Kasia's ledger", "No due date", "$50", "Ray's tab", "No due date", "$2,200",
                "Owed to you", "Raffy's $500", "No due date", "$400",
            }));
        }

        [Test]
        public void OwedNothing_ThePartsThatAreEmptyDontShow()
        {
            var wallet = Make();
            wallet.Show(340, null, "tap", "", _ => { }, () => { });
            Assert.That(wallet.Lines, Is.EqualTo(new[] { "Cash", "$340", "You don't owe anybody." }));
            wallet.Show(340, new[] { Three[0] }, "tap", "", _ => { }, () => { });
            Assert.That(wallet.Lines, Has.No.Member("You owe").And.Contain("Owed to you"));
            Assert.That(wallet.Lines.Any(l => l.StartsWith("Owed $")), Is.False, "what you're owed isn't what you owe");
        }

        [Test]
        public void ADebtsPage_TakesYouThere_AndBackGoesToTheList_ThenHome()
        {
            var wallet = Make();
            string went = null;
            bool home = false;
            wallet.Show(340, Three, "motel", "30 minutes.", place => went = place, () => home = true);
            wallet.Rows[0].onClick.Invoke();
            Assert.That((wallet.Open, wallet.Title), Is.EqualTo(("kasia", "Kasia's ledger")));
            Assert.That(wallet.Lines, Does.Contain("You owe Kasia").And.Contain("$50").And.Contain("She covered you.").And.Contain("30 minutes."));
            wallet.GoButton.onClick.Invoke();
            Assert.That(went, Is.EqualTo("tap"));

            wallet.GoBack();
            Assert.That(wallet.Open, Is.Null);
            Assert.That(home, Is.False);
            wallet.GoBack();
            Assert.That(home, Is.True);
            Assert.That(wallet.Showing, Is.False);
        }

        [Test]
        public void NoWayThere_WhenYoureThere_OrTheresNowhereToPay()
        {
            var wallet = Make();
            wallet.Show(340, Three, "tap", "30 minutes.", _ => { }, () => { });
            wallet.Rows[0].onClick.Invoke();
            Assert.That(wallet.GoButton, Is.Null);
            Assert.That(wallet.Lines, Does.Contain("You're here."));
            wallet.GoBack();
            wallet.Rows[1].onClick.Invoke();
            Assert.That(wallet.GoButton, Is.Null);
            Assert.That(wallet.Lines, Has.No.Member("You're here.").And.No.Member("Interest"));
        }
    }
}
