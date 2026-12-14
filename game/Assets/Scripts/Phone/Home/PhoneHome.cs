using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Phone
{
    /// <summary>
    /// The phone's home screen, where the phone button opens (Mike, 2026-12-13): a tile for each
    /// app built so far, two to a row. The GDD's tabs (Wallet, Jobs, Messages, Pockets, Map,
    /// Calendar) join it as they're built. The top bar shows the day and the time.
    /// </summary>
    public sealed class PhoneHome : MonoBehaviour
    {
        /// <summary>An app on the home screen and what tapping it does.</summary>
        public readonly struct App
        {
            public readonly string Id, Name;
            public readonly Action Open;

            public App(string id, string name, Action open)
            {
                Id = id;
                Name = name;
                Open = open;
            }
        }

        const float TileSize = 260;

        PhoneFrame _frame;
        RectTransform _grid;
        Image _glow;

        /// <summary>The apps showing, by id, for tests.</summary>
        public IReadOnlyDictionary<string, Button> Tiles => _tiles;
        readonly Dictionary<string, Button> _tiles = new Dictionary<string, Button>();

        public bool Showing => _frame.Root.activeSelf;

        void Awake() => Build();

        /// <summary>
        /// Opens the phone on these apps, under <paramref name="title"/> (the day and time). A
        /// gold pulse rings <paramref name="pointAt"/>'s tile, for when someone has just told you
        /// to use it.
        /// </summary>
        public void Show(IEnumerable<App> apps, string title, string pointAt = null)
        {
            _frame.Title.text = title;
            ClearChildren(_grid);
            _tiles.Clear();
            _glow = null;
            foreach (var app in apps) MakeTile(app, app.Id == pointAt);
            _frame.Root.SetActive(true);
        }

        public void Hide() => _frame.Root.SetActive(false);

        void Update()
        {
            if (_glow != null && _glow.gameObject.activeInHierarchy)
                _glow.color = new Color(Gold.r, Gold.g, Gold.b, 0.55f + 0.45f * Mathf.Sin(Time.time * 5f));
        }

        void MakeTile(App app, bool pointedAt)
        {
            var cell = new GameObject(app.Name, typeof(RectTransform));
            cell.transform.SetParent(_grid, false);

            if (pointedAt)
            {
                _glow = MakeImage(cell.transform, "Glow", Gold);
                _glow.sprite = Rounded;
                _glow.type = Image.Type.Sliced;
                _glow.raycastTarget = false;
                Pin(_glow.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-TileSize / 2 - 14, -TileSize - 14), new Vector2(TileSize / 2 + 14, 14));
            }

            var tile = MakePanel(cell.transform, "Tile", ChoiceFill);
            Pin(tile.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-TileSize / 2, -TileSize), new Vector2(TileSize / 2, 0));
            var button = tile.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => app.Open());
            _tiles[app.Id] = button;

            // Until the app icons are drawn, a tile carries its app's initial.
            var initial = MakeText(tile.transform, app.Name.Substring(0, 1), 140, TextAnchor.MiddleCenter, 0);
            initial.color = Teal;
            initial.fontStyle = FontStyles.Bold;
            Stretch(initial.rectTransform);

            var label = MakeText(cell.transform, app.Name, 44, TextAnchor.UpperCenter, 0);
            label.color = Paper;
            NoWrap(label);
            Pin(label.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(0, 0), new Vector2(0, 70));
        }

        void Build()
        {
            _frame = PhoneFrame.Build(transform, "Phone Home Canvas", "", Hide);

            var grid = new GameObject("Apps", typeof(RectTransform), typeof(GridLayoutGroup));
            grid.transform.SetParent(_frame.App, false);
            _grid = (RectTransform)grid.transform;
            Stretch(_grid);
            _grid.offsetMax = new Vector2(0, -PhoneFrame.BarHeight);
            var layout = grid.GetComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(TileSize + 120, TileSize + 90);
            layout.spacing = new Vector2(24, 48);
            layout.padding = new RectOffset(40, 40, 80, 40);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 2;
        }
    }
}
