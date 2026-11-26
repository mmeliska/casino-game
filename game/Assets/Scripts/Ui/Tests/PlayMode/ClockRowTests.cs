using System.Collections;
using NUnit.Framework;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Starflare.Tests
{
    /// <summary>
    /// The date line with the weather: at full size when there's room, and shrinking all
    /// together when there isn't, so the icon and the temperature stay on the bar.
    /// </summary>
    public class ClockRowTests
    {
        GameObject _canvas;

        [TearDown]
        public void CleanUp()
        {
            if (_canvas != null) Object.Destroy(_canvas);
        }

        static GameClock Clock => new GameClock { WeatherSeed = 3, Day = 40, MinuteOfDay = 20 * 60 };

        [UnityTest]
        public IEnumerator WithRoom_ItShowsAtItsLargest()
        {
            var row = Make(2000);
            row.Show(Clock);
            for (int i = 0; i < 3; i++) yield return null;
            foreach (var text in row.Texts) Assert.That(text.fontSize, Is.EqualTo(34));
        }

        [UnityTest]
        public IEnumerator WhenShort_ItShrinksTogether_AndStaysInside()
        {
            var row = Make(480);
            row.Show(Clock, " (late)");
            for (int i = 0; i < 3; i++) yield return null;
            var sizes = row.Texts;
            Assert.That(sizes[0].fontSize, Is.LessThan(34).And.GreaterThanOrEqualTo(24));
            Assert.That(sizes[1].fontSize, Is.EqualTo(sizes[0].fontSize), "the temperature shrinks with the date");
            var temperature = sizes[1].rectTransform;
            Assert.That(temperature.TransformPoint(new Vector3(temperature.rect.xMax, 0, 0)).x,
                Is.LessThanOrEqualTo(row.Rect.TransformPoint(new Vector3(row.Rect.rect.xMax, 0, 0)).x + 1));
        }

        ClockRow Make(float width)
        {
            _canvas = new GameObject("Canvas", typeof(Canvas));
            var bar = new GameObject("Bar", typeof(RectTransform));
            bar.transform.SetParent(_canvas.transform, false);
            ((RectTransform)bar.transform).sizeDelta = new Vector2(width, 44);
            var row = ClockRow.Make(bar.transform, 34, 24, Color.white, FontStyles.Italic);
            UiKit.Stretch(row.Rect);
            return row;
        }
    }
}
