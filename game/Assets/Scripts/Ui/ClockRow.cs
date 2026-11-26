using Starflare.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Ui
{
    /// <summary>
    /// The date and time with the weather beside it: "Mon, May 4, Year 1  •  9:00 PM", the sky's
    /// icon and the temperature (Mike, 2026-11-25). The place screens' bar (<see cref="Hud"/>) and
    /// every game's header (<see cref="GameHeader"/>) show it. When room is short all three shrink
    /// together, so the icon and the number never outsize the date; past the smallest size the
    /// date's end gives way.
    /// </summary>
    public sealed class ClockRow : MonoBehaviour
    {
        TMP_Text _time, _temperature;
        Image _sky;
        LayoutElement _skyLayout, _temperatureLayout;
        HorizontalLayoutGroup _row;
        float _largest, _smallest;
        bool _fit;

        public RectTransform Rect => (RectTransform)transform;

        /// <summary>The date, time and temperature, for a bar that styles them further (a shadow over a plate).</summary>
        public TMP_Text[] Texts => new[] { _time, _temperature };

        /// <summary>A row in <paramref name="parent"/>, its text <paramref name="size"/> points when there's room, down to <paramref name="smallest"/>.</summary>
        public static ClockRow Make(Transform parent, int size, int smallest, Color colour, FontStyles style)
        {
            var go = new GameObject("Clock", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            go.transform.SetParent(parent, false);
            var clock = go.AddComponent<ClockRow>();
            clock._largest = size;
            clock._smallest = smallest;

            var row = clock._row = go.GetComponent<HorizontalLayoutGroup>();
            row.childAlignment = TextAnchor.MiddleLeft;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = false;
            row.childForceExpandHeight = true;

            clock._time = Label(go.transform, "Time", size, colour, style);
            clock._sky = MakeImage(go.transform, "Sky", colour);
            clock._sky.raycastTarget = false;
            clock._sky.preserveAspect = true;
            clock._skyLayout = clock._sky.gameObject.AddComponent<LayoutElement>();
            clock._temperature = Label(go.transform, "Temperature", size, colour, style);
            clock._temperatureLayout = clock._temperature.gameObject.AddComponent<LayoutElement>();
            clock.Resize(size);
            return clock;
        }

        static TMP_Text Label(Transform parent, string name, int size, Color colour, FontStyles style)
        {
            var text = MakeText(parent, "", size, TextAnchor.MiddleLeft, 0);
            text.name = name;
            text.color = colour;
            text.fontStyle = style;
            text.overflowMode = TextOverflowModes.Ellipsis;
            NoWrap(text);
            return text;
        }

        /// <summary>Shows the clock's date, time and weather, with anything the game adds after the time (" (late)").</summary>
        public void Show(GameClock clock, string after = "")
        {
            if (clock == null)
            {
                _time.text = after;
                _sky.enabled = false;
                _temperature.text = "";
            }
            else
            {
                var weather = clock.Weather;
                _time.text = $"{clock.DateLabel}  •  {clock.TimeLabel}{after}";
                _sky.sprite = WeatherGlyphs.For(weather.Sky, clock.AfterDark);
                _sky.enabled = true;
                _temperature.text = weather.TemperatureLabel;
            }
            _fit = true;
        }

        public string TimeText => _time.text;

        public string TemperatureText => _temperature.text;

        public Sprite SkyIcon => _sky.enabled ? _sky.sprite : null;

        // The row's width is set by its bar's layout, which runs after LateUpdate, so a new width
        // is fitted on the next frame rather than mid-layout.
        void OnRectTransformDimensionsChange() => _fit = true;

        void LateUpdate()
        {
            if (_fit) Fit();
        }

        /// <summary>The largest size, between the two given, at which the whole row fits its width.</summary>
        void Fit()
        {
            _fit = false;
            float room = Rect.rect.width;
            if (room <= 0) return;
            // Text widths grow with the size, so measuring at the largest says how far to shrink.
            Resize(_largest);
            float needed = _time.GetPreferredValues(_time.text).x + _temperature.GetPreferredValues(_temperature.text).x
                + _skyLayout.preferredWidth + 2 * _row.spacing;
            if (needed > room) Resize(Mathf.Max(_smallest, Mathf.Floor(_largest * room / needed)));
        }

        void Resize(float size)
        {
            _time.fontSize = _temperature.fontSize = size;
            _row.spacing = Mathf.Round(size * 0.3f);
            _skyLayout.preferredWidth = _skyLayout.minWidth = Mathf.Round(size * 1.3f);
            // The temperature keeps its width; only the date gives way.
            _temperatureLayout.minWidth = _temperature.GetPreferredValues(_temperature.text).x;
        }
    }
}
