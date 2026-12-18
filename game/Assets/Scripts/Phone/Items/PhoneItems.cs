using System;
using System.Collections.Generic;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Phone
{
    /// <summary>
    /// The Items app (Mike, 2026-12-18): a grid of everything you're carrying, with no limit. A tap
    /// opens an item's page: a big picture, who gave it to you, what it is and why you have it, and
    /// for some a button that does something with it. Back steps up to the grid, then home. The
    /// city works out what to show and does what the button says; the app only shows it.
    /// </summary>
    public sealed class PhoneItems : MonoBehaviour
    {
        /// <summary>
        /// Something you're carrying: its name, where it came from, what you know of it, its picture
        /// (null until drawn: its initial stands in) and its button's label, or null for none.
        /// </summary>
        public readonly struct Item
        {
            public readonly string Id, Name, From, About, Action;
            public readonly Sprite Picture;

            public Item(string id, string name, string from, string about, Sprite picture, string action = null)
            {
                Id = id;
                Name = name;
                From = from ?? "";
                About = about ?? "";
                Picture = picture;
                Action = action;
            }
        }

        public const string AppName = "Items";
        const int NameSize = 52, FromSize = 38, BodySize = 40, TileNameSize = 32;
        const int PortraitColumns = 3, LandscapeColumns = 5;
        const float Gap = 24, TileNameHeight = 92, PagePicture = 420, LandscapePagePicture = 250, ActionHeight = 120;

        static readonly Color Dim = new Color(Paper.r, Paper.g, Paper.b, 0.6f);
        static readonly Color TileFill = new Color(1f, 1f, 1f, 0.05f);

        PhoneFrame _frame;
        RectTransform _page;
        ScrollRect _scroll;
        Action _back;
        Action<string> _act;
        IReadOnlyList<Item> _items = Array.Empty<Item>();
        GridLayoutGroup _grid;
        LayoutElement _pagePicture;
        float _fittedWidth;
        bool _landscape;
        readonly List<Button> _tiles = new List<Button>();

        public bool Showing => _frame.Root.activeSelf;

        /// <summary>The item whose page is up, or null on the grid.</summary>
        public string Open { get; private set; }

        public string Title => _frame.Title.text;

        /// <summary>The grid's tiles, in the order given. For tests.</summary>
        public IReadOnlyList<Button> Tiles => _tiles;

        /// <summary>The open page's button, or null without one. For tests.</summary>
        public Button ActionButton { get; private set; }

        /// <summary>Every line of text on the page, top to bottom, for tests.</summary>
        public IEnumerable<string> Lines
        {
            get
            {
                foreach (var text in _page.GetComponentsInChildren<TMP_Text>()) yield return text.text;
            }
        }

        void Awake()
        {
            _frame = PhoneFrame.Build(transform, "Phone Items Canvas", AppName, Hide, GoBack);
            _scroll = _frame.BuildPage();
            _page = _scroll.content;
            OnTurn(_frame.Root.GetComponent<Canvas>(), landscape =>
            {
                _landscape = landscape;
                _fittedWidth = 0;
                FitTiles();
                FitPicture();
            });
        }

        /// <summary>
        /// Opens on the grid of <paramref name="items"/>, in the order given. An item's button calls
        /// <paramref name="act"/> with its id; Back from the grid goes to <paramref name="back"/>,
        /// the home screen. The status bar shows <paramref name="clock"/>.
        /// </summary>
        public void Show(IReadOnlyList<Item> items, Action<string> act, Action back, string clock = "")
        {
            _items = items ?? Array.Empty<Item>();
            _act = act;
            _back = back;
            _frame.Clock.text = clock;
            _frame.Root.SetActive(true);
            ShowGrid();
        }

        public void Hide() => _frame.Root.SetActive(false);

        /// <summary>Back: an item goes to the grid, the grid home.</summary>
        public void GoBack()
        {
            if (Open != null)
            {
                ShowGrid();
                return;
            }
            Hide();
            _back?.Invoke();
        }

        void ShowGrid()
        {
            Clear(null, AppName);
            if (_items.Count == 0)
            {
                Text(_page, "Nothing yet.", BodySize, Dim, FontStyles.Italic);
                return;
            }
            var grid = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            grid.transform.SetParent(_page, false);
            _grid = grid.GetComponent<GridLayoutGroup>();
            _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _grid.spacing = new Vector2(Gap, Gap);
            foreach (var item in _items) Tile(item);
            _fittedWidth = 0;
            FitTiles();
        }

        void Tile(Item item)
        {
            var fill = MakeImage(_grid.transform, "Item " + item.Id, TileFill);
            fill.sprite = Rounded;
            fill.type = Image.Type.Sliced;
            var edge = MakeImage(fill.transform, "Edge", Edge);
            edge.sprite = RoundedFrame;
            edge.type = Image.Type.Sliced;
            edge.raycastTarget = false;
            Stretch(edge.rectTransform);
            var button = fill.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => ShowItem(item));
            _tiles.Add(button);

            var picture = Picture(fill.transform, item);
            Pin(picture, Vector2.zero, Vector2.one, new Vector2(24, TileNameHeight), new Vector2(-24, -20));
            var name = Text(fill.transform, item.Name, TileNameSize, Paper, FontStyles.Bold);
            name.alignment = TextAlignmentOptions.Center;
            Pin(name.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(10, 8), new Vector2(-10, TileNameHeight));
        }

        void ShowItem(Item item)
        {
            Clear(item.Id, item.Name);
            var holder = new GameObject("Picture Row", typeof(RectTransform), typeof(LayoutElement));
            holder.transform.SetParent(_page, false);
            _pagePicture = holder.GetComponent<LayoutElement>();
            FitPicture();
            Stretch(Picture(holder.transform, item));

            var name = Text(_page, item.Name, NameSize, Paper, FontStyles.Bold);
            name.alignment = TextAlignmentOptions.Center;
            if (item.From.Length > 0)
            {
                var from = Text(_page, item.From, FromSize, Teal);
                from.alignment = TextAlignmentOptions.Center;
            }
            if (item.About.Length > 0) Text(_page, item.About, BodySize, Paper).margin = new Vector4(0, 24, 0, 24);
            if (item.Action == null) return;
            ActionButton = MakeChoiceButton(_page, item.Action, () => _act?.Invoke(item.Id));
            var layout = ActionButton.GetComponent<LayoutElement>();
            if (layout == null) layout = ActionButton.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = layout.preferredHeight = ActionHeight;
        }

        /// <summary>The page's picture, smaller in landscape so the button under it shows without scrolling.</summary>
        void FitPicture()
        {
            if (_pagePicture != null) _pagePicture.preferredHeight = _landscape ? LandscapePagePicture : PagePicture;
        }

        /// <summary>Square tiles with the name's strip under, as wide as the columns allow.</summary>
        void FitTiles()
        {
            if (_grid == null) return;
            Canvas.ForceUpdateCanvases();
            var padding = _page.GetComponent<VerticalLayoutGroup>().padding;
            float width = _scroll.viewport.rect.width - padding.horizontal;
            if (width <= 0 || Mathf.Approximately(width, _fittedWidth)) return;
            _fittedWidth = width;
            int columns = _landscape ? LandscapeColumns : PortraitColumns;
            _grid.constraintCount = columns;
            float side = Mathf.Floor((width - Gap * (columns - 1)) / columns);
            _grid.cellSize = new Vector2(side, side + TileNameHeight - 40);
        }

        void LateUpdate()
        {
            if (Showing) FitTiles();
        }

        void Clear(string open, string title)
        {
            Open = open;
            _frame.Title.text = title;
            _tiles.Clear();
            _grid = null;
            _pagePicture = null;
            ActionButton = null;
            // Destroyed at the end of the frame; out of the layout now.
            for (int i = _page.childCount - 1; i >= 0; i--)
            {
                var child = _page.GetChild(i);
                child.SetParent(null, false);
                Destroy(child.gameObject);
            }
            _scroll.verticalNormalizedPosition = 1;
        }

        /// <summary>The item's picture, whole; its initial until it's drawn.</summary>
        static RectTransform Picture(Transform parent, Item item)
        {
            if (item.Picture != null)
            {
                var picture = MakeImage(parent, "Picture", Color.white);
                picture.sprite = item.Picture;
                picture.preserveAspect = true;
                picture.raycastTarget = false;
                return picture.rectTransform;
            }
            var initial = Text(parent, item.Name.Substring(0, 1), 110, Teal, FontStyles.Bold);
            initial.name = "Initial";
            initial.alignment = TextAlignmentOptions.Center;
            return initial.rectTransform;
        }

        static TMP_Text Text(Transform parent, string content, int size, Color color, FontStyles style = FontStyles.Normal)
        {
            var text = MakeText(parent, content, size, TextAnchor.UpperLeft, 0);
            text.color = color;
            text.fontStyle = style;
            text.richText = false;
            text.raycastTarget = false;
            return text;
        }
    }
}
