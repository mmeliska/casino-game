using System.Collections.Generic;
using Starflare.Regulars;
using UnityEngine;

namespace Starflare.Bowling
{
    /// <summary>
    /// What the venue hands the lane at sit-down: tonight's oil (worn by the clock), the balls you
    /// can throw and whether you've got shoes, who's on the lanes and their faces, a sub night's match if you're
    /// subbing, a coached frame if a teacher's over your shoulder, and the night's seed. The lane
    /// never works any of it out.
    /// </summary>
    public sealed class LaneSetup
    {
        public LaneOil Oil;

        /// <summary>The ball you start with.</summary>
        public BowlingBall Ball = BowlingBall.House;

        /// <summary>Every ball you can throw, the house ball first; with more than one you can switch before any throw (Mike, 2026-12-18).</summary>
        public IReadOnlyList<BowlingBall> Balls = new[] { BowlingBall.House };

        public bool OwnShoes;
        public IReadOnlyList<Bowler> Regulars = new Bowler[0];

        /// <summary>
        /// Tonight's challenges so far, kept by the venue so a regular who's done for the night stays
        /// done when you leave the lane and come back. Null starts them afresh.
        /// </summary>
        public Challenges<Bowler> Challenges;

        /// <summary>The regulars' and a sub night's bowlers' faces, by <see cref="Bowler.Face"/>; a missing one shows an initial.</summary>
        public IReadOnlyDictionary<string, Sprite> Faces = new Dictionary<string, Sprite>();

        public LeagueMatch Match;
        public PracticeFrame Practice;

        /// <summary>
        /// Someone you've just met who wants a friendly game, for nothing (Raffy, the first night you
        /// bowl with him; Mike, 2026-12-14): it's your first game, after a coached frame if there is
        /// one, and his name never comes up as a challenger again tonight. Null for none.
        /// </summary>
        public Bowler Friendly;

        /// <summary>
        /// The advice button's label, naming whoever you ask ("Ask Juan for advice"), or null for
        /// no button. Asking raises <see cref="BowlingLane.AdviceAsked"/>.
        /// </summary>
        public string Advice;
        public int Seed;

        /// <summary>
        /// How far behind the foul line the camera's eye is, in feet: a device setting while it's
        /// picked on a phone (the look pass, phase 5).
        /// </summary>
        public double EyeFt = LaneProjection.DefaultEye;

        /// <summary>How the lanes are lit and coloured: a device setting while it's tuned on a phone (phase 7d).</summary>
        public LaneLook Look = new LaneLook();
    }
}
