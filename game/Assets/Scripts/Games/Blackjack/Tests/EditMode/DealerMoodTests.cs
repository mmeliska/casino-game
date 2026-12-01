using NUnit.Framework;
using Starflare.Blackjack;

namespace Starflare.Tests
{
    public sealed class DealerMoodTests
    {
        [Test]
        public void TheDealerWatchesYouBetReadsTheCardsAndExplainsWhileCoaching()
        {
            Assert.That(DealerMoods.For(false, true, null), Is.EqualTo(DealerMood.Watching));
            Assert.That(DealerMoods.For(false, false, null), Is.EqualTo(DealerMood.Reading));
            Assert.That(DealerMoods.For(true, false, null), Is.EqualTo(DealerMood.Teaching), "coaching wins over the hand in play");
            Assert.That(DealerMoods.For(true, true, 10), Is.EqualTo(DealerMood.Teaching));
        }

        [Test]
        public void AfterAHandShesPleasedOnlyIfYouWon()
        {
            Assert.That(DealerMoods.For(false, true, 15), Is.EqualTo(DealerMood.Pleased));
            Assert.That(DealerMoods.For(false, true, 0), Is.EqualTo(DealerMood.Watching), "a push");
            Assert.That(DealerMoods.For(false, true, -5), Is.EqualTo(DealerMood.Watching));
        }

        [Test]
        public void AnExpressionNotDrawnShowsTheWatchingPose()
        {
            var watching = UnityEngine.Sprite.Create(UnityEngine.Texture2D.whiteTexture, new UnityEngine.Rect(0, 0, 4, 4), UnityEngine.Vector2.zero);
            var look = new BlackjackLook { DealerAtTable = watching };
            Assert.That(look.DealerFor(DealerMood.Pleased), Is.SameAs(watching));
            Assert.That(look.DealerFor(DealerMood.Watching), Is.SameAs(watching));
        }

        [Test]
        public void APaintedInDealersMissingExpressionShowsTheTablesOwnPicture()
        {
            var table = UnityEngine.Sprite.Create(UnityEngine.Texture2D.whiteTexture, new UnityEngine.Rect(0, 0, 4, 4), UnityEngine.Vector2.zero);
            var nod = UnityEngine.Sprite.Create(UnityEngine.Texture2D.whiteTexture, new UnityEngine.Rect(0, 0, 4, 4), UnityEngine.Vector2.zero);
            var look = new BlackjackLook { Scene = table, ScenePleased = nod };
            Assert.That(look.SceneFor(DealerMood.Pleased), Is.SameAs(nod));
            Assert.That(look.SceneFor(DealerMood.Reading), Is.SameAs(table));
            Assert.That(look.SceneFor(DealerMood.Watching), Is.SameAs(table));
        }
    }
}
