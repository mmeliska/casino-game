using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Phone
{
    /// <summary>
    /// The phone itself, which every app shows on: the shade behind it (a tap there puts the
    /// phone away), the body with its cream edge and its screen, a status bar across the top
    /// (signal and wifi, the day and time, the battery: Mike's home-screen mockup, 2026-12-15),
    /// and under it a bar with the app's name, plus a back button for an app opened from the home
    /// screen. The home screen has no app bar; it lays out its own, close button and all. An app
    /// has no close button: Back goes home, and a tap off the phone puts it away (Mike, 2026-12-18).
    /// Portrait, it stands nearly filling the screen; landscape, it's turned on its side.
    /// </summary>
    public sealed class PhoneFrame
    {
        /// <summary>
        /// The phone's own colours, from Mike's third mockup (2026-12-16): a navy screen, a pale
        /// teal for its lines, cream text and a card-suit red for accents.
        /// </summary>
        public static readonly Color Navy = new Color(0.047f, 0.098f, 0.106f),
            Line = new Color(0.52f, 0.83f, 0.83f), Cream = new Color(0.95f, 0.93f, 0.88f),
            Red = new Color(0.7f, 0.17f, 0.17f);

        public const float StatusHeight = 84;
        public const float BarHeight = 120;

        /// <summary>The frame's canvas; showing it shows the phone.</summary>
        public GameObject Root;

        /// <summary>The phone's whole screen, status bar and all; it clips what's in it.</summary>
        public RectTransform Screen;

        /// <summary>Where the app goes: the screen under the status bar. It's drawn first, under the app bar.</summary>
        public RectTransform App;

        /// <summary>The app bar, or null on the home screen.</summary>
        public RectTransform Bar;

        /// <summary>The app's name in its bar, or null on the home screen.</summary>
        public TMP_Text Title;

        /// <summary>The day and time in the status bar.</summary>
        public TMP_Text Clock;

        /// <summary>The app bar's Back button, or null without one.</summary>
        public GameObject Back;

        /// <summary>The status bar's day and time: "Tue 10:03 PM".</summary>
        public static string ClockLabel(GameClock clock) =>
            $"{clock.Weekday.ToString().Substring(0, 3)} {GameClock.TimeLabelAt(clock.MinuteOfDay)}";

        /// <summary>
        /// Builds a hidden phone under <paramref name="parent"/>. With <paramref name="onBack"/>,
        /// the bar has a Back button on its left. With <paramref name="appBar"/> false (the home
        /// screen) there's no bar or title. <paramref name="onClose"/> is a tap on the shade.
        /// </summary>
        public static PhoneFrame Build(Transform parent, string name, string title, UnityAction onClose, UnityAction onBack = null, bool appBar = true)
        {
            var frame = new PhoneFrame();
            var canvas = MakeCanvas(parent, name, 13);
            frame.Root = canvas.gameObject;

            var shade = MakeImage(canvas.transform, "Shade", new Color(0f, 0f, 0f, 0.7f));
            Stretch(shade.rectTransform);
            shade.gameObject.AddComponent<Button>().onClick.AddListener(onClose);

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)safe.transform);

            var body = MakeImage(safe.transform, "Phone", new Color(0.05f, 0.08f, 0.09f));
            body.sprite = Rounded;
            body.type = Image.Type.Sliced;
            body.pixelsPerUnitMultiplier = 0.4f;
            var bodyEdge = MakeImage(body.transform, "Edge", new Color(Cream.r, Cream.g, Cream.b, 0.85f));
            bodyEdge.sprite = RoundedFrame;
            bodyEdge.type = Image.Type.Sliced;
            bodyEdge.pixelsPerUnitMultiplier = 0.4f;
            bodyEdge.raycastTarget = false;
            Stretch(bodyEdge.rectTransform);

            var screen = MakeImage(body.transform, "Screen", Navy);
            screen.sprite = Rounded;
            screen.type = Image.Type.Sliced;
            screen.pixelsPerUnitMultiplier = 0.8f;
            Stretch(screen.rectTransform);
            screen.rectTransform.offsetMin = new Vector2(20, 20);
            screen.rectTransform.offsetMax = new Vector2(-20, -20);
            screen.gameObject.AddComponent<RectMask2D>();
            frame.Screen = screen.rectTransform;

            var app = new GameObject("App", typeof(RectTransform));
            app.transform.SetParent(screen.transform, false);
            frame.App = (RectTransform)app.transform;
            Stretch(frame.App);
            frame.App.offsetMax = new Vector2(0, -StatusHeight);

            frame.Clock = BuildStatusBar(screen.transform);

            if (appBar)
            {
                var bar = MakeImage(screen.transform, "Top Bar", new Color(0.03f, 0.05f, 0.06f, 0.85f));
                Pin(bar.rectTransform, Vector2.up, Vector2.one, new Vector2(0, -StatusHeight - BarHeight), new Vector2(0, -StatusHeight));
                frame.Bar = bar.rectTransform;
                var titleText = MakeText(bar.transform, title, 48, TextAnchor.MiddleLeft, 0);
                titleText.color = Gold;
                titleText.fontStyle = FontStyles.Bold;
                NoWrap(titleText);
                Stretch(titleText.rectTransform);
                titleText.rectTransform.offsetMin = new Vector2(onBack == null ? 40 : 230, 0);
                frame.Title = titleText;

                if (onBack != null)
                {
                    var back = MakeButton(bar.transform, "Back", onBack);
                    Pin((RectTransform)back.transform, Vector2.zero, Vector2.up, new Vector2(20, 16), new Vector2(210, -16));
                    DressBack(back);
                    frame.Back = back.gameObject;
                }
            }

            OnTurn(canvas, landscape =>
            {
                if (landscape)
                    Pin(body.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 1), new Vector2(-850, 40), new Vector2(850, -40));
                else
                    Pin(body.rectTransform, Vector2.zero, Vector2.one, new Vector2(48, 72), new Vector2(-48, -72));
            });
            frame.Root.SetActive(false);
            return frame;
        }

        /// <summary>
        /// A page under the app bar that scrolls down, for an app's list or details: what goes in
        /// its content is laid out top to bottom.
        /// </summary>
        public ScrollRect BuildPage()
        {
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            viewport.transform.SetParent(App, false);
            var viewportRect = (RectTransform)viewport.transform;
            Stretch(viewportRect);
            viewportRect.offsetMax = new Vector2(0, -BarHeight);
            // Clear, but there to catch a drag anywhere in the list.
            viewport.GetComponent<Image>().color = Color.clear;

            var page = new GameObject("Page", typeof(RectTransform), typeof(ContentSizeFitter));
            page.transform.SetParent(viewport.transform, false);
            var content = (RectTransform)page.transform;
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = content.offsetMax = Vector2.zero;
            AddVertical(page, 12, new RectOffset(48, 48, 24, 64));
            page.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = viewport.AddComponent<ScrollRect>();
            scroll.viewport = viewportRect;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40;
            return scroll;
        }

        /// <summary>
        /// Gives Back the teal edge the city's buttons wear and a "‹" before its word, so it reads
        /// as a way back like the city's back button (Mike, 2026-12-18).
        /// </summary>
        static void DressBack(Button back)
        {
            var edge = MakeImage(back.transform, "Edge", Edge);
            edge.sprite = RoundedFrame;
            edge.type = Image.Type.Sliced;
            edge.raycastTarget = false;
            Stretch(edge.rectTransform);

            var chevron = MakeImage(back.transform, "Chevron", Teal);
            chevron.sprite = Glyphs.ChevronLeft;
            chevron.raycastTarget = false;
            var c = chevron.rectTransform;
            c.anchorMin = c.anchorMax = new Vector2(0, 0.5f);
            c.sizeDelta = new Vector2(40, 40);
            c.anchoredPosition = new Vector2(36, 0);

            var label = back.GetComponentInChildren<TMP_Text>().rectTransform;
            label.offsetMin = new Vector2(52, 0);
            label.offsetMax = new Vector2(-12, 0);
        }

        /// <summary>
        /// The status bar: signal and wifi at the left behind a slanted rule, the day and time in
        /// the middle, the battery at the right, and a rule under it all, red under the signal and
        /// pale teal after. Returns the clock.
        /// </summary>
        static TMP_Text BuildStatusBar(Transform screen)
        {
            var status = MakeImage(screen, "Status Bar", new Color(0.02f, 0.03f, 0.04f, 0.8f));
            Pin(status.rectTransform, Vector2.up, Vector2.one, new Vector2(0, -StatusHeight), Vector2.zero);

            var rule = MakeImage(status.transform, "Rule", new Color(Line.r, Line.g, Line.b, 0.8f));
            Pin(rule.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(200, 0), new Vector2(0, 3));
            var slant = MakeImage(status.transform, "Slant", Red);
            slant.rectTransform.anchorMin = slant.rectTransform.anchorMax = Vector2.zero;
            slant.rectTransform.sizeDelta = new Vector2(3, StatusHeight * 1.2f);
            slant.rectTransform.anchoredPosition = new Vector2(176, StatusHeight / 2);
            slant.rectTransform.localEulerAngles = new Vector3(0, 0, -35);
            var underSignal = MakeImage(status.transform, "Rule Left", Red);
            Pin(underSignal.rectTransform, Vector2.zero, Vector2.zero, new Vector2(0, 0), new Vector2(150, 3));

            StatusGlyph(status.transform, "Signal", Glyphs.Signal, new Vector2(0, 0.5f), new Vector2(60, 0));
            StatusGlyph(status.transform, "Wifi", Glyphs.Wifi, new Vector2(0, 0.5f), new Vector2(124, 0));
            StatusGlyph(status.transform, "Battery", Glyphs.Battery, new Vector2(1, 0.5f), new Vector2(-70, 0));

            var clock = MakeText(status.transform, "", 44, TextAnchor.MiddleCenter, 0);
            clock.color = Cream;
            NoWrap(clock);
            Stretch(clock.rectTransform);
            return clock;
        }

        static void StatusGlyph(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 position)
        {
            var glyph = MakeImage(parent, name, Cream);
            glyph.sprite = sprite;
            glyph.raycastTarget = false;
            glyph.rectTransform.anchorMin = glyph.rectTransform.anchorMax = anchor;
            glyph.rectTransform.sizeDelta = new Vector2(56, 56);
            glyph.rectTransform.anchoredPosition = position;
        }
    }
}
