using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Phone
{
    /// <summary>
    /// The phone itself, which every app shows on: the shade behind it (a tap there puts the
    /// phone away), the body and its screen, and a top bar with the app's name and a close
    /// button, plus a back button for an app opened from the home screen. Portrait, it stands
    /// nearly filling the screen; landscape, it's turned on its side.
    /// </summary>
    public sealed class PhoneFrame
    {
        public const float BarHeight = 120;

        /// <summary>The frame's canvas; showing it shows the phone.</summary>
        public GameObject Root;

        /// <summary>The phone's screen, under the top bar; it clips what's in it.</summary>
        public RectTransform Screen;

        /// <summary>Where the app goes: the whole screen, under the top bar. It's drawn first.</summary>
        public RectTransform App;

        public RectTransform Bar;
        public TMP_Text Title;
        public GameObject Close, Back;

        /// <summary>
        /// Builds a hidden phone under <paramref name="parent"/>. With <paramref name="onBack"/>,
        /// the bar has a Back button on its left.
        /// </summary>
        public static PhoneFrame Build(Transform parent, string name, string title, UnityAction onClose, UnityAction onBack = null)
        {
            var frame = new PhoneFrame();
            var canvas = MakeCanvas(parent, name, 13);
            frame.Root = canvas.gameObject;

            var shade = MakeImage(canvas.transform, "Shade", new Color(0f, 0f, 0f, 0.7f));
            Stretch(shade.rectTransform);
            shade.gameObject.AddComponent<Button>().onClick.AddListener(onClose);

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(Starflare.Ui.SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)safe.transform);

            var body = MakeImage(safe.transform, "Phone", new Color(0.1f, 0.1f, 0.12f));
            body.sprite = Rounded;
            body.type = Image.Type.Sliced;
            body.pixelsPerUnitMultiplier = 0.4f;

            var screen = MakeImage(body.transform, "Screen", new Color(0.2f, 0.27f, 0.33f));
            screen.sprite = Rounded;
            screen.type = Image.Type.Sliced;
            screen.pixelsPerUnitMultiplier = 0.8f;
            Stretch(screen.rectTransform);
            screen.rectTransform.offsetMin = new Vector2(24, 24);
            screen.rectTransform.offsetMax = new Vector2(-24, -24);
            screen.gameObject.AddComponent<RectMask2D>();
            frame.Screen = screen.rectTransform;

            var app = new GameObject("App", typeof(RectTransform));
            app.transform.SetParent(screen.transform, false);
            frame.App = (RectTransform)app.transform;
            Stretch(frame.App);

            var bar = MakeImage(screen.transform, "Top Bar", new Color(0.06f, 0.05f, 0.05f, 0.85f));
            Pin(bar.rectTransform, Vector2.up, Vector2.one, new Vector2(0, -BarHeight), Vector2.zero);
            frame.Bar = bar.rectTransform;
            var titleText = MakeText(bar.transform, title, 48, TextAnchor.MiddleLeft, 0);
            titleText.color = Gold;
            titleText.fontStyle = FontStyles.Bold;
            NoWrap(titleText);
            Stretch(titleText.rectTransform);
            titleText.rectTransform.offsetMin = new Vector2(onBack == null ? 40 : 230, 0);
            frame.Title = titleText;

            var close = MakeButton(bar.transform, "Close", onClose);
            Pin((RectTransform)close.transform, new Vector2(1, 0), Vector2.one, new Vector2(-220, 16), new Vector2(-20, -16));
            frame.Close = close.gameObject;
            if (onBack != null)
            {
                var back = MakeButton(bar.transform, "Back", onBack);
                Pin((RectTransform)back.transform, Vector2.zero, Vector2.up, new Vector2(20, 16), new Vector2(210, -16));
                frame.Back = back.gameObject;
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
    }
}
