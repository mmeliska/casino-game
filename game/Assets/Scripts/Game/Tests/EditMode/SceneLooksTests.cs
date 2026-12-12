using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Starflare.Game;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// The conversation look: the brief's starting values, the room's light by place and time
    /// of day, and which poses belong to the same character (and so change expression in place).
    /// </summary>
    public class SceneLooksTests
    {
        [Test]
        public void TheDefaults_AreTheBriefsStartingValues()
        {
            var look = SceneLooks.Default;
            Assert.That(look.Background.Brightness, Is.EqualTo(0.75f));
            Assert.That(look.Background.Saturation, Is.EqualTo(0.85f));
            Assert.That(look.Background.Contrast, Is.EqualTo(0.95f));
            Assert.That(look.Background.Blur, Is.EqualTo(1.5f));
            Assert.That(look.Background.Vignette, Is.EqualTo(0.25f));
            Assert.That(look.Landscape.FigureX, Is.LessThan(0.2f), "at the side of the screen (Mike, 2026-11-28)");
            Assert.That(look.Landscape.OnRight, Is.False, "the left, unless a place says otherwise");
            Assert.That(look.Landscape.FigureHeight, Is.EqualTo(1320 * 1.25f), "a quarter bigger than before");
            Assert.That(look.Landscape.PanelRight - look.Landscape.PanelLeft, Is.GreaterThanOrEqualTo(0.55f), "the text gets most of the width");
            Assert.That(look.ListenerBrightness, Is.InRange(0.65f, 0.75f));
            Assert.That(look.SpeakerBrightness, Is.InRange(1f, 1.05f));
            Assert.That(look.HudOpacity, Is.EqualTo(0.8f));
        }

        [Test]
        public void TheFigure_StandsClearOfTheTopBar_AndTheBottomEdgeCutsIt()
        {
            foreach (var (framing, height) in new[] { (SceneLooks.Default.Landscape, 1080f), (SceneLooks.Default.Portrait, 1920f) })
            {
                Assert.That(framing.HeadRoom, Is.GreaterThanOrEqualTo(170), "the top bar is about 150 high");
                float floor = height - framing.HeadRoom - framing.FigureHeight;
                Assert.That(floor, Is.LessThan(0), "cut by the bottom edge, not floating over the plate's floor");
            }
        }

        [Test]
        public void KasiasTap_IsLamplit_DayAndNight()
        {
            var night = SceneLooks.For("kasia_bar_night");
            Assert.That(night.LightStrength, Is.GreaterThan(0));
            Assert.That(night.Light.b, Is.LessThan(night.Light.r), "warm");
            Assert.That(SceneLooks.For("kasia_bar_night_weekend_2").LightStrength, Is.EqualTo(night.LightStrength));
            Assert.That(SceneLooks.For("kasia_bar_day").LightStrength, Is.EqualTo(night.LightStrength), "no windows");
            Assert.That(SceneLooks.For("lanes_counter_day").LightStrength, Is.EqualTo(0), "a room with windows, by day, as drawn");
        }

        [Test]
        public void OutdoorsAtNight_IsCool_AndAPlaceWithNoEntry_TakesTheDefaults()
        {
            var lot = SceneLooks.For("motel_lot_night");
            Assert.That(lot.Light.b, Is.GreaterThan(lot.Light.r), "cool");
            Assert.That(SceneLooks.For("lanes_lanes_night").Equals(SceneLooks.Default), Is.True);
            Assert.That(SceneLooks.For("kasia_barn_night").LightStrength, Is.EqualTo(0), "a view's name, not just its start");
        }

        [TestCase("kasia_joke", "kasia")]
        [TestCase("gus_old_days", "gus")]
        [TestCase("ray_hands_in_pockets", "ray")]
        [TestCase("maid_of_honor_hand_out", "maid_of_honor")]
        [TestCase("brides_brother_neutral", "brides_brother")]
        public void APoseTag_NamesItsCharacter(string tag, string who) =>
            Assert.That(SceneLooks.CharacterOf(tag), Is.EqualTo(who));

        /// <summary>
        /// Every character with a long id (an underscore in it) is listed, or their poses would
        /// split into several figures and they'd walk off and on at every expression.
        /// </summary>
        [Test]
        public void EveryPoseInTheStory_BelongsToACharacterWithOtherPoses_OrStandsAlone()
        {
            var tags = Directory.GetFiles(Path.Combine(Application.dataPath, "Resources/Story"), "*.ink")
                .SelectMany(file => Regex.Matches(File.ReadAllText(file), @"#\s*(?:pose|with):\s*([a-z_]+)").Cast<Match>())
                .Select(m => m.Groups[1].Value)
                .Where(tag => tag != "none")
                .Distinct()
                .ToList();
            Assert.That(tags, Is.Not.Empty);
            foreach (var tag in tags)
            {
                string who = SceneLooks.CharacterOf(tag);
                Assert.That(tag.StartsWith(who), Is.True);
                Assert.That(who, Does.Not.EndWith("_"));
                // A first word that isn't a character ("maid") means a long id is missing from the list.
                Assert.That(new[] { "maid", "brides", "bride" }, Does.Not.Contain(who), $"{tag} needs its id listed in SceneLooks");
            }
        }
    }
}
