using NUnit.Framework;
using Starflare.Darts;

namespace Starflare.Tests
{
    /// <summary>The board: where each bed is, and what a dart there is worth.</summary>
    public class DartBoardTests
    {
        [TestCase(0, 0, "Double bull", 50)]
        [TestCase(10, 0, "Bull", 25)]
        [TestCase(0, 103, "Triple 20", 60)]
        [TestCase(0, 130, "20", 20)]
        [TestCase(0, 60, "20", 20)]
        [TestCase(0, 166, "Double 20", 40)]
        [TestCase(0, 171, "Miss", 0)]
        [TestCase(103, 0, "Triple 6", 18)]
        [TestCase(0, -103, "Triple 3", 9)]
        [TestCase(-103, 0, "Triple 11", 33)]
        public void ADart_CountsForWhatItsStuckIn(double x, double y, string name, int score)
        {
            var bed = DartBoard.At(new Spot(x, y));
            Assert.That(bed.Name, Is.EqualTo(name));
            Assert.That(bed.Score, Is.EqualTo(score));
        }

        [Test]
        public void TheMiddleOfEveryBed_IsInIt()
        {
            foreach (int number in DartBoard.Numbers)
                for (int times = 1; times <= 3; times++)
                {
                    var bed = new Bed(number, times);
                    Assert.That(DartBoard.At(DartBoard.Middle(bed)), Is.EqualTo(bed));
                }
            Assert.That(DartBoard.At(DartBoard.Middle(Bed.Double(Bed.Bull))), Is.EqualTo(Bed.Double(Bed.Bull)));
        }

        [Test]
        public void TheNumbers_AreAllThere_Once() =>
            Assert.That(DartBoard.Numbers, Is.EquivalentTo(System.Linq.Enumerable.Range(1, 20)));

        [Test]
        public void Beds_AreChalkedShort()
        {
            Assert.That(Bed.Triple(20).Short, Is.EqualTo("T20"));
            Assert.That(Bed.Double(Bed.Bull).Short, Is.EqualTo("DB"));
            Assert.That(Bed.Single(7).Short, Is.EqualTo("7"));
            Assert.That(Bed.Miss.Short, Is.EqualTo("–"));
        }
    }
}
