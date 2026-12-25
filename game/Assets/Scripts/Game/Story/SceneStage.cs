using System;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Game
{
    /// <summary>
    /// How a scene presents a conversation, between the plate and the dialogue box. While anyone
    /// is on stage the plate steps back (darker, a little greyer and softer, with a vignette
    /// round the speaker's face) and the figures stand in front of it, big and sharp, cut off by
    /// the bottom edge, each with a soft shadow and the room's light; in a two-shot whoever isn't
    /// speaking dims. When the stage empties the plate comes back as drawn. Everything is from
    /// the scene's <see cref="SceneLook"/> (<see cref="SceneLooks"/>), so no scene sets any of it.
    ///
    /// The plate and the dialogue belong to the <see cref="StoryPlayer"/>; the stage only grades
    /// the plate's images, which leaves the figures, the text and the top bar untouched.
    /// </summary>
    public sealed class SceneStage : MonoBehaviour
    {
        const float MaxStep = 1f / 30f;

        readonly Staging _staging = new Staging();
        readonly StageFigure[] _figures = new StageFigure[Staging.Slots];

        RectTransform _area;
        Image _plate;
        PictureGrade _plateGrade;
        RoomView[] _rooms;
        SceneLook _look = SceneLooks.Default;
        Tween _talk = new Tween(0);
        Vector2 _arrangedFor, _gradedAt;
        bool _reducedMotion, _conversation, _dirty;

        /// <summary>Someone came on stage (true) or the last one left (false): the top bar steps back or forward.</summary>
        public event Action<bool> ConversationChanged;

        public SceneLook Look => _look;
        public bool Conversation => _conversation;

        /// <summary>The phone asked for less motion as this scene began (<see cref="Ui.ReducedMotion"/>).</summary>
        public bool ReducedMotion => _reducedMotion;

        /// <summary>The pose standing in a slot (0, the speaker's spot, or 1 beside it), or null.</summary>
        public string PoseIn(int slot) => _staging.Pose(slot);

        /// <summary>Whether a slot's figure is lit as the speaker.</summary>
        public bool IsLit(int slot) => _staging.Lit(slot);

        /// <summary>
        /// Builds the figures in <paramref name="area"/> (the safe area, under the dialogue) and
        /// grades <paramref name="plates"/>, the plate and the one fading out under it, the first
        /// of which frames the vignette. Who's in behind them is the <paramref name="visit"/>'s
        /// (<see cref="RoomCrowd"/>), or as painted without one.
        /// </summary>
        public void Init(RectTransform area, RoomVisit visit, params Image[] plates)
        {
            _area = area;
            _plate = plates[0];
            _rooms = Array.ConvertAll(plates, plate => RoomView.Over(plate, visit));
            var graded = new Graphic[plates.Length * 2];
            plates.CopyTo(graded, 0);
            for (int i = 0; i < _rooms.Length; i++) graded[plates.Length + i] = _rooms[i].Graphic;
            _plateGrade = new PictureGrade(graded);
            // The spot beside goes on first, so the speaker's spot stands in front of it.
            _figures[1] = new StageFigure(area, "Figure Beside");
            _figures[0] = new StageFigure(area, "Figure");
            foreach (var figure in _figures) figure.Restyle(_look);
        }

        void OnDestroy()
        {
            _plateGrade?.Destroy();
            foreach (var figure in _figures) figure?.Destroy();
        }

        /// <summary>A scene starts: an empty stage and the plate as drawn, at once.</summary>
        public void Begin(bool reducedMotion)
        {
            _reducedMotion = reducedMotion;
            Reset();
        }

        /// <summary>The scene's gone (the screen's dark): empty the stage at once.</summary>
        public void Clear() => Reset();

        /// <summary>A new plate: its own look, and everyone off stage, as a new panel.</summary>
        public void SetPlate(string plateTag)
        {
            _look = SceneLooks.For(plateTag);
            foreach (var figure in _figures) figure.Restyle(_look);
            _staging.Clear();
            Restage();
        }

        /// <summary>"# pose:": this figure speaks; null clears the stage.</summary>
        public void Speak(string poseTag)
        {
            _staging.Speak(poseTag);
            Restage();
        }

        /// <summary>"# with:": this figure stands beside the speaker; null sends them off.</summary>
        public void Beside(string poseTag)
        {
            _staging.Beside(poseTag);
            Restage();
        }

        /// <summary>
        /// A line comes up, said by <paramref name="who"/> (a cast id, or null for narration and
        /// walk-ons): a moving figure's mouth moves to its own lines and stops for anyone else's.
        /// </summary>
        public void Say(string who, string line)
        {
            foreach (var figure in _figures) figure.Say(who != null && figure.Who == who ? line : "");
        }

        /// <summary>The debug panel switched styles: whoever's here changes where they stand.</summary>
        public void ShowFiguresAgain()
        {
            foreach (var figure in _figures)
                if (figure.Who != null) figure.ShowAgain(Art.Pose(figure.Tag), _reducedMotion);
        }

        /// <summary>The moving figure standing in a slot, or null if a painted pose or nobody is; for tests.</summary>
        public LiveFigure LiveIn(int slot) => _figures[slot].Drawn;

        /// <summary>The plate that's showing in layers (<see cref="RoomView"/>), or null while it's painted; for tests.</summary>
        public string RoomShown => _rooms[0].Room;

        /// <summary>The screen turned or resized: everyone back to their spots for it.</summary>
        public void Arrange()
        {
            _arrangedFor = _area.rect.size;
            for (int slot = 0; slot < Staging.Slots; slot++) Place(slot);
            _dirty = true;
        }

        void Reset()
        {
            _staging.Clear();
            _look = SceneLooks.Default;
            foreach (var figure in _figures)
            {
                figure.Restyle(_look);
                figure.Remove();
            }
            _talk.Set(0);
            SetConversation(false);
            ApplyPlate();
        }

        /// <summary>Brings the figures in line with the staging: who walks on, who changes expression, who's lit, who leaves.</summary>
        void Restage()
        {
            for (int slot = 0; slot < Staging.Slots; slot++)
            {
                var figure = _figures[slot];
                string who = _staging.Who(slot), tag = _staging.Pose(slot);
                bool lit = _staging.Lit(slot);
                if (who == null)
                {
                    if (figure.Who != null) figure.Leave();
                    continue;
                }
                var sprite = Art.Pose(tag);
                if (who != figure.Who)
                {
                    if (figure.Shown) figure.Remove();
                    Place(slot, who);
                    figure.Enter(who, tag, sprite, lit, _reducedMotion);
                    continue;
                }
                if (tag != figure.Tag) figure.Swap(tag, sprite);
                figure.Light(lit);
            }

            SetConversation(_staging.Occupied);
            _talk.To(_staging.Occupied ? 1 : 0, _staging.Occupied ? _look.Timing.Background : _look.Timing.Exit);
            _dirty = true;
        }

        void Place(int slot) => Place(slot, _figures[slot].Who);

        /// <summary>
        /// Every figure stands on one floor, set by the scene's figure height and head room, so a
        /// figure beside the speaker (smaller, further back) or a character framed shorter has
        /// their head lower, not their feet higher.
        /// </summary>
        void Place(int slot, string who)
        {
            if (who == null) return;
            var framing = OrientationLayout.IsLandscape ? _look.Landscape : _look.Portrait;
            var character = SceneLooks.Character(who);
            var area = _area.rect;
            float floor = area.height - framing.HeadRoom - framing.FigureHeight;
            float height = framing.FigureHeight * character.Scale * (slot == 0 ? 1 : framing.ListenerScale);
            float across = slot == 0 ? framing.FigureX : framing.ListenerX;
            float x = (framing.OnRight ? 1 - across : across) * area.width;
            // The figures anchor at the area's bottom centre.
            var foot = new Vector2(x - area.width / 2 + character.Shift, floor + character.Lift);
            _figures[slot].Place(foot, height);
        }

        void SetConversation(bool on)
        {
            if (on == _conversation) return;
            _conversation = on;
            ConversationChanged?.Invoke(on);
        }

        void Update()
        {
            // A turn rearranges before the canvas has resized, so the spots are measured again
            // once the stage's own size has caught up.
            if (_area.rect.size != _arrangedFor) Arrange();
            // The plate panned under the figures (a look around): the vignette follows the face.
            if (_plate.rectTransform.anchoredPosition != _gradedAt) _dirty = true;
            float step = Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            bool moved = _talk.Step(step);
            foreach (var figure in _figures) moved |= figure.Step(step);
            if (moved || _dirty) ApplyPlate();
        }

        /// <summary>After everything that puts a plate up, so a place in layers never shows its stand-in for a frame.</summary>
        void LateUpdate()
        {
            foreach (var room in _rooms) room.Step();
        }

        /// <summary>
        /// The plate's grade, part way to the look's as the conversation fades in or out, with the
        /// vignette's clear middle on the speaker's face (or the only figure's).
        /// </summary>
        void ApplyPlate()
        {
            _dirty = false;
            _gradedAt = _plate.rectTransform.anchoredPosition;
            var rect = _plate.rectTransform.rect;
            if (rect.width <= 0 || rect.height <= 0) return;
            var target = _look.Background;
            var focus = FocusFigure();
            if (focus != null)
            {
                // The figure stands in the stage area; the vignette is drawn in the plate's own coordinates.
                var area = _area.rect;
                var local = new Vector2(area.center.x, area.yMin) + focus.Focus;
                var world = _area.TransformPoint(local);
                Vector2 onPlate = _plate.rectTransform.InverseTransformPoint(world);
                target.VignetteCentre = new Vector2((onPlate.x - rect.xMin) / rect.width, (onPlate.y - rect.yMin) / rect.height);
            }
            else
            {
                target.VignetteCentre = _plateGrade.Applied.VignetteCentre;
            }
            _plateGrade.Apply(Grade.Lerp(Grade.None, target, _talk.Value), rect.size);
        }

        StageFigure FocusFigure()
        {
            for (int slot = 0; slot < Staging.Slots; slot++)
                if (_staging.Who(slot) != null && _staging.Lit(slot)) return _figures[slot];
            foreach (var figure in _figures)
                if (figure.Shown) return figure;
            return null;
        }
    }
}
