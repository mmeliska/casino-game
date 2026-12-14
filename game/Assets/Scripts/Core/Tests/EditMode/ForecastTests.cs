using System;
using System.Collections.Generic;
using NUnit.Framework;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// The weather (Mike, 2026-11-25): random for each playthrough but fixed for an hour once
    /// seen, seasonal (snow only from late October to early April), and its temperature always
    /// agrees with its sky.
    /// </summary>
    public class ForecastTests
    {
        static readonly int[] Seeds = { 0, 1, 7, 42, 1234567, -998877 };

        /// <summary>Every three-hour spell over two years from the arrival, for one seed.</summary>
        static IEnumerable<(int day, int minute, Weather weather)> TwoYears(int seed)
        {
            for (int day = 1; day <= 2 * GameClock.DaysPerYear; day++)
            for (int minute = 0; minute < GameClock.MinutesPerDay; minute += Forecast.SpellMinutes / 2)
                yield return (day, minute, Forecast.At(seed, day, minute));
        }

        static int DayOfYear(int day) => GameClock.DayOfYearOf(day);

        [Test]
        public void TheSameHour_HasTheSameWeather_EveryTimeYouLook()
        {
            foreach (int seed in Seeds)
                for (int day = 1; day < 60; day += 7)
                    Assert.That(Forecast.At(seed, day, 15 * 60), Is.EqualTo(Forecast.At(seed, day, 15 * 60)));
        }

        [Test]
        public void EachPlaythrough_HasItsOwnWeather()
        {
            int differ = 0;
            for (int day = 2; day <= 60; day++)
                if (!Forecast.At(1, day, 12 * 60).Equals(Forecast.At(2, day, 12 * 60))) differ++;
            Assert.That(differ, Is.GreaterThan(30));
        }

        [Test]
        public void ItOnlySnows_FromLateOctoberToEarlyApril()
        {
            foreach (int seed in Seeds)
                foreach (var (day, minute, weather) in TwoYears(seed))
                    if (weather.Sky == Sky.Snow)
                        Assert.That(Forecast.SnowSeason(DayOfYear(day)), Is.True,
                            $"snow on {new GameClock { Day = day }.DateLabel} (seed {seed})");
        }

        [Test]
        public void EveryWinter_GetsSnow_AndEverySummer_Rain()
        {
            foreach (int seed in Seeds)
            {
                int snowy = 0, rainy = 0;
                foreach (var (day, _, weather) in TwoYears(seed))
                {
                    int month = GameClock.MonthOf(DayOfYear(day));
                    if (weather.Sky == Sky.Snow && (month == 12 || month <= 2)) snowy++;
                    if (weather.Raining && month >= 6 && month <= 8) rainy++;
                }
                Assert.That(snowy, Is.GreaterThan(20), $"seed {seed}");
                Assert.That(rainy, Is.GreaterThan(20), $"seed {seed}");
            }
        }

        [Test]
        public void TheTemperature_AgreesWithTheSky()
        {
            foreach (int seed in Seeds)
                foreach (var (day, minute, weather) in TwoYears(seed))
                {
                    if (weather.Sky == Sky.Snow)
                        Assert.That(weather.Temperature, Is.LessThanOrEqualTo(Forecast.SnowAtOrBelow), $"{weather} (seed {seed}, day {day})");
                    if (weather.Raining)
                        Assert.That(weather.Temperature, Is.GreaterThan(Forecast.SnowAtOrBelow), $"{weather} (seed {seed}, day {day})");
                }
        }

        [Test]
        public void Thunderstorms_ComeInTheWarmMonths()
        {
            foreach (int seed in Seeds)
                foreach (var (day, _, weather) in TwoYears(seed))
                    if (weather.Sky == Sky.Storm)
                    {
                        int month = GameClock.MonthOf(DayOfYear(day));
                        Assert.That(month, Is.InRange(3, 10), $"seed {seed}, day {day}");
                        Assert.That(weather.Temperature, Is.GreaterThanOrEqualTo(50), $"seed {seed}, day {day}");
                    }
        }

        [Test]
        public void January_IsColdAndJuly_IsWarm()
        {
            foreach (int seed in Seeds)
            {
                double january = 0, july = 0;
                int januaryCount = 0, julyCount = 0;
                foreach (var (day, _, weather) in TwoYears(seed))
                {
                    int month = GameClock.MonthOf(DayOfYear(day));
                    if (month == 1) { january += weather.Temperature; januaryCount++; }
                    if (month == 7) { july += weather.Temperature; julyCount++; }
                    Assert.That(weather.Temperature, Is.InRange(-25, 105), $"seed {seed}, day {day}");
                }
                Assert.That(january / januaryCount, Is.InRange(15, 35), $"seed {seed}");
                Assert.That(july / julyCount, Is.InRange(65, 85), $"seed {seed}");
            }
        }

        /// <summary>Hour to hour, through midnight too, the temperature moves a few degrees, not a jump.</summary>
        [Test]
        public void TheTemperature_RunsSmoothlyHourToHour()
        {
            foreach (int seed in Seeds)
            {
                int last = Forecast.At(seed, 1, 0).Temperature;
                for (int hour = 1; hour < 24 * 365; hour++)
                {
                    int now = Forecast.At(seed, 1 + hour / 24, hour % 24 * 60).Temperature;
                    Assert.That(Math.Abs(now - last), Is.LessThanOrEqualTo(10), $"seed {seed}, hour {hour}");
                    last = now;
                }
            }
        }

        [Test]
        public void TheSky_HoldsForAThreeHourSpell()
        {
            foreach (int seed in Seeds)
                for (int day = 2; day < 100; day++)
                for (int spell = 0; spell < 8; spell++)
                {
                    int start = spell * Forecast.SpellMinutes;
                    Assert.That(Forecast.At(seed, day, start + Forecast.SpellMinutes - 1).Sky, Is.EqualTo(Forecast.At(seed, day, start).Sky));
                }
        }

        /// <summary>The arrival night is fair, so the first look at the rocket sign is clear (A1.1).</summary>
        [Test]
        public void TheArrival_IsAlwaysDry()
        {
            for (int seed = 0; seed < 200; seed++)
                for (int minute = 0; minute < GameClock.MinutesPerDay; minute += 60)
                    Assert.That(Forecast.At(seed, 1, minute).Sky, Is.EqualTo(Sky.Clear).Or.EqualTo(Sky.PartlyCloudy));
        }

        /// <summary>
        /// The day after the arrival rains in daylight, as Kasia's regulars say on night one: the
        /// TV's outlook says rain, and it's raining at noon. (Mike, 2026-12-14).
        /// </summary>
        [Test]
        public void TheDayAfterTheArrival_Rains()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                Assert.That(Forecast.Outlook(seed, Forecast.RainyDay).sky, Is.EqualTo(Sky.Rain), $"seed {seed}");
                Assert.That(Forecast.At(seed, Forecast.RainyDay, 12 * 60).Sky, Is.EqualTo(Sky.Rain), $"seed {seed}");
            }
        }

        [TestCase(Sky.Rain)]
        [TestCase(Sky.Snow)]
        [TestCase(Sky.Clear)]
        public void MinutesUntil_FindsTheNextSpellWithThatSky(Sky sky)
        {
            const int seed = 42, day = 3, minute = 10 * 60 + 15;
            int minutes = Forecast.MinutesUntil(seed, day, minute, sky);
            Assert.That(minutes, Is.GreaterThan(0));
            var clock = new GameClock { WeatherSeed = seed, Day = day, MinuteOfDay = minute };
            clock.Advance(minutes);
            Assert.That(clock.Weather.Sky, Is.EqualTo(sky));
            Assert.That(clock.MinuteOfDay % Forecast.SpellMinutes, Is.EqualTo(0), "at the start of the spell");
        }

        [Test]
        public void TheClock_ReadsItsOwnWeather()
        {
            var clock = new GameClock { WeatherSeed = 9, Day = 40, MinuteOfDay = 14 * 60 };
            Assert.That(clock.Weather, Is.EqualTo(Forecast.At(9, 40, 14 * 60)));
        }

        [Test]
        public void ANewGame_GetsItsOwnSeed_AndTheDebugPanelCanChangeIt()
        {
            var one = new PlayerState();
            var two = new PlayerState();
            Assert.That(one.Clock.WeatherSeed, Is.Not.EqualTo(two.Clock.WeatherSeed));

            int changed = 0, before = one.Clock.WeatherSeed;
            one.Changed += () => changed++;
            one.ChangeWeather();
            Assert.That(one.Clock.WeatherSeed, Is.Not.EqualTo(before));
            Assert.That(changed, Is.EqualTo(1));
        }

        [Test]
        public void TheTemperature_ShowsInDegrees() =>
            Assert.That(new Weather(Sky.Cloudy, 54).TemperatureLabel, Is.EqualTo("54°"));

        [Test]
        public void TheOutlook_ComesTrue()
        {
            foreach (int seed in Seeds)
            for (int day = 1; day <= GameClock.DaysPerYear; day++)
            {
                var (sky, high) = Forecast.Outlook(seed, day);
                var spells = new List<Sky>();
                for (int minute = GameClock.MorningStart; minute < GameClock.MinutesPerDay; minute += Forecast.SpellMinutes)
                    spells.Add(Forecast.At(seed, day, minute).Sky);
                Assert.That(spells, Does.Contain(sky), $"seed {seed}, day {day}");
                bool wet = sky == Sky.Rain || sky == Sky.Snow || sky == Sky.Storm;
                if (!wet) Assert.That(spells, Has.None.Matches<Sky>(s => s == Sky.Rain || s == Sky.Snow || s == Sky.Storm), $"seed {seed}, day {day}");
                Assert.That(high, Is.EqualTo(Forecast.At(seed, day, 15 * 60).Temperature));
            }
        }
    }
}
