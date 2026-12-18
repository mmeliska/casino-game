using System.Linq;
using NUnit.Framework;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// A place's Games menu (Mike, 2026-12-17): each game a tile, its icon on the left and its
    /// name and a line about it on the right; a grid in landscape, a list in portrait.
    /// </summary>
    public sealed class GameGridTests
    {
        GameObject _root;
        Texture2D _texture;
        RectTransform Parent => (RectTransform)_root.transform;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Actions", typeof(RectTransform));
            UiKit.AddVertical(_root, 20, new RectOffset(0, 0, 0, 0));
            _texture = new Texture2D(4, 4);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_texture);
        }

        GameTile[] Tiles(int count, System.Action<int> played = null)
        {
            var icon = Sprite.Create(_texture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
            return Enumerable.Range(0, count)
                .Select(i => new GameTile(i == 0 ? null : icon, $"Game {i}", $"Line {i}", () => played?.Invoke(i)))
                .ToArray();
        }

        static Transform[] Rows(Transform grid) =>
            grid.GetComponentsInChildren<HorizontalLayoutGroup>(true).Select(g => g.transform).ToArray();

        [Test]
        public void InPortrait_ItsAList_OneTileARow()
        {
            Assert.That(GameGrid.Show(Parent, Tiles(3), 1, 1000, 20), Is.Null, "three fit");
            var rows = Rows(Parent);
            Assert.That(rows.Length, Is.EqualTo(3));
            Assert.That(rows.Select(r => r.childCount), Has.All.EqualTo(1));
        }

        /// <summary>A short last row keeps its tile the width of the others: a spacer stands in the empty column.</summary>
        [Test]
        public void InLandscape_ItsAGrid_TwoAcross()
        {
            GameGrid.Show(Parent, Tiles(3), 2, 1000, 20);
            var rows = Rows(Parent);
            Assert.That(rows.Length, Is.EqualTo(2));
            Assert.That(rows[1].GetChild(0).name, Is.EqualTo("Game 2 Game"));
            Assert.That(rows[1].GetChild(1).name, Is.EqualTo("Spacer"));
        }

        [Test]
        public void ATile_IsItsIcon_ItsName_AndItsLine()
        {
            GameGrid.Show(Parent, Tiles(2), 1, 1000, 20);
            var tile = Parent.GetComponentsInChildren<Button>().First(b => b.name == "Game 1 Game").transform;
            var icon = tile.Find("Icon").GetComponent<Image>();
            Assert.That(icon.enabled && icon.sprite != null, "the icon");
            var words = tile.Find("Words");
            Assert.That(words.Find("Name").GetComponent<TMPro.TMP_Text>().text, Is.EqualTo("Game 1"));
            Assert.That(words.Find("Description").GetComponent<TMPro.TMP_Text>().text, Is.EqualTo("Line 1"));
            Assert.That(words.GetComponent<RectTransform>().offsetMin.x, Is.GreaterThan(icon.rectTransform.offsetMax.x), "the words are right of the icon");
        }

        /// <summary>A game whose icon isn't drawn yet keeps its room empty, so the names line up.</summary>
        [Test]
        public void ATileWithoutItsIcon_KeepsTheRoom()
        {
            GameGrid.Show(Parent, Tiles(2), 1, 1000, 20);
            var tiles = Parent.GetComponentsInChildren<Button>();
            Assert.That(tiles[0].transform.Find("Icon").GetComponent<Image>().enabled, Is.False);
            Assert.That(tiles[0].transform.Find("Words").GetComponent<RectTransform>().offsetMin.x,
                Is.EqualTo(tiles[1].transform.Find("Words").GetComponent<RectTransform>().offsetMin.x));
        }

        [Test]
        public void PressingATile_PlaysItsGame()
        {
            int played = -1;
            GameGrid.Show(Parent, Tiles(3, i => played = i), 2, 1000, 20);
            Parent.GetComponentsInChildren<Button>().First(b => b.name == "Game 2 Game").onClick.Invoke();
            Assert.That(played, Is.EqualTo(2));
        }

        [Test]
        public void WhenTheyDontFit_TheyScroll()
        {
            var scroll = GameGrid.Show(Parent, Tiles(5), 1, GameGrid.Height(3, 1, 20), 20);
            Assert.That(scroll, Is.Not.Null);
            Assert.That(Rows(scroll.content).Length, Is.EqualTo(5));
            Assert.That(scroll.verticalScrollbar, Is.Not.Null);
        }
    }
}
