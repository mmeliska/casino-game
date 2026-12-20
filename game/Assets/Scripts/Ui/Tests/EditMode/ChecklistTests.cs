using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>Boxes to tick (Mike, 2026-12-19): ticked ones show it, and ones you can't have can't be pressed.</summary>
    public sealed class ChecklistTests
    {
        GameObject _root;
        RectTransform Parent => (RectTransform)_root.transform;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Choices", typeof(RectTransform));
            UiKit.AddVertical(_root, 20, new RectOffset(0, 0, 0, 0)).sizeDelta = new Vector2(1070, 800);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        static readonly string[] Days = { "Mondays", "Tuesdays", "Wednesdays", "Thursdays", "Fridays", "Saturdays", "Sundays" };

        static List<CheckItem> Week() => Days.Select(d => new CheckItem(d, false, true, () => { })).ToList();

        Button Row(string label) => _root.GetComponentsInChildren<Button>().First(b => b.name == label + " Check");

        [Test]
        public void ATickShows_AndOnlyOpenRowsPress()
        {
            int pressed = 0;
            Checklist.Show(Parent, new[]
            {
                new CheckItem("Mondays", true, true, () => pressed++),
                new CheckItem("Tuesdays", false, false, () => { }),
            }, 1, 800);
            Assert.That(Row("Mondays").transform.Find("Box/Tick"), Is.Not.Null);
            Assert.That(Row("Tuesdays").transform.Find("Box/Tick"), Is.Null);
            Assert.That(Row("Mondays").interactable, Is.True);
            Assert.That(Row("Tuesdays").interactable, Is.False);
            Row("Mondays").onClick.Invoke();
            Assert.That(pressed, Is.EqualTo(1));
        }

        [TestCase(1, 900, UiKit.ChoiceHeight)]
        [TestCase(Checklist.LandscapeColumns, 900, UiKit.ChoiceHeight)]
        [TestCase(Checklist.LandscapeColumns, 324, 100)]
        [TestCase(Checklist.LandscapeColumns, 50, Checklist.LeastRow)]
        public void TheWeek_FitsItsRoom_InEvenCells(int columns, float room, float rowHeight)
        {
            float height = Checklist.Show(Parent, Week(), columns, room);
            LayoutRebuilder.ForceRebuildLayoutImmediate(Parent);
            Assert.That(((RectTransform)Parent.GetChild(0)).rect.height, Is.EqualTo(height).Within(0.1f));
            float width = ((RectTransform)Row("Mondays").transform).rect.width;
            foreach (string day in Days)
            {
                var row = (RectTransform)Row(day).transform;
                Assert.That(row.rect.height, Is.EqualTo(rowHeight).Within(0.1f));
                Assert.That(row.rect.width, Is.EqualTo(width).Within(0.1f));
                var words = row.GetComponentInChildren<TMPro.TMP_Text>();
                Assert.That(words.GetPreferredValues(day, 10000, 0).x, Is.LessThanOrEqualTo(words.rectTransform.rect.width), day);
            }
        }
    }
}
