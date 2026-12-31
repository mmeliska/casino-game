using System.IO;
using System.Linq;
using NUnit.Framework;
using Starflare.Darts;
using Starflare.Game;

namespace Starflare.Tests
{
    /// <summary>Who's at Kasia's board: real faces from her crowd, one of each kind a night.</summary>
    public class DartsRegularsTests
    {
        static CrowdFace[] Roster() =>
            FaceRoster.Parse(File.ReadAllText(Path.Combine(UnityEngine.Application.dataPath, "Resources", "Faces", "faces.json")));

        [Test]
        public void EveryPlayer_DrinksAtKasias()
        {
            var patrons = FaceRoster.PatronsAt(Roster(), KasiasTap.PlaceId).Select(f => f.id).ToArray();
            Assert.That(DartsRegulars.All, Is.SubsetOf(patrons));
            Assert.That(DartsRegulars.All, Is.Unique);
        }

        [Test]
        public void ANight_HasOneOfEachKind_AndTheSameOnesOnAReload()
        {
            for (int night = 1; night < 30; night++)
            {
                var players = DartsRegulars.Tonight(night, Roster());
                Assert.That(players.Select(p => p.Spread), Is.EqualTo(new[] { DartsPlayer.Easy, DartsPlayer.Decent, DartsPlayer.Sharp }));
                Assert.That(players.Select(p => p.Name), Is.Unique.And.None.EqualTo("A regular"));
                Assert.That(DartsRegulars.Tonight(night, Roster()).Select(p => p.Face), Is.EqualTo(players.Select(p => p.Face)));
            }
        }

        [Test]
        public void ThePanelsSteps_IncludeTheRulesOwnNumbers()
        {
            var own = new DartsRules();
            foreach (var (name, steps, get, _) in DartsTuning.Knobs)
                Assert.That(steps.Any(s => System.Math.Abs(s - get(own)) < 0.001f), Is.True, name);
        }
    }
}
