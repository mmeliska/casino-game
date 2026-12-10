using System.Collections;
using NUnit.Framework;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

namespace Starflare.Tests
{
    public class LookAroundTests
    {
        GameObject _root;
        LookAround _look;
        RectTransform _plate;
        int _panned;

        [TearDown]
        public void CleanUp()
        {
            if (_root != null) Object.Destroy(_root);
        }

        IEnumerator Build()
        {
            // NUnit keeps one fixture for every test in it, so the count starts again here.
            _panned = 0;
            _root = new GameObject("Root");
            var canvas = UiKit.MakeCanvas(_root.transform, "Canvas", 0);
            var backdrop = UiKit.MakeImage(canvas.transform, "Backdrop", Color.black);
            UiKit.Stretch(backdrop.rectTransform);
            var plate = UiKit.MakeImage(backdrop.transform, "Plate", Color.white);
            _plate = plate.rectTransform;
            var fit = plate.gameObject.AddComponent<CoverFit>();
            // Wider than any screen, so there's plate to pan in either orientation.
            fit.Aspect = 4;
            _look = backdrop.gameObject.AddComponent<LookAround>();
            _look.Init(fit);
            _look.Panned += () => _panned++;
            yield return null;
        }

        void Drag(float dx)
        {
            var events = new PointerEventData(EventSystem.current) { delta = new Vector2(dx, 0) };
            _look.OnBeginDrag(events);
            _look.OnDrag(events);
            _look.OnEndDrag(events);
        }

        [UnityTest]
        public IEnumerator ADragOnTheBackdrop_PansTheShownPlate_WithoutTheEyeInPortrait()
        {
            yield return Build();
            float before = _plate.anchoredPosition.x;

            Drag(100);

            bool portrait = !OrientationLayout.IsLandscape;
            Assert.That(_plate.anchoredPosition.x > before, Is.EqualTo(portrait), "portrait pans on a plain drag; landscape shows the whole plate");
            Assert.That(_panned, Is.EqualTo(portrait ? 1 : 0), "a quick look ends once, for the screen to keep the view");
        }

        [UnityTest]
        public IEnumerator WithTheEyeOn_ADragPans_WithoutAQuickLook()
        {
            yield return Build();
            _look.On = true;
            float before = _plate.anchoredPosition.x;

            Drag(100);

            Assert.That(_plate.anchoredPosition.x, Is.GreaterThan(before));
            Assert.That(_panned, Is.Zero, "the eye keeps the view when it closes");
        }
    }
}
