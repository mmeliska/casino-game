using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    public class ArtTests
    {
        // Day 1, the arrival, is always fair (Forecast), so these clocks never rain or snow.
        static GameClock At(DaySlot part) => new GameClock { MinuteOfDay = GameClock.StartOf(part) };

        static System.Func<string, bool> Have(params string[] plates)
        {
            var set = new HashSet<string>(plates);
            return set.Contains;
        }

        /// <summary>
        /// The bowling room (the look pass, phase 3): the wall is in (the lamps and the ball return
        /// were dropped, Mike, 2026-12-07), and the wall repeats mirrored, since brick never meets itself edge to edge.
        /// </summary>
        [Test]
        public void TheBowlingRoomsArt_IsIn_AndTheWallRepeatsMirrored()
        {
            var wall = Art.Texture("lane_wall");
            Assert.That(wall, Is.Not.Null);
            Assert.That(wall.wrapMode, Is.EqualTo(UnityEngine.TextureWrapMode.Mirror));
            Assert.That(Art.Texture("lane_boards").wrapMode, Is.EqualTo(UnityEngine.TextureWrapMode.Repeat), "The rest still repeat as they are.");
            Assert.That(wall.width / (float)wall.height, Is.EqualTo(1024 / 341f).Within(0.01f), "At its own shape, not squashed to a power of two.");
            var mural = Art.Texture("lane_masking");
            Assert.That(mural.width, Is.EqualTo(2048), "The mural at the width it's written.");
            Assert.That(mural.width / (float)mural.height, Is.EqualTo(2048 / 285f).Within(0.01f));
        }

        [Test]
        public void DayAndNight_PickTheirOwnPlates()
        {
            var have = Have("kasia_bar_day", "kasia_bar_night");
            Assert.That(Art.PlateAt("kasia_bar", At(DaySlot.Morning), have), Is.EqualTo("kasia_bar_day"));
            Assert.That(Art.PlateAt("kasia_bar", At(DaySlot.Afternoon), have), Is.EqualTo("kasia_bar_day"));
            Assert.That(Art.PlateAt("kasia_bar", At(DaySlot.Evening), have), Is.EqualTo("kasia_bar_night"));
            Assert.That(Art.PlateAt("kasia_bar", At(DaySlot.LateNight), have), Is.EqualTo("kasia_bar_night"));
        }

        /// <summary>A view that's a whole plate (the Flare's decline floor, drawn only at night) shows as it is, by day too.</summary>
        [Test]
        public void AViewThatIsAWholePlate_ShowsAsItIs()
        {
            var have = Have("flare_floor_night", "flare_floor_night_decline");
            Assert.That(Art.PlateAt("flare_floor_night_decline", At(DaySlot.Afternoon), have), Is.EqualTo("flare_floor_night_decline"));
            Assert.That(Art.PlateAt("flare_floor", At(DaySlot.Afternoon), have), Is.EqualTo("flare_floor_night"));
        }

        [Test]
        public void ASceneNamingAView_GetsThePlateForTheTime()
        {
            var have = Have("bridgehead_store_day", "bridgehead_store_night", "bridgehead_store_night_winter");
            Assert.That(Art.ScenePlate("bridgehead_store", At(DaySlot.Afternoon), have), Is.EqualTo("bridgehead_store_day"));
            Assert.That(Art.ScenePlate("bridgehead_store", At(DaySlot.Evening), have), Is.EqualTo("bridgehead_store_night"));
        }

        [Test]
        public void ASceneNamingAWholePlate_GetsThatPlate()
        {
            var have = Have("kasia_bar_day", "kasia_bar_night");
            Assert.That(Art.ScenePlate("kasia_bar_night", At(DaySlot.Morning), have), Is.EqualTo("kasia_bar_night"));
        }

        [Test]
        public void AViewWithOnlyANightPlate_ShowsItAllDay()
        {
            var have = Have("lanes_front_night");
            Assert.That(Art.PlateAt("lanes_front", At(DaySlot.Morning), have), Is.EqualTo("lanes_front_night"));
        }

        [Test]
        public void Snowing_UsesOneSnowPlate_ForAnyTimeOfDay()
        {
            var have = Have("kasia_bar_day", "kasia_bar_night", "kasia_bar_winter");
            Assert.That(Art.PlateAt("kasia_bar", false, Sky.Snow, have), Is.EqualTo("kasia_bar_winter"));
            Assert.That(Art.PlateAt("kasia_bar", true, Sky.Snow, have), Is.EqualTo("kasia_bar_winter"));
        }

        [Test]
        public void Snowing_PrefersASnowPlateForThisTimeOfDay()
        {
            var have = Have("kasia_front_day", "kasia_front_night", "kasia_front_day_winter", "kasia_front_night_winter", "kasia_front_winter");
            Assert.That(Art.PlateAt("kasia_front", true, Sky.Snow, have), Is.EqualTo("kasia_front_night_winter"));
        }

        [TestCase(Sky.Rain)]
        [TestCase(Sky.Storm)]
        public void Raining_UsesTheRainPlateForThisTimeOfDay(Sky sky)
        {
            var have = Have("motel_lot_day", "motel_lot_night", "motel_lot_day_rain", "motel_lot_night_rain", "motel_lot_day_winter");
            Assert.That(Art.PlateAt("motel_lot", false, sky, have), Is.EqualTo("motel_lot_day_rain"));
            Assert.That(Art.PlateAt("motel_lot", true, sky, have), Is.EqualTo("motel_lot_night_rain"));
        }

        [TestCase(Sky.Rain)]
        [TestCase(Sky.Snow)]
        public void Weather_WithoutAPlateForIt_KeepsTheUsualOne(Sky sky)
        {
            var have = Have("motel_room_day", "motel_room_night");
            Assert.That(Art.PlateAt("motel_room", true, sky, have), Is.EqualTo("motel_room_night"));
        }

        /// <summary>The snow plates show it falling, so a dry day in January keeps the usual plate.</summary>
        [TestCase(Sky.Clear)]
        [TestCase(Sky.PartlyCloudy)]
        [TestCase(Sky.Cloudy)]
        public void ADrySky_KeepsTheUsualPlate(Sky sky)
        {
            var have = Have("kasia_front_day", "kasia_front_night", "kasia_front_day_winter", "kasia_front_day_rain");
            Assert.That(Art.PlateAt("kasia_front", false, sky, have), Is.EqualTo("kasia_front_day"));
        }

        [Test]
        public void TheClock_ChoosesThePlateByItsWeather()
        {
            var clock = new GameClock { WeatherSeed = 7, Day = 30, MinuteOfDay = GameClock.StartOf(DaySlot.Morning) };
            int toRain = Forecast.MinutesUntil(clock.WeatherSeed, clock.Day, clock.MinuteOfDay, Sky.Rain);
            Assume.That(toRain, Is.GreaterThan(0));
            clock.Advance(toRain);
            var have = Have("kasia_front_day", "kasia_front_night", "kasia_front_day_rain", "kasia_front_night_rain");
            Assert.That(Art.PlateAt("kasia_front", clock, have), Is.EqualTo(clock.AfterDark ? "kasia_front_night_rain" : "kasia_front_day_rain"));
        }

        static readonly System.Func<string, bool> KasiasBar = Have(
            "kasia_bar_day", "kasia_bar_day_2", "kasia_bar_night", "kasia_bar_night_2", "kasia_bar_night_3",
            "kasia_bar_night_weekend", "kasia_bar_night_weekend_2");

        /// <summary>The bar by how busy it is (Mike, 2026-12-12): quiet by day, a few in on weeknights, full on weekends.</summary>
        [TestCase(false, false, 1, "kasia_bar_day")]
        [TestCase(false, false, 2, "kasia_bar_day_2")]
        [TestCase(false, false, 3, "kasia_bar_day")]
        [TestCase(true, false, 1, "kasia_bar_night")]
        [TestCase(true, false, 2, "kasia_bar_night_2")]
        [TestCase(true, false, 3, "kasia_bar_night_3")]
        [TestCase(true, false, 4, "kasia_bar_night")]
        [TestCase(true, true, 5, "kasia_bar_night_weekend")]
        [TestCase(true, true, 6, "kasia_bar_night_weekend_2")]
        public void KasiasBar_ShowsTheCrowdForTheTime(bool dark, bool weekend, int day, string plate) =>
            Assert.That(Art.PlateAt("kasia_bar", dark, Sky.Snow, KasiasBar, day, weekend), Is.EqualTo(plate), "no windows, so no weather");

        [Test]
        public void TheClock_FillsTheBarOnFridayAndSaturdayNights()
        {
            // Day 5 is a Friday; 1 a.m. on day 7 is still Saturday night.
            Assert.That(Art.PlateAt("kasia_bar", new GameClock { Day = 5, MinuteOfDay = GameClock.EveningStart }, KasiasBar), Is.EqualTo("kasia_bar_night_weekend"));
            Assert.That(Art.PlateAt("kasia_bar", new GameClock { Day = 7, MinuteOfDay = 60 }, KasiasBar), Is.EqualTo("kasia_bar_night_weekend_2"));
            Assert.That(Art.PlateAt("kasia_bar", new GameClock { Day = 7, MinuteOfDay = GameClock.EveningStart }, KasiasBar), Does.Not.Contain("weekend"));
        }

        [Test]
        public void AViewWithoutACrowdOrASecondPicture_KeepsItsPlate()
        {
            var have = Have("motel_lot_day", "motel_lot_night");
            Assert.That(Art.PlateAt("motel_lot", true, Sky.Clear, have, 6, true), Is.EqualTo("motel_lot_night"));
        }

        [TestCase("kasia_bar_night_weekend_2", "kasia_bar")]
        [TestCase("kasia_bar_day_2", "kasia_bar")]
        [TestCase("kasia_bar_night_3", "kasia_bar")]
        [TestCase("kasia_bar_night", "kasia_bar")]
        [TestCase("kasia_bar_winter", "kasia_bar")]
        [TestCase("kasia_bar_rain", "kasia_bar")]
        [TestCase("kasia_front_night_winter", "kasia_front")]
        [TestCase("motel_lot_day_rain", "motel_lot")]
        [TestCase("motel_river_night", "motel_river")]
        public void ViewOf_DropsWeatherSeasonAndTimeOfDay(string plate, string view) =>
            Assert.That(Art.ViewOf(plate), Is.EqualTo(view));

        /// <summary>The fronts drawn with the door and the sign left of centre are framed on them, in every weather.</summary>
        [Test]
        public void TheFronts_AreFramedOnTheDoorAndTheSign()
        {
            System.Func<string, string, bool> none = (style, tag) => false;
            Assert.That(Art.Focus("kasia_front_day", ArtStyles.Base, none), Is.EqualTo(0.45f));
            Assert.That(Art.Focus("kasia_front_night_winter", ArtStyles.Base, none), Is.EqualTo(0.45f));
            Assert.That(Art.Focus("lanes_front_night_rain", ArtStyles.Base, none), Is.EqualTo(0.42f));
            Assert.That(Art.Focus("kasia_bar_night", ArtStyles.Base, none), Is.EqualTo(0.3f));
            Assert.That(Art.Focus("kasia_bar_night_closed", ArtStyles.Base, none), Is.EqualTo(0.62f), "after close, on the chairs up");
        }

        /// <summary>With Bennett's banner up (A3.1) the Flare's front is in, framed on the banner; every other front is framed on the spaceman and the doors.</summary>
        [Test]
        public void TheFlaresBanner_IsFramedOnTheBanner()
        {
            System.Func<string, string, bool> none = (style, tag) => false;
            Assert.That(RoomSkin.Has("flare_front_night_banner"), Is.False, "a clear night: nothing to move");
            Assert.That(Art.Plate("flare_front_night_banner"), Is.Not.Null);
            Assert.That(Art.Focus("flare_front_night_banner", ArtStyles.Base, none), Is.EqualTo(0.57f));
            Assert.That(Art.Focus("flare_front_night", ArtStyles.Base, none), Is.EqualTo(0.33f));
            Assert.That(Art.Focus("flare_front_night_rain", ArtStyles.Base, none), Is.EqualTo(0.33f));
            Assert.That(Art.Focus("flare_floor_night_decline", ArtStyles.Base, none), Is.EqualTo(0.5f), "the open aisle");
            Assert.That(Art.Focus("flare_lounge_night", ArtStyles.Base, none), Is.EqualTo(0.87f), "the piano");
        }

        /// <summary>The motel lot opens on Dot's office, and the arrival's river view on the same plates doesn't.</summary>
        [Test]
        public void TheMotelLot_IsFramedOnTheOffice()
        {
            System.Func<string, string, bool> none = (style, tag) => false;
            Assert.That(Art.Focus("motel_lot_day", ArtStyles.Base, none), Is.EqualTo(0.15f));
            Assert.That(Art.Focus("motel_lot_night_winter", ArtStyles.Base, none), Is.EqualTo(0.15f));
            Assert.That(Art.Focus("motel_river_night", ArtStyles.Base, none), Is.EqualTo(0.4f));
        }

        [Test]
        public void AStyleShowingTheBaseArt_UsesTheBaseFraming() =>
            Assert.That(Art.Focus("kasia_front_day", "alt", (style, tag) => false), Is.EqualTo(0.45f));

        [Test]
        public void TheBaseStyle_LooksOnlyInTheBaseFolders() =>
            Assert.That(ArtStyles.PathsFor(ArtStyles.Base, "Plates/kasia_bar_night"), Is.EqualTo(new[] { "Plates/kasia_bar_night" }));

        [Test]
        public void AnotherStyle_LooksInItsOwnFolderFirst_ThenFallsBackToTheBaseArt() =>
            Assert.That(ArtStyles.PathsFor("alt", "Poses/dot_neutral"),
                Is.EqualTo(new[] { "Styles/alt/Poses/dot_neutral", "Poses/dot_neutral" }));

        [Test]
        public void TheBaseStyle_IsOneOfTheChoices() =>
            Assert.That(ArtStyles.All, Does.Contain(ArtStyles.Base));

        /// <summary>Every face in the crowd roster was imported and loads as a sprite, and each is a patron or a worker.</summary>
        [Test]
        public void EveryFaceInTheRoster_Loads()
        {
            string roster = File.ReadAllText(Path.Combine(UnityEngine.Application.dataPath, "Resources", "Faces", "faces.json"));
            var ids = Regex.Matches(roster, "\"id\": \"([^\"]+)\"");
            Assert.That(ids.Count, Is.GreaterThan(0));
            foreach (Match id in ids)
                Assert.That(Art.Face(id.Groups[1].Value), Is.Not.Null, id.Groups[1].Value);
            foreach (Match type in Regex.Matches(roster, "\"type\": \"([^\"]+)\""))
                Assert.That(type.Groups[1].Value, Is.EqualTo("patron").Or.EqualTo("worker"));
        }

        /// <summary>Sam and Chris are drawn (Mike, 2026-12-19), and so is everyone else who speaks at the bar.</summary>
        [Test]
        public void EveryPoseAtKasiasTap_Loads()
        {
            string ink = File.ReadAllText(Path.Combine(UnityEngine.Application.dataPath, "Resources", "Story", "kasias_tap.ink"));
            var tags = new HashSet<string>();
            foreach (Match tag in Regex.Matches(ink, "# pose: (\\w+)")) tags.Add(tag.Groups[1].Value);
            tags.Remove("none");
            Assert.That(tags, Is.SupersetOf(new[] { "sam_neutral", "sam_jab", "sam_soft", "chris_neutral", "chris_stuck", "chris_laugh" }));
            foreach (string tag in tags) Assert.That(Art.Pose(tag), Is.Not.Null, tag);
        }

        /// <summary>Whoever has the motel desk is drawn: a pose without its picture is skipped, and the desk would look empty.</summary>
        [Test]
        public void EveryPoseAtTheSlackWater_Loads()
        {
            string ink = File.ReadAllText(Path.Combine(UnityEngine.Application.dataPath, "Resources", "Story", "slack_water.ink"));
            var tags = new HashSet<string>();
            foreach (Match tag in Regex.Matches(ink, "# pose: (\\w+)")) tags.Add(tag.Groups[1].Value);
            tags.Remove("none");
            Assert.That(tags, Does.Contain("dot_neutral").And.Contain("doreen_neutral").And.Contain("curtis_neutral"));
            foreach (string tag in tags) Assert.That(Art.Pose(tag), Is.Not.Null, tag);
        }
    }
}
