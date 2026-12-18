using System.Collections.Generic;
using NUnit.Framework;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// A long list of choices scrolls instead of squashing (Mike, 2026-12-15): all but the last
    /// in a list you drag, with a bar at the side, and the way out (the last choice) pinned under it.
    /// </summary>
    public sealed class ChoiceListTests
    {
        GameObject _root;
        RectTransform Parent => (RectTransform)_root.transform;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Choices", typeof(RectTransform));
            UiKit.AddVertical(_root, 20, new RectOffset(0, 0, 0, 0)).sizeDelta = new Vector2(900, 800);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        static List<(string, UnityAction)> Choices(int count)
        {
            var choices = new List<(string, UnityAction)>();
            for (int i = 0; i < count; i++) choices.Add(($"Choice {i}", () => { }));
            return choices;
        }

        static string Label(Transform button) => button.GetComponentInChildren<TMPro.TMP_Text>().text;

        const string Long = "Thumb out two twenties, then hand Kasia the wallet. (+$40)";

        /// <summary>A label that wraps makes its button taller; the one-line ones keep their height (Mike, 2026-12-18).</summary>
        [Test]
        public void ALabelThatWraps_MakesItsButtonTaller()
        {
            var choices = Choices(1);
            choices.Add((Long, () => { }));
            Assert.That(ChoiceList.Show(Parent, choices, 800, 20), Is.Null);
            LayoutRebuilder.ForceRebuildLayoutImmediate(Parent);

            var wrapped = (RectTransform)Parent.GetChild(1);
            var words = wrapped.GetComponentInChildren<TMPro.TMP_Text>();
            float oneLine = words.GetPreferredValues("Choice", 10000, 0).y;
            float asWrapped = words.GetPreferredValues(Long, words.rectTransform.rect.width, 0).y;
            Assert.That(asWrapped, Is.GreaterThan(oneLine * 1.5f), "the label wraps at this width");
            Assert.That(((RectTransform)Parent.GetChild(0)).rect.height, Is.EqualTo(UiKit.ChoiceHeight).Within(0.01f));
            Assert.That(wrapped.rect.height, Is.GreaterThanOrEqualTo(asWrapped + 40), "room above and below both lines");
        }

        /// <summary>Room for the count but not for the wrapped lines: they scroll rather than run over.</summary>
        [Test]
        public void WrappedLabels_CountTowardTheRoom()
        {
            var choices = new List<(string, UnityAction)>();
            for (int i = 0; i < 5; i++) choices.Add((Long, () => { }));
            var scroll = ChoiceList.Show(Parent, choices, ChoiceList.Height(5, 20), 20);
            Assert.That(scroll, Is.Not.Null);
            Assert.That(scroll.content.childCount, Is.EqualTo(5));
        }

        [Test]
        public void WhenTheyFit_TheyStandAsTheyAre()
        {
            Assert.That(ChoiceList.Show(Parent, Choices(5), ChoiceList.Height(5, 20), 20), Is.Null);
            Assert.That(Parent.childCount, Is.EqualTo(5));
            Assert.That(Parent.GetComponentInChildren<ScrollRect>(), Is.Null);
        }

        [Test]
        public void WhenTheyDont_TheyScroll_InTheRoom()
        {
            var scroll = ChoiceList.Show(Parent, Choices(7), ChoiceList.Height(5, 20), 20);
            Assert.That(scroll, Is.Not.Null);
            Assert.That(Parent.childCount, Is.EqualTo(1), "just the list");
            Assert.That(scroll.content.childCount, Is.EqualTo(7));
            Assert.That(Label(scroll.content.GetChild(0)), Is.EqualTo("Choice 0"));
            Assert.That(scroll.vertical && !scroll.horizontal, Is.True);
            Assert.That(scroll.verticalScrollbar, Is.Not.Null, "a bar shows there's more");
            Assert.That(scroll.GetComponent<LayoutElement>().preferredHeight, Is.EqualTo(ChoiceList.Height(5, 20)).Within(0.01f));
        }

        /// <summary>The menu's way out goes to the back button, not a row (Mike, 2026-12-15).</summary>
        [Test]
        public void TheWayOut_IsTheBackButton_NotARow()
        {
            var safe = new GameObject("Safe", typeof(RectTransform));
            try
            {
                var back = new BackButton(safe.transform);
                var choices = Choices(3);
                bool left = false;
                choices.Add((UiKit.WayOut("Get up from the stool."), () => left = true));

                ChoiceList.Show(Parent, choices, ChoiceList.Height(5, 20), 20, back);
                Assert.That(Parent.childCount, Is.EqualTo(3));
                foreach (Transform child in Parent) Assert.That(Label(child), Does.Not.Contain("stool"));
                Assert.That(back.Showing, Is.True);
                back.Press();
                Assert.That(left, Is.True);

                Object.DestroyImmediate(_root);
                SetUp();
                ChoiceList.Show(Parent, Choices(3), ChoiceList.Height(5, 20), 20, back);
                Assert.That(back.Showing, Is.False, "no way out, no button");
            }
            finally { Object.DestroyImmediate(safe); }
        }

        [Test]
        public void WithoutABackButton_TheWayOutIsAnOrdinaryRow_Unmarked()
        {
            var choices = Choices(2);
            choices.Add((UiKit.WayOut("Never mind"), () => { }));
            ChoiceList.Show(Parent, choices, ChoiceList.Height(5, 20), 20);
            Assert.That(Label(Parent.GetChild(2)), Is.EqualTo("Never mind"));
        }
    }
}
