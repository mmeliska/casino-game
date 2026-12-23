namespace Starflare.Game
{
    /// <summary>
    /// How a figure moves, all of it to tune by eye: how long a change of pose takes, how fast she
    /// breathes, talks and blinks, and how much of the idle movement there is.
    /// </summary>
    public sealed class FigureMotion
    {
        /// <summary>Scales everything she does while standing there: 0 holds her still, 1 is as designed.</summary>
        public float Liveliness = 1;

        /// <summary>Seconds for a change of pose to reach a drawing's face, its head and the rest of it. In 3D a change is a cut.</summary>
        public float FaceSeconds = 0.22f, HeadSeconds = 0.38f, BodySeconds = 0.55f;

        /// <summary>After a cut she lands a little low, in the painting's pixels, and comes up into the pose over this many seconds.</summary>
        public float SettleBy = 3, SettleSeconds = 0.3f;

        /// <summary>Seconds a breath takes, in and out.</summary>
        public float BreathSeconds = 3.8f;

        /// <summary>How deep she breathes: 0 is not at all. At 1 it was a little too much (Mike, 2026-12-23).</summary>
        public float BreathDepth = 0.6f;

        /// <summary>How far she turns to and fro on her feet, in degrees, in 3D.</summary>
        public float TurnsBy = 6;

        /// <summary>Seconds between blinks, at least and at most.</summary>
        public float BlinkFrom = 1.8f, BlinkTo = 5.2f;
        public float BlinkSeconds = 0.17f;

        /// <summary>Letters she gets through in a second of talking: slower than the text types out, near real speech.</summary>
        public float LettersPerSecond = 17;

        /// <summary>How far her mouth opens on an open vowel, beside a laugh's 1.</summary>
        public float TalkOpen = 0.5f;

        /// <summary>How long a laugh or a wave carries on after she takes the pose.</summary>
        public float GestureSeconds = 1.9f;

        /// <summary>How stiff the braid, the towel and her loose hair are, and how soon they settle.</summary>
        public float Stiffness = 46, Damping = 5.5f;
    }
}
