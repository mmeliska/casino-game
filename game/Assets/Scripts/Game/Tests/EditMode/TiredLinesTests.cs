using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// People remark on the tired mark (time-and-day-slots §7): the story gets hours awake and
    /// <c>tired</c> before every scene, and Kasia and Dot greet you by it ahead of the weather.
    /// </summary>
    public class TiredLinesTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        [Test]
        public void TheStory_GetsHoursAwake_BeforeAScene()
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.Sync(state);
            Assert.That(story.Int(StoryContract.HoursAwake), Is.EqualTo(12));
            Assert.That(story.Flag(StoryContract.Tired), Is.False);

            state.SetHoursAwake(state.Rest.TiredAt);
            story.Sync(state);
            Assert.That(story.Int(StoryContract.HoursAwake), Is.EqualTo(state.Rest.TiredAt));
            Assert.That(story.Flag(StoryContract.Tired), Is.True);
        }

        [TestCase(StoryContract.Knots.WalkIn, "haven't slept", "last sleep")]
        [TestCase(StoryContract.Knots.Office, "done in", "slept at all")]
        public void TheGreeting_NoticesYoureTired_BeforeTheWeather(string knot, params string[] oneOf)
        {
            for (int i = 0; i < 6; i++)
            {
                var state = new PlayerState();
                state.SetHoursAwake(state.Rest.TiredAt + 1);
                var story = new StoryBridge(_json, null, state);
                story.Sync(state);
                story.Set(StoryContract.Sky, "storm");
                story.Ink.ChoosePathString(knot);
                var said = new System.Text.StringBuilder();
                while (story.Ink.canContinue) said.Append(story.Ink.Continue());
                Assert.That(System.Array.Exists(oneOf, said.ToString().Contains), Is.True, $"{knot} said: {said}");
            }
        }
    }
}
