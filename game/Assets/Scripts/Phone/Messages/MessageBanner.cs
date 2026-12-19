using System;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Phone.PageParts;
using static Starflare.Ui.UiKit;

namespace Starflare.Phone
{
    /// <summary>
    /// A text coming in (Mike, 2026-12-18): for a few seconds, under the top bar of a place's
    /// screen, who it's from and how it starts. A tap opens it. It belongs to the place's screen,
    /// so it goes when that does, and the count on the phone button stays.
    /// </summary>
    public sealed class MessageBanner : MonoBehaviour
    {
        /// <summary>How long it stays (starting value, to tune).</summary>
        public const float Seconds = 6;

        const float Height = 168, Top = 168, Margin = 36, FadeSeconds = 0.25f, Face = 120;
        /// <summary>Room for the eye, which sits under the phone button in portrait.</summary>
        const float EyeRoom = Margin + IconButtonSize + 20;
        const float MaxStep = 1f / 10f;

        RectTransform _panel, _row;
        Reveal _reveal;
        Action _open;
        float _left;

        public bool Showing => _panel.gameObject.activeSelf;

        /// <summary>The banner itself, for tests.</summary>
        public Button Button { get; private set; }

        /// <param name="screen">The place screen's safe area; the banner draws over what's in it.</param>
        /// <param name="canvas">Its canvas, to move with as the screen turns.</param>
        public void Init(RectTransform screen, Canvas canvas)
        {
            var panel = MakePanel(screen, "Message Banner", new Color(PhoneFrame.Navy.r, PhoneFrame.Navy.g, PhoneFrame.Navy.b, 0.97f));
            _panel = panel.rectTransform;
            Button = MakeChoiceGlass(panel, () =>
            {
                var open = _open;
                Hide();
                open?.Invoke();
            });
            _reveal = panel.gameObject.AddComponent<Reveal>();
            _row = MakeRow(_panel, "Row");
            Stretch(_row);
            var group = _row.GetComponent<HorizontalLayoutGroup>();
            group.padding = new RectOffset(28, 24, 20, 20);
            group.spacing = 24;
            group.childForceExpandWidth = false;
            group.childAlignment = TextAnchor.MiddleLeft;
            OnTurn(canvas, landscape => Pin(_panel, Vector2.up, landscape ? new Vector2(0.5f, 1) : Vector2.one,
                new Vector2(Margin, -Top - Height), new Vector2(landscape ? -Margin : -EyeRoom, -Top)));
            Hide();
        }

        public void Show(string name, Sprite face, string text, Action open)
        {
            _open = open;
            for (int i = _row.childCount - 1; i >= 0; i--)
            {
                var old = _row.GetChild(i);
                old.SetParent(null, false);
                Destroy(old.gameObject);
            }
            FaceTile.Build(_row, name, face, Face);
            var words = Column(_row);
            PageText(words, name, SmallSize, Teal, FontStyles.Bold);
            var line = PageText(words, text, BodySize, Paper);
            NoWrap(line);
            line.overflowMode = TextOverflowModes.Ellipsis;
            _left = Seconds;
            _panel.SetAsLastSibling();
            _panel.gameObject.SetActive(true);
            _reveal.Play(FadeSeconds);
        }

        public void Hide() => _panel.gameObject.SetActive(false);

        void Update()
        {
            // Only while it can be seen: the place's screen may be away for a scene.
            if (!_panel.gameObject.activeInHierarchy) return;
            _left -= Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            if (_left <= 0) Hide();
        }
    }
}
