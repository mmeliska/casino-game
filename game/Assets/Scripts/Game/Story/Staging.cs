namespace Starflare.Game
{
    /// <summary>
    /// Who's on stage in a scene, and who's speaking: the panel kit's two-shot (writing.md),
    /// one or two figures. "# pose:" names the speaker; "# with:" brings a second figure on
    /// beside them, who stays, dimmed, while the other talks. Each figure keeps its spot until
    /// it leaves, so a change of speaker only moves the light. Without "# with:" a new pose
    /// takes the speaker's spot, as scenes always have.
    /// </summary>
    public sealed class Staging
    {
        /// <summary>Slot 0 is the speaker's spot; slot 1 is beside it.</summary>
        public const int Slots = 2;

        readonly string[] _who = new string[Slots];
        readonly string[] _pose = new string[Slots];

        /// <summary>The slot whose figure is speaking, or -1.</summary>
        public int Active { get; private set; } = -1;

        public string Who(int slot) => _who[slot];
        public string Pose(int slot) => _pose[slot];

        public bool Occupied => _who[0] != null || _who[1] != null;

        /// <summary>How many figures are on stage.</summary>
        public int Count => (_who[0] != null ? 1 : 0) + (_who[1] != null ? 1 : 0);

        /// <summary>
        /// "# pose:": this figure speaks. Someone already on stage changes expression and takes the
        /// light where they stand; anyone else takes the speaker's spot. Null ("none") clears the stage.
        /// </summary>
        public void Speak(string poseTag)
        {
            if (poseTag == null)
            {
                Clear();
                return;
            }
            string who = SceneLooks.CharacterOf(poseTag);
            int slot = SlotOf(who);
            if (slot < 0) slot = Active >= 0 ? Active : _who[0] == null ? 0 : 1;
            _who[slot] = who;
            _pose[slot] = poseTag;
            Active = slot;
        }

        /// <summary>
        /// "# with:": this figure is on stage beside the speaker, listening. Someone already on
        /// stage just changes expression. Null ("none") sends the listener off.
        /// </summary>
        public void Beside(string poseTag)
        {
            if (poseTag == null)
            {
                for (int slot = 0; slot < Slots; slot++)
                    if (slot != Active) _who[slot] = _pose[slot] = null;
                return;
            }
            string who = SceneLooks.CharacterOf(poseTag);
            int at = SlotOf(who);
            if (at < 0) at = Active >= 0 ? 1 - Active : 1;
            _who[at] = who;
            _pose[at] = poseTag;
        }

        /// <summary>Everyone off: a new plate, or "# pose: none".</summary>
        public void Clear()
        {
            for (int slot = 0; slot < Slots; slot++) _who[slot] = _pose[slot] = null;
            Active = -1;
        }

        /// <summary>
        /// Whether this slot's figure is lit as the speaker: the one speaking, or the only figure
        /// on stage, whoever brought them on.
        /// </summary>
        public bool Lit(int slot) => _who[slot] != null && (slot == Active || Count == 1);

        int SlotOf(string who)
        {
            for (int slot = 0; slot < Slots; slot++)
                if (_who[slot] == who) return slot;
            return -1;
        }
    }
}
