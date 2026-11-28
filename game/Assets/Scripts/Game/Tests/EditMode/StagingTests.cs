using NUnit.Framework;
using Starflare.Game;

namespace Starflare.Tests
{
    /// <summary>
    /// Who's on stage in a scene: "# pose:" names the speaker, "# with:" a second figure in a
    /// two-shot. Figures keep their spots, so a change of speaker moves only the light.
    /// </summary>
    public class StagingTests
    {
        [Test]
        public void APose_TakesTheSpeakersSpot_AndANewExpression_StaysThere()
        {
            var stage = new Staging();
            stage.Speak("kasia_neutral");
            Assert.That(stage.Who(0), Is.EqualTo("kasia"));
            Assert.That(stage.Active, Is.EqualTo(0));

            stage.Speak("kasia_joke");
            Assert.That(stage.Who(0), Is.EqualTo("kasia"));
            Assert.That(stage.Pose(0), Is.EqualTo("kasia_joke"));
            Assert.That(stage.Count, Is.EqualTo(1));
        }

        [Test]
        public void WithoutWith_ANewCharacter_ReplacesTheSpeaker_AsScenesAlwaysHave()
        {
            var stage = new Staging();
            stage.Speak("kasia_neutral");
            stage.Speak("raffy_nervous_laugh");
            Assert.That(stage.Who(0), Is.EqualTo("raffy"));
            Assert.That(stage.Who(1), Is.Null);
        }

        [Test]
        public void ATwoShot_KeepsBothInTheirSpots_AndOnlyTheLightMoves()
        {
            var stage = new Staging();
            stage.Speak("kasia_neutral");
            stage.Beside("dot_neutral");
            Assert.That(stage.Who(1), Is.EqualTo("dot"));
            Assert.That(stage.Lit(0), Is.True);
            Assert.That(stage.Lit(1), Is.False, "Dot listens, dimmed");

            stage.Speak("dot_story");
            Assert.That(stage.Who(0), Is.EqualTo("kasia"), "Kasia stays where she stands");
            Assert.That(stage.Who(1), Is.EqualTo("dot"));
            Assert.That(stage.Pose(1), Is.EqualTo("dot_story"));
            Assert.That(stage.Lit(1), Is.True);
            Assert.That(stage.Lit(0), Is.False);

            stage.Speak("kasia_joke");
            Assert.That(stage.Active, Is.EqualTo(0));
            Assert.That(stage.Pose(0), Is.EqualTo("kasia_joke"));
        }

        [Test]
        public void InATwoShot_ANewSpeaker_TakesTheSpeakersSpot_AndTheListenerStays()
        {
            var stage = new Staging();
            stage.Speak("kasia_neutral");
            stage.Beside("dot_neutral");
            stage.Speak("gus_welcome");
            Assert.That(stage.Who(0), Is.EqualTo("gus"));
            Assert.That(stage.Who(1), Is.EqualTo("dot"));
        }

        [Test]
        public void WithNone_SendsTheListenerOff_AndPoseNone_ClearsTheStage()
        {
            var stage = new Staging();
            stage.Speak("kasia_neutral");
            stage.Beside("dot_neutral");
            stage.Beside(null);
            Assert.That(stage.Who(1), Is.Null);
            Assert.That(stage.Who(0), Is.EqualTo("kasia"));

            stage.Beside("dot_neutral");
            stage.Speak(null);
            Assert.That(stage.Occupied, Is.False);
            Assert.That(stage.Active, Is.EqualTo(-1));
        }

        [Test]
        public void AFigureBroughtOnAlone_IsLit_UntilSomeoneSpeaks()
        {
            var stage = new Staging();
            stage.Beside("dot_neutral");
            Assert.That(stage.Lit(1), Is.True, "the only one on stage");
            stage.Speak("kasia_neutral");
            Assert.That(stage.Who(0), Is.EqualTo("kasia"));
            Assert.That(stage.Lit(1), Is.False);
        }
    }
}
