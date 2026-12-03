using System.Collections.Generic;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// Arriving at the Flare with no beat to play (Mike, 2026-11-26): whoever's at the doors says
    /// hello, by the hour and the weather, out of the staff you've met. Gus by day and whenever it
    /// storms or bites; Pete or Jalen at night, in the rain and snow too; Gus with them evenings.
    /// </summary>
    public sealed class FlareGreetingTests
    {
        const int Tries = 40;

        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        [TestCase(9, "clear", 60, "GUS")]
        [TestCase(14, "cloudy", 60, "GUS", "PETE")]
        [TestCase(20, "clear", 60, "GUS", "PETE", "JALEN")]
        [TestCase(2, "clear", 60, "PETE", "JALEN")]
        [TestCase(21, "storm", 70, "GUS")]
        [TestCase(21, "clear", 10, "GUS")]
        [TestCase(21, "rain", 50, "PETE", "JALEN")]
        [TestCase(21, "snow", 28, "PETE", "JALEN")]
        [TestCase(13, "rain", 50, "GUS")]
        [TestCase(22, "clear", 88, "JALEN")]
        [TestCase(15, "clear", 90, "GUS")]
        public void WhoGreetsYou_GoesByTheHourAndTheWeather(int hour, string sky, int temperature, params string[] staff)
        {
            var greeted = Greeters(hour, sky, temperature, metPete: true, metJalen: true);
            Assert.That(greeted, Is.EquivalentTo(staff));
        }

        [Test]
        public void OnlyStaffYouveMet_GreetYou()
        {
            Assert.That(Greeters(20, "clear", 60, metPete: false, metJalen: false), Is.EquivalentTo(new[] { "GUS" }));
            Assert.That(Greeters(2, "clear", 60, metPete: true, metJalen: false), Is.EquivalentTo(new[] { "PETE" }));
            Assert.That(Greeters(21, "rain", 50, metPete: false, metJalen: false), Is.EquivalentTo(new[] { "GUS" }),
                "nobody else is on yet, so Gus has the door");
        }

        [TestCase(9, "clear", 60, "Early bird", "hear the building think", "up early")]
        [TestCase(21, "storm", 70, "sings in a storm", "held through worse", "Thunder")]
        [TestCase(13, "rain", 50, "spaceman doesn't mind", "full-house night", "towel")]
        [TestCase(13, "snow", 28, "I salted", "postcard", "shovel the front")]
        [TestCase(21, "clear", 10, "hands fall off", "furnace roaring")]
        [TestCase(15, "clear", 90, "older than Pete", "Iced coffee")]
        public void Gus_HasAFewLinesForEach(int hour, string sky, int temperature, params string[] oneOf) =>
            SaysOneOf(hour, sky, temperature, metPete: false, metJalen: false, oneOf);

        [TestCase(21, "rain", 50, "Wipe your feet", "Head count")]
        [TestCase(21, "snow", 28, "Eleven cars", "Steps are salted")]
        [TestCase(2, "clear", 60, "Four players", "shoe's tired")]
        public void Pete_HasAFewLinesForEach(int hour, string sky, int temperature, params string[] oneOf) =>
            SaysOneOf(hour, sky, temperature, metPete: true, metJalen: false, oneOf);

        [TestCase(21, "rain", 50, "Watch the mat", "Gus insists")]
        [TestCase(21, "snow", 28, "top step", "Miss Lorraine")]
        [TestCase(22, "clear", 88, "Ice water", "doing its best")]
        [TestCase(2, "clear", 60, "midterm", "Long shift")]
        public void Jalen_HasAFewLinesForEach(int hour, string sky, int temperature, params string[] oneOf) =>
            SaysOneOf(hour, sky, temperature, metPete: false, metJalen: true, oneOf);

        [Test]
        public void TheShuffle_GivesEachLineItsTurn()
        {
            var said = new HashSet<string>();
            for (int i = 0; i < Tries; i++)
                said.Add(Greet(9, "clear", 60, false, false, i));
            Assert.That(said.Count, Is.EqualTo(3), "Gus's three morning lines");
        }

        static void SaysOneOf(int hour, string sky, int temperature, bool metPete, bool metJalen, string[] oneOf)
        {
            for (int i = 0; i < 6; i++)
            {
                string said = Greet(hour, sky, temperature, metPete, metJalen, i);
                Assert.That(System.Array.Exists(oneOf, said.Contains), Is.True, $"at {hour}:00 in {sky} at {temperature}°: {said}");
            }
        }

        /// <summary>Everyone who said hello over many arrivals at this hour and weather.</summary>
        static HashSet<string> Greeters(int hour, string sky, int temperature, bool metPete, bool metJalen)
        {
            var who = new HashSet<string>();
            for (int i = 0; i < Tries; i++)
            {
                foreach (var line in Greet(hour, sky, temperature, metPete, metJalen, i).Split('\n'))
                {
                    int colon = line.IndexOf(':');
                    if (colon > 0 && line.Substring(0, colon).ToUpperInvariant() == line.Substring(0, colon))
                        who.Add(line.Substring(0, colon));
                }
            }
            return who;
        }

        static string Greet(int hour, string sky, int temperature, bool metPete, bool metJalen, int seed)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.Sync(state);
            story.SetMet(StoryContract.People.Gus);
            story.SetMet(StoryContract.People.Pete, metPete);
            story.SetMet(StoryContract.People.Jalen, metJalen);
            story.Set(StoryContract.Hour, hour);
            story.Set(StoryContract.Sky, sky);
            story.Set(StoryContract.Temperature, temperature);
            // Each arrival its own roll, so the shuffles can't all come out the same.
            story.Ink.state.storySeed = seed;
            story.Ink.ChoosePathString(StoryContract.Knots.FlareGreet);
            var text = new System.Text.StringBuilder();
            while (story.Ink.canContinue) text.Append(story.Ink.Continue());
            return text.ToString();
        }
    }
}
