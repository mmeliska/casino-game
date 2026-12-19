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
    /// The phone's home screen, where the phone button opens (Mike, 2026-12-13), laid out like
    /// Mike's third mockup (2026-12-16, `Images/Phone/home_mockup_3.png`): a navy screen with
    /// faint diagonal bands and a sweep of dark red across its bottom-right corner, a red spade
    /// between notched teal rules at the top, a dark glass tile for each of the GDD's apps with a
    /// pale teal edge and a red corner, its inked icon over its name, and a close button at the
    /// foot. (The apps have none: Back brings you here, Mike, 2026-12-18.) Two tiles to a row in portrait, four in
    /// landscape. (A picture can still be passed in as the background.)
    /// </summary>
    public sealed class PhoneHome : MonoBehaviour
    {
        /// <summary>
        /// An app on the home screen, its icon (null until drawn: its initial stands in) and what
        /// tapping it does. An app not built yet has no <see cref="Open"/>: its tile shows, and a tap
        /// does nothing (Mike, 2026-12-16).
        /// </summary>
        public readonly struct App
        {
            public readonly string Id, Name;
            public readonly Sprite Icon;
            public readonly Action Open;

            /// <summary>The count on its tile's corner, such as unread texts; none at 0.</summary>
            public readonly int Count;

            public App(string id, string name, Action open = null, Sprite icon = null, int count = 0)
            {
                Count = count;
                Id = id;
                Name = name;
                Open = open;
                Icon = icon;
            }
        }

        // Landscape is short, so its header and footer shrink to fit two rows of tiles.
        const float HeaderHeight = 150, FooterHeight = 170, LandscapeHeader = 100, LandscapeFooter = 110;
        // A tile is the app's icon over its name, the name LabelHeight tall at its foot.
        static readonly Vector2 PortraitTile = new Vector2(310, 270), LandscapeTile = new Vector2(270, 240);
        const float LabelHeight = 62;
        static readonly Color TileFill = new Color(0.04f, 0.075f, 0.08f, 0.92f);
        static readonly Color TileShine = new Color(PhoneFrame.Line.r, PhoneFrame.Line.g, PhoneFrame.Line.b, 0.06f);
        static readonly Color TileEdge = new Color(PhoneFrame.Line.r, PhoneFrame.Line.g, PhoneFrame.Line.b, 0.85f);
        static readonly Color CornerColor = new Color(0.33f, 0.11f, 0.13f);
        const float CornerReach = 80;
        static readonly Color Sweep = new Color(0.21f, 0.075f, 0.08f);
        const float SweepReach = 300;
        static readonly Color RuleColor = new Color(PhoneFrame.Line.r, PhoneFrame.Line.g, PhoneFrame.Line.b, 0.8f);

        PhoneFrame _frame;
        RectTransform _grid, _header, _footer;
        Vector2 _tile;
        float _fittedHeight;
        GridLayoutGroup _layout;
        Image _glow, _wallpaper, _dim;
        CoverFit _wallpaperFit;

        /// <summary>The apps showing, by id, for tests.</summary>
        public IReadOnlyDictionary<string, Button> Tiles => _tiles;
        readonly Dictionary<string, Button> _tiles = new Dictionary<string, Button>();

        /// <summary>The status bar's day and time, for tests.</summary>
        public string Clock => _frame.Clock.text;

        public bool Showing => _frame.Root.activeSelf;

        void Awake() => Build();

        /// <summary>
        /// Opens the phone on these apps, the status bar showing <paramref name="clock"/> (the day
        /// and time), over <paramref name="wallpaper"/> if one is given, else the plain screen. A gold pulse rings
        /// <paramref name="pointAt"/>'s tile, for when someone has just told you to use it.
        /// </summary>
        public void Show(IEnumerable<App> apps, string clock, string pointAt = null, Sprite wallpaper = null)
        {
            _frame.Clock.text = clock;
            _wallpaperFit.Show(_wallpaper, wallpaper, 0.4f);
            _dim.enabled = wallpaper != null;
            ClearChildren(_grid);
            _tiles.Clear();
            _glow = null;
            foreach (var app in apps) MakeTile(app, app.Id == pointAt);
            Fit();
            _frame.Root.SetActive(true);
        }

        public void Hide() => _frame.Root.SetActive(false);

        void Update()
        {
            if (!Mathf.Approximately(_grid.rect.height, _fittedHeight)) Fit();
            if (_glow != null && _glow.gameObject.activeInHierarchy)
                _glow.color = new Color(Gold.r, Gold.g, Gold.b, 0.55f + 0.45f * Mathf.Sin(Time.time * 5f));
        }

        void MakeTile(App app, bool pointedAt)
        {
            // The whole cell is the tap target.
            var cell = MakeImage(_grid, app.Name, Color.clear);
            var button = cell.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => app.Open?.Invoke());
            _tiles[app.Id] = button;

            if (pointedAt)
            {
                _glow = MakeImage(cell.transform, "Glow", Gold);
                _glow.sprite = Rounded;
                _glow.type = Image.Type.Sliced;
                _glow.pixelsPerUnitMultiplier = 0.45f;
                _glow.raycastTarget = false;
                Stretch(_glow.rectTransform);
                _glow.rectTransform.offsetMin = new Vector2(-12, -12);
                _glow.rectTransform.offsetMax = new Vector2(12, 12);
            }

            // Dark glass with a pale teal edge and a red corner at its foot, clipped to its shape.
            var tile = MakeImage(cell.transform, "Tile", TileFill);
            tile.sprite = Rounded;
            tile.type = Image.Type.Sliced;
            tile.pixelsPerUnitMultiplier = 0.45f;
            tile.raycastTarget = false;
            Stretch(tile.rectTransform);
            tile.gameObject.AddComponent<Mask>();
            var shine = MakeImage(tile.transform, "Shine", TileShine);
            shine.sprite = Fade;
            shine.raycastTarget = false;
            Pin(shine.rectTransform, new Vector2(0, 0.4f), Vector2.one, Vector2.zero, Vector2.zero);
            var corner = MakeImage(tile.transform, "Corner", CornerColor);
            corner.raycastTarget = false;
            corner.rectTransform.anchorMin = corner.rectTransform.anchorMax = new Vector2(1, 0);
            corner.rectTransform.sizeDelta = Vector2.one * CornerReach * 2 / Mathf.Sqrt(2);
            corner.rectTransform.anchoredPosition = Vector2.zero;
            corner.rectTransform.localEulerAngles = new Vector3(0, 0, 45);
            var edge = MakeImage(cell.transform, "Edge", TileEdge);
            edge.sprite = RoundedFrame;
            edge.type = Image.Type.Sliced;
            edge.pixelsPerUnitMultiplier = 0.45f;
            edge.raycastTarget = false;
            Stretch(edge.rectTransform);

            // The icon fills the tile above the name and may stand a little over its top edge, as
            // in the mockup; until it's drawn, the app's initial.
            if (app.Icon != null)
            {
                var icon = MakeImage(cell.transform, "Icon", Color.white);
                icon.sprite = app.Icon;
                icon.preserveAspect = true;
                icon.raycastTarget = false;
                Pin(icon.rectTransform, Vector2.zero, Vector2.one, new Vector2(10, LabelHeight), new Vector2(-10, 12));
            }
            else
            {
                var initial = MakeText(cell.transform, app.Name.Substring(0, 1), 110, TextAnchor.MiddleCenter, 0);
                initial.name = "Initial";
                initial.color = PhoneFrame.Line;
                initial.fontStyle = FontStyles.Bold;
                Pin(initial.rectTransform, Vector2.zero, Vector2.one, new Vector2(0, LabelHeight), Vector2.zero);
            }

            var label = MakeText(cell.transform, app.Name, 42, TextAnchor.MiddleCenter, 0);
            label.name = "Label";
            label.color = PhoneFrame.Cream;
            NoWrap(label);
            Pin(label.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(0, 6), new Vector2(0, LabelHeight));

            if (app.Count > 0) CountBadge.Make(cell.transform, 64).OnTopRight(24).Show(app.Count);
        }

        void Build()
        {
            _frame = PhoneFrame.Build(transform, "Phone Home Canvas", "", Hide, appBar: false);

            // The background fills the whole screen, under the status bar too: the screen's dark
            // with a faint teal glow fading down from the top, or a wallpaper picture, darkened so
            // the tiles stand out.
            var wallpaper = new GameObject("Wallpaper", typeof(RectTransform), typeof(RectMask2D));
            wallpaper.transform.SetParent(_frame.Screen, false);
            wallpaper.transform.SetAsFirstSibling();
            Stretch((RectTransform)wallpaper.transform);
            // Broad, faint diagonal bands, parallel to the red sweep.
            foreach (var (name, offset) in new[] { ("Band", -0.15f), ("Band Low", 0.25f) })
            {
                var band = MakeImage(wallpaper.transform, name, new Color(PhoneFrame.Line.r, PhoneFrame.Line.g, PhoneFrame.Line.b, 0.035f));
                band.raycastTarget = false;
                band.rectTransform.anchorMin = band.rectTransform.anchorMax = new Vector2(0.5f + offset, 0.5f - offset);
                band.rectTransform.sizeDelta = new Vector2(4000, 260);
                band.rectTransform.localEulerAngles = new Vector3(0, 0, 42);
            }
            // A sweep of dark red across the bottom-right corner, its edge rising to the right.
            var sweep = MakeImage(wallpaper.transform, "Sweep", Sweep);
            sweep.raycastTarget = false;
            sweep.rectTransform.anchorMin = sweep.rectTransform.anchorMax = new Vector2(1, 0);
            sweep.rectTransform.sizeDelta = new Vector2(4000, 2 * SweepReach);
            sweep.rectTransform.anchoredPosition = Vector2.zero;
            sweep.rectTransform.localEulerAngles = new Vector3(0, 0, 42);
            _wallpaper = MakeImage(wallpaper.transform, "Picture", new Color(0.6f, 0.6f, 0.62f));
            _wallpaper.raycastTarget = false;
            _wallpaperFit = _wallpaper.gameObject.AddComponent<CoverFit>();
            _dim = MakeImage(wallpaper.transform, "Dim", new Color(0f, 0.02f, 0.03f, 0.55f));
            _dim.raycastTarget = false;
            Stretch(_dim.rectTransform);

            BuildHeader();
            BuildFooter();

            var grid = new GameObject("Apps", typeof(RectTransform), typeof(GridLayoutGroup));
            grid.transform.SetParent(_frame.App, false);
            _grid = (RectTransform)grid.transform;
            Stretch(_grid);
            _layout = grid.GetComponent<GridLayoutGroup>();
            _layout.padding = new RectOffset(40, 40, 10, 10);
            // The tiles sit midway between the spade and the close button (Mike, 2026-12-16).
            _layout.childAlignment = TextAnchor.MiddleCenter;
            _layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;

            OnTurn(_frame.Root.GetComponent<Canvas>(), landscape =>
            {
                _tile = landscape ? LandscapeTile : PortraitTile;
                _layout.constraintCount = landscape ? 4 : 2;
                _layout.spacing = landscape ? new Vector2(30, 30) : new Vector2(40, 34);
                float header = landscape ? LandscapeHeader : HeaderHeight, footer = landscape ? LandscapeFooter : FooterHeight;
                Pin(_header, Vector2.up, Vector2.one, new Vector2(0, -header), Vector2.zero);
                Pin(_footer, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, footer));
                _grid.offsetMin = new Vector2(0, footer);
                _grid.offsetMax = new Vector2(0, -header);
                Fit();
            });
        }

        /// <summary>
        /// Tiles at their full size if the rows fit between the spade and the close button,
        /// else shrunk to fit: eight apps are four rows in portrait, too tall for a 16:9 phone.
        /// </summary>
        void Fit()
        {
            _fittedHeight = _grid.rect.height;
            // The last opening's tiles linger, switched off, until the end of the frame.
            int tiles = 0;
            foreach (Transform child in _grid)
                if (child.gameObject.activeSelf) tiles++;
            int rows = Mathf.Max(1, Mathf.CeilToInt(tiles / (float)_layout.constraintCount));
            float room = _fittedHeight - _layout.padding.vertical - (rows - 1) * _layout.spacing.y;
            float scale = room > 0 ? Mathf.Min(1f, room / rows / _tile.y) : 1f;
            _layout.cellSize = _tile * scale;
        }

        /// <summary>The coral spade between two teal rules, under the status bar.</summary>
        void BuildHeader()
        {
            var header = new GameObject("Header", typeof(RectTransform));
            header.transform.SetParent(_frame.App, false);
            _header = (RectTransform)header.transform;

            var spade = MakeText(header.transform, "♠", 140, TextAnchor.MiddleCenter, 0);
            spade.color = PhoneFrame.Red;
            Stretch(spade.rectTransform);
            Rules(header.transform, 110, notched: true);
        }

        /// <summary>The close button between two teal rules, at the foot where a phone has its page dots.</summary>
        void BuildFooter()
        {
            var footer = new GameObject("Footer", typeof(RectTransform));
            footer.transform.SetParent(_frame.App, false);
            _footer = (RectTransform)footer.transform;

            var close = MakeIconButton(footer.transform, "Close Button", CloseGlyph, Hide);
            var closeRect = (RectTransform)close.transform;
            closeRect.anchorMin = closeRect.anchorMax = new Vector2(0.5f, 0.5f);
            closeRect.anchoredPosition = Vector2.zero;
            close.transform.Find("Edge").GetComponent<Image>().color = RuleColor;
            Rules(footer.transform, 100);
        }

        /// <summary>
        /// A teal rule either side of the middle, <paramref name="gap"/> clear of it; notched, each
        /// rule's inner end steps down toward the middle, as round the spade in the mockup.
        /// </summary>
        static void Rules(Transform parent, float gap, bool notched = false)
        {
            foreach (int side in new[] { -1, 1 })
            {
                var rule = MakeImage(parent, side < 0 ? "Rule Left" : "Rule Right", RuleColor);
                rule.raycastTarget = false;
                var r = rule.rectTransform;
                r.anchorMin = new Vector2(side < 0 ? 0.1f : 0.5f, 0.5f);
                r.anchorMax = new Vector2(side < 0 ? 0.5f : 0.9f, 0.5f);
                r.offsetMin = new Vector2(side < 0 ? 0 : gap, -1.5f);
                r.offsetMax = new Vector2(side < 0 ? -gap : 0, 1.5f);
                if (!notched) continue;
                var step = MakeImage(parent, side < 0 ? "Notch Left" : "Notch Right", RuleColor);
                step.raycastTarget = false;
                var n = step.rectTransform;
                n.anchorMin = n.anchorMax = new Vector2(0.5f, 0.5f);
                n.sizeDelta = new Vector2(40, 3);
                n.anchoredPosition = new Vector2(side * (gap - 14), -14);
                n.localEulerAngles = new Vector3(0, 0, side * 45);
            }
        }
    }
}
