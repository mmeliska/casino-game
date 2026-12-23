using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Game
{
    /// <summary>
    /// One figure on a scene's stage (<see cref="SceneStage"/>): the pose, standing on the
    /// bottom edge, and its soft shadow behind it, in the room's light. It walks on with a short
    /// fade and rise, crossfades when the expression changes, dims when someone else speaks, and
    /// fades off. Every pose is cut head to feet, so fitting each to the figure's height keeps
    /// the character the same size and place whatever the expression.
    ///
    /// A character who moves (<see cref="LiveFigures"/>, when one's switched on) stands in the
    /// same spot, light and shadow, but moves from pose to pose instead of crossfading.
    /// </summary>
    sealed class StageFigure
    {
        /// <summary>The holder's width, as a share of its height: wide enough for any pose's arms.</summary>
        const float HolderWidth = 2f;

        readonly RectTransform _holder;
        readonly CanvasGroup _group;
        readonly Image _shadowLast, _shadow, _poseLast, _pose;
        readonly RawImage _liveShadow, _live;
        readonly PictureGrade _light, _shade;

        Tween _presence = new Tween(0), _rise = new Tween(0), _scale = new Tween(1);
        Tween _brightness = new Tween(1), _swap = new Tween(1);
        SceneLook _look;
        Vector2 _foot;
        float _height;
        bool _leaving, _isLive;
        LiveFigure _figure;

        public StageFigure(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup));
            go.transform.SetParent(parent, false);
            _holder = (RectTransform)go.transform;
            _holder.anchorMin = _holder.anchorMax = _holder.pivot = new Vector2(0.5f, 0);
            _group = go.GetComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.interactable = false;

            _shadowLast = Layer("Last Shadow");
            _shadow = Layer("Shadow");
            _poseLast = Layer("Last Pose");
            _pose = Layer("Pose");
            _liveShadow = LiveLayer("Live Shadow");
            _live = LiveLayer("Live");
            _light = new PictureGrade(_pose, _poseLast, _live);
            _shade = new PictureGrade(_shadow, _shadowLast, _liveShadow);
            go.SetActive(false);
        }

        public string Who { get; private set; }
        public string Tag { get; private set; }
        public Sprite Sprite => _pose.sprite;
        public bool Shown => _holder.gameObject.activeSelf;
        public float Height => _height;

        /// <summary>The moving figure standing here, or null while a painted pose is.</summary>
        public LiveFigure Drawn => _isLive ? _figure : null;

        /// <summary>Where the speaker's face is, in the stage's coordinates, for the vignette.</summary>
        public Vector2 Focus => _foot + new Vector2(0, _height * (1 - Framing.FocusDown));

        /// <summary>The moving figure's page is its own shape, whoever it is.</summary>
        float LiveAspect => _figure?.Build.Aspect ?? 1;

        SceneLook.Framing Framing => OrientationLayout.IsLandscape ? _look.Landscape : _look.Portrait;

        /// <summary>The scene's look: the room's light, the shadow and the timings.</summary>
        public void Restyle(SceneLook look)
        {
            _look = look;
            _shadow.color = _shadowLast.color = _liveShadow.color = new Color(0, 0, 0, look.ShadowOpacity);
            foreach (var shadow in new[] { _shadow, _shadowLast })
            {
                Stretch(shadow.rectTransform);
                shadow.rectTransform.offsetMin = shadow.rectTransform.offsetMax = look.ShadowOffset;
            }
            ApplyGrades();
        }

        /// <summary>
        /// Stands the figure with its feet at <paramref name="foot"/> (the stage's coordinates,
        /// usually below the bottom edge) and its head <paramref name="height"/> above them.
        /// </summary>
        public void Place(Vector2 foot, float height)
        {
            _foot = foot;
            _height = height;
            _holder.sizeDelta = new Vector2(height * HolderWidth, height);
            _live.rectTransform.sizeDelta = _liveShadow.rectTransform.sizeDelta = new Vector2(height * LiveAspect, height);
            _liveShadow.rectTransform.anchoredPosition = _look.ShadowOffset;
            Pose();
            ApplyGrades();
        }

        /// <summary>A new character walks on, lit or not: a short fade, a small rise and a settle in scale.</summary>
        public void Enter(string who, string tag, Sprite sprite, bool lit, bool reducedMotion)
        {
            var timing = _look.Timing;
            Who = who;
            Tag = tag;
            _leaving = false;
            Show(_pose, sprite);
            _poseLast.enabled = _shadowLast.enabled = false;
            _shadow.sprite = sprite;
            _shadow.enabled = sprite != null;
            ShowLive(LiveFigures.StyleFor(who), reducedMotion);
            _swap.Set(1);
            _brightness.Set(lit ? _look.SpeakerBrightness : _look.ListenerBrightness);
            _presence.Set(0);
            _presence.To(1, timing.Entrance);
            _rise.Set(reducedMotion ? 0 : -timing.EntranceRise);
            _rise.To(0, timing.Entrance);
            _scale.Set(reducedMotion ? 1 : timing.EntranceScale);
            _scale.To(1, timing.Entrance);
            _holder.gameObject.SetActive(true);
            Pose();
            ApplyGrades();
        }

        /// <summary>The same pose where it stands, in whichever style's switched on now.</summary>
        public void ShowAgain(Sprite sprite, bool reducedMotion)
        {
            Show(_pose, sprite);
            _shadow.sprite = sprite;
            _shadow.enabled = sprite != null;
            _swap.Set(1);
            Crossfade();
            ShowLive(LiveFigures.StyleFor(Who), reducedMotion);
            ApplyGrades();
        }

        /// <summary>The same character, a new expression: the new pose fades in over the old.</summary>
        public void Swap(string tag, Sprite sprite)
        {
            Tag = tag;
            if (_isLive)
            {
                _figure.MoveTo(tag);
                return;
            }
            if (sprite == _pose.sprite) return;
            _poseLast.sprite = _pose.sprite;
            _poseLast.enabled = _pose.enabled;
            _shadowLast.sprite = _shadow.sprite;
            _shadowLast.enabled = _shadow.enabled;
            Show(_pose, sprite);
            _shadow.sprite = sprite;
            _shadow.enabled = sprite != null;
            _swap.Set(0);
            _swap.To(1, _look.Timing.Expression);
            Crossfade();
        }

        /// <summary>Lit as the speaker, or dimmed while someone else talks.</summary>
        public void Light(bool lit) =>
            _brightness.To(lit ? _look.SpeakerBrightness : _look.ListenerBrightness, _look.Timing.Emphasis);

        /// <summary>This line's theirs to say, or with an empty one, somebody else's. Only a moving figure has a mouth to move.</summary>
        public void Say(string line)
        {
            if (_isLive) _figure.Say(line);
        }

        /// <summary>Fades off where it stands.</summary>
        public void Leave()
        {
            Who = Tag = null;
            if (!Shown) return;
            _leaving = true;
            _presence.To(0, _look.Timing.Exit);
        }

        /// <summary>Off at once, with nothing left fading: a scene starting or cleared away.</summary>
        public void Remove()
        {
            Who = Tag = null;
            _leaving = false;
            _presence.Set(0);
            _swap.Set(1);
            _holder.gameObject.SetActive(false);
        }

        /// <summary>Runs the figure's fades and moves on; true while anything is still moving.</summary>
        public bool Step(float seconds)
        {
            bool moved = false;
            if (_isLive && Shown) _figure.Step(seconds);
            if (_presence.Step(seconds) | _rise.Step(seconds) | _scale.Step(seconds))
            {
                Pose();
                moved = true;
            }
            if (_leaving && !_presence.Moving)
            {
                _leaving = false;
                _holder.gameObject.SetActive(false);
            }
            if (_swap.Step(seconds))
            {
                Crossfade();
                moved = true;
            }
            if (_brightness.Step(seconds))
            {
                ApplyGrades();
                moved = true;
            }
            return moved;
        }

        public void Destroy()
        {
            _light.Destroy();
            _shade.Destroy();
            _figure?.Dispose();
        }

        Image Layer(string name)
        {
            var image = MakeImage(_holder, name, Color.white);
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.enabled = false;
            Stretch(image.rectTransform);
            return image;
        }

        RawImage LiveLayer(string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(_holder, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            var image = go.GetComponent<RawImage>();
            image.raycastTarget = false;
            image.enabled = false;
            return image;
        }

        /// <summary>Puts the moving figure up in place of the painted pose, or takes it away.</summary>
        void ShowLive(FigureStyle style, bool still)
        {
            bool on = _isLive = style != FigureStyle.Painted;
            if (on)
            {
                var build = FigureBuild.For(Who);
                if (_figure == null || _figure.Style != style || _figure.Build != build)
                {
                    _figure?.Dispose();
                    _figure = new LiveFigure(build, style);
                }
                _figure.Enter(Tag, still);
                _live.texture = _liveShadow.texture = _figure.Texture;
                _live.rectTransform.sizeDelta = _liveShadow.rectTransform.sizeDelta = new Vector2(_height * LiveAspect, _height);
                _pose.enabled = _shadow.enabled = false;
            }
            _live.enabled = _liveShadow.enabled = on;
        }

        static void Show(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.enabled = sprite != null;
            image.color = Color.white;
        }

        void Pose()
        {
            _group.alpha = _presence.Value;
            _holder.anchoredPosition = _foot + new Vector2(0, _rise.Value);
            _holder.localScale = new Vector3(_scale.Value, _scale.Value, 1);
        }

        /// <summary>The new pose comes in over the old; the old goes once the new is mostly there, so the figure never thins.</summary>
        void Crossfade()
        {
            float t = _swap.Value;
            _pose.color = new Color(1, 1, 1, t);
            _poseLast.color = new Color(1, 1, 1, 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.5f, 1, t)));
            _shadow.color = new Color(0, 0, 0, _look.ShadowOpacity * t);
            _shadowLast.color = new Color(0, 0, 0, _look.ShadowOpacity * (1 - t));
            if (t >= 1) _poseLast.enabled = _shadowLast.enabled = false;
        }

        void ApplyGrades()
        {
            var sprite = _pose.sprite;
            if (sprite == null && !_isLive || _height <= 0) return;
            var shown = new Vector2(_height * (_isLive ? LiveAspect : sprite.rect.width / sprite.rect.height), _height);
            var light = Grade.None;
            light.Brightness = _brightness.Value;
            light.Light = _look.Light;
            light.LightStrength = _look.LightStrength;
            _light.Apply(light, shown);
            var shade = Grade.None;
            shade.Blur = _look.ShadowBlur;
            _shade.Apply(shade, shown);
        }
    }
}
