namespace Starflare.Game
{
    /// <summary>
    /// One character's own framing on stage (<see cref="SceneLooks"/>), applied to every one of
    /// their poses alike so the figure never jumps when their expression changes.
    /// </summary>
    public struct CharacterFraming
    {
        /// <summary>Their height beside the scene's figure height: 0.9 stands a tenth shorter.</summary>
        public float Scale;

        /// <summary>Canvas units up (or down, negative) from where they'd stand.</summary>
        public float Lift;

        /// <summary>Canvas units right (or left, negative) from their spot.</summary>
        public float Shift;

        public static readonly CharacterFraming Plain = new CharacterFraming { Scale = 1 };
    }
}
