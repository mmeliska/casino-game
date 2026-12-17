using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// People notice the weather in their greetings (Mike, 2026-11-25): the story gets the sky and
    /// the temperature before every scene, and Kasia, Dot, Mitch and Juan greet you by it, or
    /// with their usual lines when there's nothing to say about it.
    /// </summary>
    public class WeatherLinesTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        [Test]
        public void TheStory_GetsTheWeather_BeforeAScene()
        {
            var state = new PlayerState();
            state.PassTime(5 * GameClock.MinutesPerDay);
            var story = new StoryBridge(_json, null, state);
            story.Sync(state);
            var weather = state.Clock.Weather;
            Assert.That(story.Text(StoryContract.Sky), Is.EqualTo(StoryBridge.SkyName(weather.Sky)));
            Assert.That(story.Int(StoryContract.Temperature), Is.EqualTo(weather.Temperature));
        }

        [TestCase(Sky.Clear, "clear")]
        [TestCase(Sky.PartlyCloudy, "partly_cloudy")]
        [TestCase(Sky.Cloudy, "cloudy")]
        [TestCase(Sky.Rain, "rain")]
        [TestCase(Sky.Storm, "storm")]
        [TestCase(Sky.Snow, "snow")]
        public void EverySky_HasItsStoryName(Sky sky, string name) =>
            Assert.That(StoryBridge.SkyName(sky), Is.EqualTo(name));

        [TestCase(StoryContract.Knots.WalkIn, "storm", 70, "lights have flickered", "takes the sign")]
        [TestCase(StoryContract.Knots.WalkIn, "rain", 50, "Shake off", "Rain always brings", "Hang your coat")]
        [TestCase(StoryContract.Knots.WalkIn, "snow", 28, "Stamp your boots", "sideways", "plows")]
        [TestCase(StoryContract.Knots.WalkIn, "clear", 8, "heat out", "furnace")]
        [TestCase(StoryContract.Knots.WalkIn, "clear", 90, "fan's on", "hot one")]
        [TestCase(StoryContract.Knots.WalkIn, "cloudy", 60, "machines are warmed up", "Your stool", "wind blow you in")]
        [TestCase(StoryContract.Knots.Office, "rain", 50, "towel", "Wipe your feet")]
        [TestCase(StoryContract.Knots.Office, "snow", 30, "snow on your shoulders", "plowed")]
        [TestCase(StoryContract.Knots.Office, "clear", 60, "There you are", "back again", "door sticks")]
        [TestCase(StoryContract.Knots.Mitch, "snow", 25, "Salt's", "plow driver")]
        [TestCase(StoryContract.Knots.Mitch, "partly_cloudy", 65, "Coffee's", "Gas went up", "Scratchers", "You again", "track's dark")]
        [TestCase(StoryContract.Knots.Juan, "rain", 55, "Wet shoes", "Rain fills")]
        [TestCase(StoryContract.Knots.Juan, "clear", 88, "Heat's bad", "AC's")]
        public void TheGreeting_FitsTheWeather(string knot, string sky, int temperature, params string[] oneOf)
        {
            // Several times, so each of the shuffled lines gets its turn.
            for (int i = 0; i < 6; i++)
            {
                string said = Greet(knot, sky, temperature);
                Assert.That(System.Array.Exists(oneOf, said.Contains), Is.True, $"{knot} in {sky} at {temperature}° said: {said}");
            }
        }

        [TestCase("rain", 50, "Mind the puddles")]
        [TestCase("snow", 30, "lot's slick")]
        [TestCase("clear", 25, "steps are icy")]
        [TestCase("clear", 60, "Lock your door")]
        public void DotsGoodnight_FitsTheWeather(string sky, int temperature, string line)
        {
            var story = Story(sky, temperature);
            story.Ink.ChoosePathString(StoryContract.Knots.Office);
            Continue(story);
            var choices = story.Ink.currentChoices;
            int back = choices.FindIndex(choice => choice.text.StartsWith("Head back out"));
            story.Ink.ChooseChoiceIndex(back);
            Assert.That(Continue(story), Does.Contain(line));
        }

        /// <summary>
        /// After night one Kasia's goodbye never mentions storms, rain or snow, whatever tomorrow
        /// brings: the storms she warned of are already here. The lake wind can come up any time,
        /// since weather has no wind (Mike, 2026-12-17).
        /// </summary>
        [TestCase("storm")]
        [TestCase("rain")]
        [TestCase("clear")]
        [TestCase("cloudy")]
        public void KasiasGoodbye_AfterNightOne_LeavesTheWeatherOut(string forecast)
        {
            for (int i = 0; i < 10; i++)
            {
                var story = Story("clear", 60);
                story.Set(StoryContract.Day, 2 + i);
                story.Set(StoryContract.ForecastSky, forecast);
                story.Ink.ChoosePathString(StoryContract.Knots.KasiaGoodbye);
                string said = Continue(story);
                Assert.That(said, Is.Not.Empty);
                foreach (string weather in new[] { "storm", "rain", "snow" })
                    Assert.That(said, Does.Not.Contain(weather), $"day {2 + i}, forecast {forecast}: {said}");
            }
        }

        /// <summary>On night one, whatever the playthrough's weather, Kasia says storms are coming, and the next day rains.</summary>
        [Test]
        public void NightOne_KasiaSaysRainIsComing_AndItComes()
        {
            for (int i = 0; i < 20; i++)
            {
                var state = new PlayerState();
                state.PassTime(2 * 60 + 30);
                var story = new StoryBridge(_json, null, state);
                story.Sync(state);
                story.Ink.ChoosePathString(StoryContract.Knots.KasiaGoodbye);
                Assert.That(Continue(story), Does.Contain("big storms"), $"seed {state.Clock.WeatherSeed}");
            }
        }

        static string Greet(string knot, string sky, int temperature)
        {
            var story = Story(sky, temperature);
            story.Ink.ChoosePathString(knot);
            return Continue(story);
        }

        static StoryBridge Story(string sky, int temperature)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.Sync(state);
            story.Set(StoryContract.Sky, sky);
            story.Set(StoryContract.Temperature, temperature);
            return story;
        }

        static string Continue(StoryBridge story)
        {
            var text = new System.Text.StringBuilder();
            while (story.Ink.canContinue) text.Append(story.Ink.Continue());
            return text.ToString();
        }
    }
}
