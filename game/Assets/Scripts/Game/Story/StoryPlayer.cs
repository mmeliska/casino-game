using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Ink.Runtime;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Game
{
    /// <summary>
    /// Plays an Ink scene as panels (writing.md's panel kit): a plate, a portrait pose, an
    /// insert, or one line on black, with one line of text per panel. Tap to advance; choices
    /// are buttons. It knows nothing about money or games: whoever owns the state binds the
    /// story's external functions and sets its variables.
    ///
    /// Tags: "# plate: tag", "# pose: tag" (or "none"), "# with: tag" (or "none"), "# insert: tag"
    /// (this line only), "# black" (this line on black), "# point: control". Lines read "NAME: text"
    /// for dialogue, plain for narration.
    ///
    /// The figures, and the way the plate steps back behind them, are the <see cref="SceneStage"/>'s:
    /// "# pose:" names who's speaking and "# with:" who stands beside them in a two-shot. In
    /// landscape the speaker stands at the side of the screen (the left, unless the place's look
    /// puts them on the right) and the dialogue takes the rest, level with their chest; in portrait the speaker stands above the dialogue, which may cover their legs.
    ///
    /// A scene can also play over a game (<see cref="PlayOver"/>), so a teacher talks while you
    /// see the table: no backdrop or plate, and along the bottom, the full width of the screen,
    /// a square with the speaker's face cropped from their pose and the line beside it (Mike,
    /// 2026-11-21). A line tagged
    /// "# point: stand" is an instruction: once it's read, the speaker and text step aside, that
    /// control glows and is the only one that works, and a Help button repeats what was said
    /// since the last instruction. Using the control carries the scene on.
    ///
    /// A new plate crossfades from the last and a line on black fades in. A scene played on its
    /// own leaves its last panel up when it ends, so the city can dip to black over it
    /// (<see cref="Clear"/>); over a game it steps straight out of the way.
    /// </summary>
    public sealed class StoryPlayer : MonoBehaviour
    {
        const float CharsPerSecond = 70f;
        const float PlateFadeSeconds = 0.3f;
        const float BlackFadeSeconds = 0.25f;
        static readonly Color OverShade = new Color(0f, 0f, 0f, 0.3f);

        // Over a game: the speaker's face square (cut from their pose by FaceSquare).
        const float FaceSide = 300f;
        const float FaceInset = 10f;
        const float FaceGap = 16f;

        // The dialogue column in landscape: its bottom and top edges inside the safe area, under the top bar.
        const float ColumnBottom = 32f;
        const float ColumnTop = 170f;
        /// <summary>The choices' inset from the column's sides.</summary>
        const int ChoicesInset = 28;
        /// <summary>The Ink tag on a menu's way out: <c>+ [Get up from the stool. #back]</c>.</summary>
        public const string BackTag = "back";
        /// <summary>
        /// The Ink tag on a box to tick: <c>+ [Mondays #tick: on]</c>, or <see cref="TickOff"/>, or
        /// <see cref="TickFull"/> when you can't have any more. The story comes back to the same choices after each.
        /// </summary>
        public const string TickTag = "tick:";
        public const string TickOn = "on", TickOff = "off", TickFull = "full";

        static readonly Regex SpeakerLine = new Regex(@"^([A-Z][A-Z .'\-]*):\s*(.*)$");

        Story _story;
        Func<string, string> _plateFor;
        RoomVisit _visit;
        Action _onDone;

        GameObject _root;
        RectTransform _insertArea;
        GameObject _insertEdges, _insertBottomEdge;
        AspectRatioFitter _insertFit;
        Image _backdrop, _plate, _lastPlate, _boxImage, _insert, _insertPicture, _black, _rule, _glow, _faceFrame, _face;
        Button _help;
        CoverFit _plateFit;
        TMP_Text _speaker, _line, _blackLine, _more;
        RectTransform _bottom, _choices, _box;
        LayoutElement _boxLayout;
        Reveal _blackReveal, _panelReveal;
        SceneStage _stage;
        RectTransform _stageArea;

        // The pose of whoever's speaking: the figure on stage, or over a game the face beside the line.
        Sprite _speakerPose;

        string _fullLine = "";
        float _shown;
        float _plateFade = 1f;
        bool _playing, _waitingOnChoice;
        BackButton _back;
        /// <summary>The back button, while a menu with a way out is up; for tests.</summary>
        public BackButton Back => _back;
        readonly List<(string, UnityAction)> _choiceList = new List<(string, UnityAction)>();
        readonly List<CheckItem> _checks = new List<CheckItem>();
        Vector2 _columnSize;

        // Playing over a game: what's coached, the control the line just read points at, the
        // control being waited on, and the lines since the last instruction, for Help.
        ICoachable _game;
        string _pointAt, _waitingFor;
        readonly List<(string text, bool black, Sprite pose)> _step = new List<(string, bool, Sprite)>();
        int _replay = -1;

        public bool IsPlaying => _playing;

        /// <summary>
        /// A line has come up for the first time (not a Help replay): the label over it ("KASIA",
        /// empty for narration) and its text, for the conversation history.
        /// </summary>
        public event Action<string, string> LineShown;

        /// <summary>A choice was taken, by the label it showed.</summary>
        public event Action<string> ChoiceTaken;

        /// <summary>Someone came on stage (true) or the stage emptied (false), in a scene played on its own.</summary>
        public event Action<bool> ConversationChanged
        {
            add => _stage.ConversationChanged += value;
            remove => _stage.ConversationChanged -= value;
        }

        /// <summary>The look of the scene showing now (<see cref="SceneLooks"/>).</summary>
        public SceneLook Look => _stage.Look;

        /// <summary>The stage the figures stand on, for tests.</summary>
        public SceneStage Stage => _stage;

        /// <summary>
        /// <paramref name="plateFor"/> turns a "# plate:" tag into the plate to show (a bare view
        /// becomes its plate for the time of day); without it, tags are plates as written.
        /// <paramref name="visit"/> is who's in behind the scene.
        /// </summary>
        public void Init(Story story, Func<string, string> plateFor = null, RoomVisit visit = null)
        {
            _visit = visit;
            _story = story;
            _plateFor = plateFor ?? (tag => tag);
            Build();
            _root.SetActive(false);
        }

        /// <summary>
        /// Plays one knot from the top and calls back when it ends. <paramref name="plate"/> is the
        /// picture it opens on, for a scene that names none because it could happen anywhere.
        /// </summary>
        public void Play(string knot, Action onDone, string plate = null) => Begin(knot, null, onDone, plate);

        /// <summary>Plays one knot over a game, which stays in view and is coached by "# point:" lines.</summary>
        public void PlayOver(string knot, ICoachable game, Action onDone) =>
            Begin(knot, game ?? throw new ArgumentNullException(nameof(game)), onDone);

        /// <summary>Takes down the last panel of a scene that's ended, once the screen is dark.</summary>
        public void Clear()
        {
            if (_playing) return;
            _stage.Clear();
            _root.SetActive(false);
        }

        void Begin(string knot, ICoachable game, Action onDone, string plate = null)
        {
            // Getting up ends a lesson as the next scene starts, whichever comes first.
            if (_game != null) WalkOut();
            _game = game;
            _pointAt = _waitingFor = null;
            _step.Clear();
            _replay = -1;
            _backdrop.color = game != null ? OverShade : Color.black;
            if (game != null)
            {
                game.Lock("");
                game.ActionTaken += OnAction;
            }
            Rearrange(OrientationLayout.IsLandscape);
            SetTalking(true);
            _onDone = onDone;
            _story.ChoosePathString(knot);
            _root.SetActive(true);
            _playing = true;
            _plate.enabled = false;
            _lastPlate.enabled = false;
            _plateFade = 1f;
            _speakerPose = null;
            _stage.Begin(ReducedMotion.Asked());
            _speaker.text = _fullLine = _line.text = "";
            _box.gameObject.SetActive(false);
            _faceFrame.gameObject.SetActive(false);
            _choices.gameObject.SetActive(false);
            if (plate != null) ShowPlate(plate);
            Advance();
        }

        void Update()
        {
            if (_plateFade < 1f)
            {
                _plateFade = Mathf.Min(1f, _plateFade + Time.deltaTime / PlateFadeSeconds);
                _lastPlate.color = new Color(1, 1, 1, 1 - Mathf.SmoothStep(0, 1, _plateFade));
                if (_plateFade >= 1f) _lastPlate.enabled = false;
            }
            if (!_playing) return;

            // A turn rearranges before the canvas has resized; fit the box again once it has.
            if (_bottom.rect.size != _columnSize)
            {
                _columnSize = _bottom.rect.size;
                FitBox();
            }

            if (_shown < _fullLine.Length)
            {
                _shown = Mathf.Min(_fullLine.Length, _shown + CharsPerSecond * Time.deltaTime);
                SetVisibleText(_fullLine.Substring(0, (int)_shown));
            }
            // A quiet pulse, not a blink; still for anyone who's asked for less motion.
            _more.enabled = !_waitingOnChoice && _shown >= _fullLine.Length;
            if (_more.enabled) _more.alpha = _stage.ReducedMotion ? 0.7f : 0.5f + 0.3f * Mathf.Sin(Time.time * 3f);
            if (_glow.gameObject.activeSelf)
                _glow.color = new Color(Gold.r, Gold.g, Gold.b, 0.55f + 0.45f * Mathf.Sin(Time.time * 5f));
        }

        void OnTap()
        {
            if (!_playing || _waitingOnChoice || _waitingFor != null && _replay < 0) return;
            if (_shown < _fullLine.Length)
            {
                _shown = _fullLine.Length;
                SetVisibleText(_fullLine);
                return;
            }
            if (_replay >= 0)
            {
                if (++_replay < _step.Count) ShowStepLine(_replay);
                else WaitFor(_waitingFor);
                return;
            }
            Advance();
        }

        void Advance()
        {
            _insert.gameObject.SetActive(false);
            _black.gameObject.SetActive(false);

            // The line just read was an instruction: step aside and wait for that control.
            if (_pointAt != null)
            {
                string id = _pointAt;
                _pointAt = null;
                WaitFor(id);
                return;
            }

            while (_story.canContinue)
            {
                string text = _story.Continue().Trim();
                bool black = ApplyTags();
                if (text.Length == 0) continue;
                ShowLine(text, black);
                _step.Add((text, black, _speakerPose));
                var (speaker, said) = SplitSpeaker(text);
                LineShown?.Invoke(speaker, said);
                return;
            }

            if (_story.currentChoices.Count > 0)
            {
                ShowChoices();
                return;
            }

            _playing = false;
            _more.enabled = false;
            if (_game != null)
            {
                _game.ActionTaken -= OnAction;
                _game.Lock(null);
                _game = null;
                _root.SetActive(false);
            }
            var done = _onDone;
            _onDone = null;
            done?.Invoke();
        }

        /// <summary>Applies this line's tags; true if the line goes on a black panel.</summary>
        bool ApplyTags()
        {
            bool black = false;
            foreach (string tag in _story.currentTags)
            {
                int colon = tag.IndexOf(':');
                string kind = (colon < 0 ? tag : tag.Substring(0, colon)).Trim().ToLowerInvariant();
                string value = colon < 0 ? "" : tag.Substring(colon + 1).Trim();

                switch (kind)
                {
                    case "plate":
                        if (_game != null) break; // over a game, the game is the background
                        ShowPlate(_plateFor(value));
                        break;
                    case "pose":
                        _speakerPose = value == "none" ? null : Art.Pose(value);
                        if (_game == null) _stage.Speak(value == "none" ? null : value);
                        break;
                    case "with":
                        if (_game == null) _stage.Beside(value == "none" ? null : value);
                        break;
                    case "insert":
                        var insert = Art.Insert(value);
                        _insertPicture.sprite = insert;
                        if (insert != null) _insertFit.aspectRatio = insert.rect.width / insert.rect.height;
                        _insert.gameObject.SetActive(insert != null);
                        break;
                    case "black":
                        black = true;
                        break;
                    case "point":
                        _pointAt = value;
                        break;
                }
            }
            return black;
        }

        /// <summary>Puts up a plate with no one in it, fading from the last.</summary>
        void ShowPlate(string tag)
        {
            var plate = Art.Plate(tag);
            if (_plate.enabled && plate != _plate.sprite) HoldLastPlate();
            _plateFit.Show(_plate, plate, Art.Focus(tag));
            _speakerPose = null;
            _stage.SetPlate(tag);
            Rearrange(OrientationLayout.IsLandscape);
        }

        /// <summary>Lays the plate that's showing over the new one, to fade out.</summary>
        void HoldLastPlate()
        {
            RectTransform from = _plate.rectTransform, to = _lastPlate.rectTransform;
            to.anchorMin = from.anchorMin;
            to.anchorMax = from.anchorMax;
            to.pivot = from.pivot;
            to.sizeDelta = from.sizeDelta;
            to.anchoredPosition = from.anchoredPosition;
            _lastPlate.sprite = _plate.sprite;
            _lastPlate.color = Color.white;
            _lastPlate.enabled = true;
            _plateFade = 0f;
        }

        void ShowLine(string text, bool black)
        {
            _waitingOnChoice = false;
            ClearChildren(_choices);
            _back?.Hide();
            _choices.gameObject.SetActive(false);

            string speaker;
            (speaker, text) = SplitSpeaker(text);

            if (black && !_black.gameObject.activeSelf) _blackReveal.Play(BlackFadeSeconds);
            _black.gameObject.SetActive(black);
            _speaker.text = speaker;
            _stage.Say(Cast.SpeakerId(speaker), text);
            _line.fontStyle = speaker.Length == 0 ? FontStyles.Italic : FontStyles.Normal;
            _fullLine = text;
            _shown = 0;
            SetVisibleText("");
            FitBox();
        }

        /// <summary>"KASIA: You're late." is Kasia's line; a line with no label is narration, with an empty speaker.</summary>
        static (string speaker, string text) SplitSpeaker(string line)
        {
            var match = SpeakerLine.Match(line);
            return match.Success ? (match.Groups[1].Value, match.Groups[2].Value) : ("", line);
        }

        /// <summary>
        /// Sizes the dialogue box to the whole line before it types out, so it doesn't grow as
        /// it goes. Narration has no name, so its box drops the name and rule.
        /// </summary>
        void FitBox()
        {
            bool showing = _fullLine.Length > 0;
            bool speaking = _speaker.text.Length > 0;
            ShowFace(showing && speaking);
            bool face = _faceFrame.gameObject.activeSelf;
            _speaker.enabled = _rule.enabled = speaking;
            float top = speaking ? 112 : 40;
            _line.rectTransform.offsetMax = new Vector2(-48, -top);

            var padding = _bottom.GetComponent<VerticalLayoutGroup>().padding;
            float width = _bottom.rect.width - padding.horizontal - 96 - (face ? FaceSide + FaceGap : 0);
            float height = _line.GetPreferredValues(_fullLine, width, 0).y;
            _boxLayout.preferredHeight = Mathf.Max(top + height + 44, face ? FaceSide : 0);
            _boxImage.color = new Color(Panel.r, Panel.g, Panel.b, _stage.Look.PanelOpacity);
            if (showing && !_box.gameObject.activeSelf) _panelReveal.Play(_stage.Look.Timing.Panel);
            _box.gameObject.SetActive(showing);
            if (_waitingOnChoice) LayChoices();
            else PlaceColumn();
        }

        /// <summary>
        /// In landscape the box's top sits level with the speaker's chest (the look's PanelTop)
        /// and the choices hang under it; when the text and choices need more room than that
        /// leaves, the whole column rises, as far as the top bar. Portrait, and over a game, they
        /// stack up from the bottom.
        /// </summary>
        void PlaceColumn()
        {
            var group = _bottom.GetComponent<VerticalLayoutGroup>();
            var framing = OrientationLayout.IsLandscape ? _stage.Look.Landscape : _stage.Look.Portrait;
            int top = 0;
            if (_game != null && _game.TalkArea != null)
            {
                // The game asked for its teacher up top: the column hangs from its talk area.
                PlaceOverTalkArea(_game.TalkArea);
                group.childAlignment = TextAnchor.UpperCenter;
            }
            else if (_game != null || framing.PanelTop <= 0)
            {
                group.childAlignment = TextAnchor.LowerCenter;
            }
            else
            {
                float content = _box.gameObject.activeSelf ? _boxLayout.preferredHeight : 0;
                if (_choices.gameObject.activeSelf)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_choices);
                    content += group.spacing + LayoutUtility.GetPreferredHeight(_choices);
                }
                float safeHeight = ((RectTransform)_bottom.parent).rect.height;
                float room = _bottom.rect.height;
                float wanted = safeHeight - ColumnTop - framing.PanelTop * safeHeight;
                top = Mathf.RoundToInt(Mathf.Clamp(room - content, 0, Mathf.Max(0, wanted)));
                group.childAlignment = TextAnchor.UpperCenter;
            }
            if (group.padding.top == top) return;
            group.padding.top = top;
            LayoutRebuilder.MarkLayoutForRebuild(_bottom);
        }

        /// <summary>
        /// Over a game, the speaker's face beside the line: the top of their pose, scaled so its
        /// head and shoulders fill the square. Narration, or a line with no pose, has none, even
        /// while the last pose is still up.
        /// </summary>
        void ShowFace(bool showing)
        {
            var sprite = _speakerPose;
            bool show = showing && _game != null && sprite != null;
            _faceFrame.gameObject.SetActive(show);
            if (!show) return;
            FaceSquare.Fit(_face, sprite, FaceSide - 2 * FaceInset);
        }

        void SetVisibleText(string text)
        {
            if (_black.gameObject.activeSelf) _blackLine.text = text;
            else _line.text = text;
        }

        /// <summary>
        /// The speaker and text step aside; the control glows and is the only one that works,
        /// with Help to hear it again. A control the game doesn't have is skipped, with a warning.
        /// </summary>
        void WaitFor(string id)
        {
            var control = _game?.Control(id);
            if (control == null)
            {
                Debug.LogWarning($"\"# point: {id}\" names no control here; carrying on.");
                _step.Clear();
                Advance();
                return;
            }
            _waitingFor = id;
            _replay = -1;
            SetTalking(false);
            _glow.transform.SetParent(control, false);
            Stretch(_glow.rectTransform);
            _glow.rectTransform.offsetMin = new Vector2(-14, -14);
            _glow.rectTransform.offsetMax = new Vector2(14, 14);
            _glow.gameObject.SetActive(true);
            _help.gameObject.SetActive(true);
            _game.Lock(id);
        }

        void OnAction(string id)
        {
            if (id == Coaching.Leave)
            {
                WalkOut();
                return;
            }
            if (id != _waitingFor) return;
            _waitingFor = null;
            _replay = -1;
            HideGlow();
            _help.gameObject.SetActive(false);
            _game.Lock("");
            _step.Clear();
            SetTalking(true);
            Advance();
        }

        /// <summary>
        /// You got up mid-lesson: the teacher stops where they were and steps out of the way, and
        /// the scene never finishes (the venue's break point takes over).
        /// </summary>
        void WalkOut()
        {
            _game.ActionTaken -= OnAction;
            _game.Lock(null);
            _game = null;
            _playing = _waitingOnChoice = false;
            _pointAt = _waitingFor = null;
            _onDone = null;
            _more.enabled = false;
            HideGlow();
            _help.gameObject.SetActive(false);
            ClearChildren(_choices);
            _back?.Hide();
            _choices.gameObject.SetActive(false);
            _root.SetActive(false);
        }

        /// <summary>Help: the speaker comes back and says again what she said since the last instruction.</summary>
        void Repeat()
        {
            if (_waitingFor == null || _step.Count == 0) return;
            _game.Lock("");
            HideGlow();
            _help.gameObject.SetActive(false);
            SetTalking(true);
            _replay = 0;
            ShowStepLine(0);
        }

        void ShowStepLine(int index)
        {
            var (text, black, pose) = _step[index];
            _speakerPose = pose;
            ShowLine(text, black);
        }

        void HideGlow()
        {
            _glow.gameObject.SetActive(false);
            _glow.transform.SetParent(_root.transform, false);
        }

        /// <summary>The backdrop (which takes the taps), speaker and text, on or out of the way.</summary>
        void SetTalking(bool on)
        {
            _backdrop.enabled = on;
            _stageArea.gameObject.SetActive(on && _game == null);
            _bottom.gameObject.SetActive(on);
            if (!on)
            {
                _insert.gameObject.SetActive(false);
                _back?.Hide();
            }
        }

        void ShowChoices()
        {
            _waitingOnChoice = true;
            _choiceList.Clear();
            _checks.Clear();
            foreach (var choice in _story.currentChoices)
            {
                int index = choice.index;
                // A choice tagged "back" in the Ink is the menu's way out: the back button (Mike, 2026-12-15).
                string label = choice.text.Trim();
                string box = choice.tags?.Find(t => t.StartsWith(TickTag, StringComparison.Ordinal));
                if (box != null)
                {
                    box = box.Substring(TickTag.Length).Trim();
                    _checks.Add(new CheckItem(label, box == TickOn, box != TickFull, () => Take(index)));
                    continue;
                }
                if (choice.tags != null && choice.tags.Contains(BackTag)) label = WayOut(label);
                _choiceList.Add((label, () => Choose(index, label)));
            }
            LayChoices();
        }

        /// <summary>
        /// The choices in the room the column has under the box, scrolling when they don't all
        /// fit, so the box is never squashed (<see cref="ChoiceList"/>). Boxes to tick stand over
        /// them (<see cref="Checklist"/>).
        /// </summary>
        void LayChoices()
        {
            ClearChildren(_choices);
            _choices.gameObject.SetActive(true);
            var group = _bottom.GetComponent<VerticalLayoutGroup>();
            float box = _box.gameObject.activeSelf ? _boxLayout.preferredHeight + group.spacing : 0;
            float room = _bottom.rect.height - group.padding.bottom - box;
            float spacing = _choices.GetComponent<VerticalLayoutGroup>().spacing;
            if (_checks.Count > 0)
            {
                float under = ChoiceList.Height(_choiceList.Count, spacing) + spacing;
                int columns = OrientationLayout.IsLandscape ? Checklist.LandscapeColumns : 1;
                room -= Checklist.Show(_choices, _checks, columns, room - under) + spacing;
            }
            ChoiceList.Show(_choices, _choiceList, room, spacing, _back, ChoicesInset);
            PlaceColumn();
        }

        void Choose(int index, string label)
        {
            ChoiceTaken?.Invoke(Unmarked(label));
            Take(index);
        }

        /// <summary>Takes a choice without writing it down: a box ticked isn't something you said.</summary>
        void Take(int index)
        {
            _waitingOnChoice = false;
            ClearChildren(_choices);
            _back.Hide();
            _choices.gameObject.SetActive(false);
            _story.ChooseChoiceIndex(index);
            Advance();
        }

        // ---- UI construction ----

        void Build()
        {
            var canvas = MakeCanvas(transform, "Story Canvas", Coaching.TeacherLayer);
            _root = canvas.gameObject;

            var backdrop = MakeImage(canvas.transform, "Backdrop", Color.black);
            Stretch(backdrop.rectTransform);
            _backdrop = backdrop;
            _plate = MakeImage(backdrop.transform, "Plate", Color.white);
            _plateFit = _plate.gameObject.AddComponent<CoverFit>();
            _plate.raycastTarget = false;
            _lastPlate = MakeImage(backdrop.transform, "Last Plate", Color.white);
            _lastPlate.raycastTarget = false;
            _lastPlate.enabled = false;

            // Tapping anywhere that isn't a choice advances.
            var tap = backdrop.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.onClick.AddListener(OnTap);

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)safe.transform);

            // The figures stand behind the close-up and the dialogue, in front of the plate.
            var stageGo = new GameObject("Stage", typeof(RectTransform));
            stageGo.transform.SetParent(safe.transform, false);
            _stageArea = (RectTransform)stageGo.transform;
            Stretch(_stageArea);
            _stage = gameObject.AddComponent<SceneStage>();
            _stage.Init(_stageArea, _visit, _plate, _lastPlate);

            BuildInsert(safe.transform);

            // The dialogue box with the choices under it, stacked up from the bottom. The
            // choices sit a little narrower than the box.
            var bottomGo = new GameObject("Dialogue", typeof(RectTransform));
            bottomGo.transform.SetParent(safe.transform, false);
            _bottom = AddVertical(bottomGo, 24, new RectOffset(0, 0, 0, 0));
            _panelReveal = bottomGo.AddComponent<Reveal>();
            _bottom.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.LowerCenter;
            BuildDialogueBox(_bottom);

            var choicesGo = new GameObject("Choices", typeof(RectTransform));
            choicesGo.transform.SetParent(_bottom, false);
            _choices = AddVertical(choicesGo, 20, new RectOffset(ChoicesInset, ChoicesInset, 0, 0));
            _back = new BackButton(safe.transform);

            _black = MakeImage(canvas.transform, "Black Panel", Color.black);
            Stretch(_black.rectTransform);
            _black.raycastTarget = false;
            _blackLine = MakeText(_black.transform, "", 56, TextAnchor.MiddleCenter, 0);
            Stretch(_blackLine.rectTransform);
            _blackLine.rectTransform.offsetMin = new Vector2(100, 0);
            _blackLine.rectTransform.offsetMax = new Vector2(-100, 0);
            _blackReveal = _black.gameObject.AddComponent<Reveal>();
            _black.gameObject.SetActive(false);

            _help = MakeButton(safe.transform, "Help", Repeat);
            var help = (RectTransform)_help.transform;
            help.anchorMin = help.anchorMax = help.pivot = Vector2.one;
            help.sizeDelta = new Vector2(220, 110);
            help.anchoredPosition = new Vector2(-36, -36);
            _help.gameObject.SetActive(false);

            _glow = MakeImage(canvas.transform, "Glow", Gold);
            _glow.sprite = RoundedFrame;
            _glow.type = Image.Type.Sliced;
            _glow.raycastTarget = false;
            _glow.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            _glow.gameObject.SetActive(false);

            OnTurn(canvas, Rearrange);
        }

        /// <summary>How far down from the talk area's top edge the column may reach.</summary>
        const float TalkDrop = 760;

        /// <summary>
        /// Over a game that names a talk area: the column across the area's width, hanging from its
        /// top edge, so the line box sits where the game wants it and its controls stay clear.
        /// </summary>
        void PlaceOverTalkArea(RectTransform area)
        {
            var parent = (RectTransform)_bottom.parent;
            var corners = new Vector3[4];
            area.GetWorldCorners(corners);
            Vector2 min = parent.InverseTransformPoint(corners[0]), max = parent.InverseTransformPoint(corners[2]);
            var r = parent.rect;
            Pin(_bottom, Vector2.zero, Vector2.zero, new Vector2(min.x - r.xMin, max.y - TalkDrop - r.yMin), new Vector2(max.x - r.xMin, max.y - r.yMin));
        }

        /// <summary>
        /// Portrait stacks the pose over the dialogue box, with the choices under the box. Landscape
        /// stands the pose (and any insert) on the left and puts the box and choices on the right,
        /// under the top bar (Hud). Over a game, the face square and the box run the full width
        /// along the bottom, so the table above stays in view.
        /// </summary>
        void Rearrange(bool landscape)
        {
            foreach (Transform edge in _insertEdges.transform)
                edge.gameObject.SetActive(landscape || edge.gameObject == _insertBottomEdge);
            if (_game != null)
            {
                if (landscape)
                {
                    var middle = new Vector2(0.3f, 0.55f);
                    Pin(_insertArea, middle, middle, new Vector2(-440, -300), new Vector2(440, 300));
                    Pin(_bottom, Vector2.zero, Vector2.right, new Vector2(0, 32), new Vector2(0, 640));
                }
                else
                {
                    var top = new Vector2(0.5f, 1);
                    Pin(_insertArea, Vector2.zero, Vector2.one, new Vector2(48, 520), new Vector2(-48, -240));
                    Pin(_bottom, Vector2.zero, Vector2.right, new Vector2(0, 40), new Vector2(0, 1100));
                }
                FitBox();
                return;
            }
            // The figures stand where the scene's look puts them (SceneStage); the column goes
            // beside the speaker in landscape and under them in portrait.
            var framing = landscape ? _stage.Look.Landscape : _stage.Look.Portrait;
            if (landscape)
            {
                // A close-up goes over the figures' half, the dialogue across the rest.
                if (framing.OnRight)
                {
                    Pin(_insertArea, new Vector2(0.5f, 0), Vector2.one, new Vector2(24, 48), new Vector2(-48, -190));
                    Pin(_bottom, new Vector2(1 - framing.PanelRight, 0), new Vector2(1 - framing.PanelLeft, 1),
                        new Vector2(0, ColumnBottom), new Vector2(0, -ColumnTop));
                }
                else
                {
                    Pin(_insertArea, Vector2.zero, new Vector2(0.5f, 1), new Vector2(48, 48), new Vector2(-24, -190));
                    Pin(_bottom, new Vector2(framing.PanelLeft, 0), new Vector2(framing.PanelRight, 1),
                        new Vector2(0, ColumnBottom), new Vector2(0, -ColumnTop));
                }
            }
            else
            {
                Pin(_insertArea, Vector2.zero, Vector2.one, new Vector2(48, 520), new Vector2(-48, -240));
                Pin(_bottom, new Vector2(framing.PanelLeft, 0), new Vector2(framing.PanelRight, 0),
                    new Vector2(0, 40), new Vector2(0, 1400));
            }
            _stage.Arrange();
            FitBox();
        }

        /// <summary>
        /// A close-up (an insert) as a comic panel laid over the scene: the scene dims behind a
        /// scrim, still there for context, and the picture sits in the clear space above the
        /// dialogue box at its own shape, in a thin ink border. The scrim doesn't take taps, so
        /// tapping anywhere still advances.
        /// </summary>
        void BuildInsert(Transform parent)
        {
            _insert = MakeImage(parent, "Insert Scrim", new Color(0, 0, 0, InsertDim));
            Stretch(_insert.rectTransform);
            // Past the safe area's edges, so the notch and the corners dim too.
            _insert.rectTransform.offsetMin = new Vector2(-ScrimBleed, -ScrimBleed);
            _insert.rectTransform.offsetMax = new Vector2(ScrimBleed, ScrimBleed);
            _insert.raycastTarget = false;

            var area = new GameObject("Insert Area", typeof(RectTransform));
            area.transform.SetParent(_insert.transform, false);
            _insertArea = (RectTransform)area.transform;

            var frame = MakeImage(_insertArea, "Insert Frame", InkBlack);
            frame.raycastTarget = false;
            _insertFit = frame.gameObject.AddComponent<AspectRatioFitter>();
            _insertFit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;

            _insertPicture = MakeImage(frame.transform, "Insert", Color.white);
            _insertPicture.preserveAspect = true;
            _insertPicture.raycastTarget = false;
            Stretch(_insertPicture.rectTransform);
            _insertPicture.rectTransform.offsetMin = new Vector2(InsertBorder, InsertBorder);
            _insertPicture.rectTransform.offsetMax = new Vector2(-InsertBorder, -InsertBorder);
            _insertEdges = BuildInsertEdges(_insertPicture.transform);
            _insert.gameObject.SetActive(false);
        }

        /// <summary>
        /// Black fading a short way into the close-up on every side, so in landscape the picture
        /// sinks into the dark around it rather than ending on a hard edge. Portrait fades only the
        /// bottom, into the dialogue below (Mike, 2026-12-15).
        /// </summary>
        GameObject BuildInsertEdges(Transform picture)
        {
            var edges = new GameObject("Insert Edges", typeof(RectTransform));
            edges.transform.SetParent(picture, false);
            Stretch((RectTransform)edges.transform);
            Edge(edges.transform, "Left", SideFade, new Vector2(0, 0), new Vector2(0, 1), new Vector2(InsertEdge / 2, 0), new Vector2(InsertEdge, 0), Vector2.one);
            Edge(edges.transform, "Right", SideFade, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-InsertEdge / 2, 0), new Vector2(InsertEdge, 0), new Vector2(-1, 1));
            Edge(edges.transform, "Top", Fade, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -InsertEdge / 2), new Vector2(0, InsertEdge), Vector2.one);
            _insertBottomEdge = Edge(edges.transform, "Bottom", Fade, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, InsertEdge / 2), new Vector2(0, InsertEdge), new Vector2(1, -1));
            return edges;
        }

        static GameObject Edge(Transform parent, string name, Sprite fade, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size, Vector2 flip)
        {
            var edge = MakeImage(parent, name + " Edge", Color.black);
            edge.sprite = fade;
            edge.raycastTarget = false;
            var rect = edge.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            rect.localScale = new Vector3(flip.x, flip.y, 1);
            return edge.gameObject;
        }

        /// <summary>How dark the scene goes behind a close-up, and the close-up's ink border.</summary>
        const float InsertDim = 0.9f;
        const float InsertBorder = 8f;
        /// <summary>How far the landscape close-up's black edge fades into the picture.</summary>
        const float InsertEdge = 48f;
        const float ScrimBleed = 400f;

        /// <summary>
        /// A row: the speaker's face square (over a game only) and the dialogue box, which takes
        /// the rest of the width.
        /// </summary>
        void BuildDialogueBox(Transform parent)
        {
            var rowGo = new GameObject("Talk Row", typeof(RectTransform));
            rowGo.transform.SetParent(parent, false);
            var row = rowGo.AddComponent<HorizontalLayoutGroup>();
            row.spacing = FaceGap;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            row.childAlignment = TextAnchor.UpperLeft;

            _faceFrame = MakePanel(rowGo.transform, "Face Frame", Panel);
            _faceFrame.raycastTarget = false;
            var frameLayout = _faceFrame.gameObject.AddComponent<LayoutElement>();
            frameLayout.minWidth = frameLayout.preferredWidth = FaceSide;
            frameLayout.minHeight = frameLayout.preferredHeight = FaceSide;
            frameLayout.flexibleWidth = 0;
            _face = FaceSquare.Build(_faceFrame.transform, FaceInset);
            _faceFrame.gameObject.SetActive(false);

            var box = MakePanel(rowGo.transform, "Dialogue Box", Panel);
            box.raycastTarget = false;
            _boxImage = box;
            _box = box.rectTransform;
            _boxLayout = box.gameObject.AddComponent<LayoutElement>();
            _boxLayout.flexibleWidth = 1;

            _rule = MakeImage(box.transform, "Rule", new Color(Teal.r, Teal.g, Teal.b, 0.6f));
            _rule.raycastTarget = false;
            _rule.rectTransform.anchorMin = new Vector2(0, 1);
            _rule.rectTransform.anchorMax = new Vector2(1, 1);
            _rule.rectTransform.offsetMin = new Vector2(48, -90);
            _rule.rectTransform.offsetMax = new Vector2(-48, -88);

            _speaker = MakeText(box.transform, "", 40, TextAnchor.LowerLeft, 0);
            _speaker.color = Teal;
            _speaker.fontStyle = FontStyles.Bold;
            _speaker.rectTransform.anchorMin = new Vector2(0, 1);
            _speaker.rectTransform.anchorMax = new Vector2(1, 1);
            _speaker.rectTransform.offsetMin = new Vector2(48, -84);
            _speaker.rectTransform.offsetMax = new Vector2(-48, -20);

            // FitBox sets the line's top, below the name or not.
            _line = MakeText(box.transform, "", 52, TextAnchor.UpperLeft, 0);
            Stretch(_line.rectTransform);
            _line.rectTransform.offsetMin = new Vector2(48, 36);
            _line.rectTransform.offsetMax = new Vector2(-48, -112);
            _line.lineSpacing = 10; // a tenth of the size between lines, as the legacy 1.1 did

            _more = MakeText(box.transform, "▼", 28, TextAnchor.LowerRight, 0);
            _more.color = Teal;
            Stretch(_more.rectTransform);
            _more.rectTransform.offsetMin = new Vector2(0, 18);
            _more.rectTransform.offsetMax = new Vector2(-28, 0);
        }
    }
}
