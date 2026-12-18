using System;
using System.Collections.Generic;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Everything you can carry, by its <see cref="StoryContract.Items"/> id: its name, its picture
    /// and what its page in the phone's Items lets you do (Mike, 2026-12-18). Design data; what
    /// the page says is story-aware and lives in items.ink.
    /// </summary>
    public static class ItemCatalog
    {
        /// <summary>
        /// The one button on an item's page: its label, the scene it plays and when it's there. With
        /// <see cref="View"/> it only works at that view of a place, and everywhere else the page
        /// says <see cref="Elsewhere"/> instead.
        /// </summary>
        public sealed class ItemAction
        {
            public readonly string Label, Knot, View, Elsewhere;
            public readonly Func<StoryBridge, bool> When;

            public ItemAction(string label, string knot, Func<StoryBridge, bool> when, string view = null, string elsewhere = "")
            {
                Label = label;
                Knot = knot;
                When = when;
                View = view;
                Elsewhere = elsewhere;
            }
        }

        public sealed class Entry
        {
            public readonly string Name;

            /// <summary>The design's story key: it can't be pawned or stolen. For Troy's shop and the rival's theft, when they come.</summary>
            public readonly bool StoryKey;

            public readonly ItemAction Action;
            readonly Func<Sprite> _picture;

            /// <summary>Its picture, or null until it's drawn.</summary>
            public Sprite Picture => _picture();

            public Entry(string name, Func<Sprite> picture, bool storyKey = false, ItemAction action = null)
            {
                Name = name;
                _picture = picture;
                StoryKey = storyKey;
                Action = action;
            }
        }

        static Func<Sprite> Drawn(string id) => () => Art.Item(id);

        static readonly Dictionary<string, Entry> Entries = new Dictionary<string, Entry>
        {
            [StoryContract.Items.CouponBox] = new Entry("Box of drink coupons", Drawn(StoryContract.Items.CouponBox), storyKey: true),
            [StoryContract.Items.RaffyEnvelope] = new Entry("Raffy's envelope", Drawn(StoryContract.Items.RaffyEnvelope), storyKey: true,
                new ItemAction("Open it", StoryContract.Knots.OpenEnvelope, story => !story.Flag(StoryContract.OpenedEnvelope))),
            [StoryContract.Items.RaffyDrive] = new Entry("Thumb drive", Drawn(StoryContract.Items.RaffyDrive), storyKey: true,
                new ItemAction("Plug it in", StoryContract.Knots.PlugInDrive, RaffysEnvelope.CanPlugInTheDrive,
                    SlackWaterMotel.Room, "It needs a computer. There's one in your room.")),
            [StoryContract.Items.RaffyHelmet] = new Entry("Raffy's helmet", Drawn(StoryContract.Items.RaffyHelmet), storyKey: true),
            // Drawn for the lane already.
            [StoryContract.Items.UrethaneBall] = new Entry("Urethane ball", () => Art.BowlingSprite("ball_urethane")),
            [StoryContract.Items.ReactiveBall] = new Entry("Reactive ball", () => Art.BowlingSprite("ball_reactive")),
            [StoryContract.Items.BowlingShoes] = new Entry("Bowling shoes", () => Art.BowlingSprite("shoes")),
        };

        /// <summary>An item by its id; throws for one that isn't listed, so a typo fails loudly.</summary>
        public static Entry Of(string id) =>
            Entries.TryGetValue(id, out var entry) ? entry : throw new ArgumentException($"'{id}' isn't in the item catalogue.", nameof(id));

        public static bool Has(string id) => id != null && Entries.ContainsKey(id);
    }
}
