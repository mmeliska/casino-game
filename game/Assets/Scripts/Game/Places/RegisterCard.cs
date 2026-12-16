using System;
using Starflare.Phone;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Game
{
    /// <summary>
    /// Dot's register (A1.1), turned around for you to sign: your name, used from then on, and
    /// a box with Mr., Ms. and Prefer not to answer. Both are needed before you can sign.
    /// It's drawn in the phone's look (Mike, 2026-12-16): a navy card with faint bands and a
    /// red sweep, and glass tiles like the home screen's apps. The book's own picture stays
    /// behind it, and the lamplight on it takes the teal's place: brass edges and rules, and
    /// the ledger's paper where you write and tick.
    /// </summary>
    public sealed class RegisterCard : MonoBehaviour
    {
        const int NameLimit = 24;
        const float Inset = 56;
        const float TileHeight = 120;
        const float Roundness = 0.45f;
        const float CheckSide = 40;

        const string Picture = "motel_register";

        static readonly Color Cream = PhoneFrame.Cream;
        /// <summary>The lamplight on the key tags and the bell, in the teal's place.</summary>
        static readonly Color Line = new Color(0.9f, 0.7f, 0.4f);
        /// <summary>The register's page and the ink you write on it in.</summary>
        static readonly Color Page = new Color(0.94f, 0.89f, 0.77f);
        static readonly Color Ink = new Color(0.14f, 0.11f, 0.09f);
        static readonly Color Margin = new Color(0.72f, 0.25f, 0.22f, 0.6f);
        static readonly Color Faint = new Color(Cream.r, Cream.g, Cream.b, 0.45f);
        static readonly Color TileFill = new Color(0.05f, 0.07f, 0.075f, 0.92f);
        static readonly Color TileShine = new Color(Line.r, Line.g, Line.b, 0.06f);
        static readonly Color EdgeOn = new Color(Line.r, Line.g, Line.b, 0.85f);
        static readonly Color EdgeOff = new Color(Line.r, Line.g, Line.b, 0.35f);
        static readonly Color CornerColor = new Color(0.33f, 0.11f, 0.13f);
        static readonly Color Sweep = new Color(0.21f, 0.075f, 0.08f);

        static readonly (RegisterBox box, string label)[] Boxes =
        {
            (RegisterBox.Mr, "Mr."),
            (RegisterBox.Ms, "Ms."),
            (RegisterBox.PreferNotToAnswer, "Prefer not to answer"),
        };

        Action<string, RegisterBox> _onSigned;
        RegisterBox _box;

        GameObject _root;
        Image _plate;
        CoverFit _plateFit;
        TMP_InputField _name;
        Button _sign;
        Tile _signTile;
        TMP_Text _signLabel;
        readonly Tile[] _boxTiles = new Tile[Boxes.Length];
        readonly Image[] _boxTicks = new Image[Boxes.Length];
        readonly TMP_Text[] _boxLabels = new TMP_Text[Boxes.Length];

        /// <summary>A glass tile's parts that change as you fill the register in.</summary>
        readonly struct Tile
        {
            public readonly Image Fill, Edge, Corner;

            public Tile(Image fill, Image edge, Image corner)
            {
                Fill = fill;
                Edge = edge;
                Corner = corner;
            }
        }

        void Awake() => Build();

        /// <summary>Opens the book over its own picture, the one the arrival scene ends on.</summary>
        public void Show(Action<string, RegisterBox> onSigned)
        {
            _onSigned = onSigned;
            _box = RegisterBox.Unticked;
            _name.text = "";
            _plateFit.Show(_plate, Art.Insert(Picture), 0.5f);
            _root.SetActive(true);
            Refresh();
        }

        void Tick(RegisterBox box)
        {
            _box = box;
            Refresh();
        }

        void Refresh()
        {
            for (int i = 0; i < Boxes.Length; i++)
            {
                bool ticked = Boxes[i].box == _box;
                _boxTiles[i].Edge.color = ticked ? EdgeOn : EdgeOff;
                _boxTiles[i].Corner.enabled = ticked;
                _boxTicks[i].enabled = ticked;
                _boxLabels[i].color = ticked ? Cream : new Color(Cream.r, Cream.g, Cream.b, 0.75f);
                _boxLabels[i].fontStyle = ticked ? FontStyles.Bold : FontStyles.Normal;
            }
            bool ready = _name.text.Trim().Length > 0 && _box != RegisterBox.Unticked;
            _sign.interactable = ready;
            _signTile.Fill.color = ready ? PhoneFrame.Red : TileFill;
            _signTile.Edge.color = ready ? new Color(Cream.r, Cream.g, Cream.b, 0.85f) : EdgeOff;
            _signLabel.color = ready ? Cream : Faint;
        }

        void Sign()
        {
            _root.SetActive(false);
            var done = _onSigned;
            _onSigned = null;
            done?.Invoke(_name.text.Trim(), _box);
        }

        void Build()
        {
            var canvas = MakeCanvas(transform, "Register Canvas", 12);
            _root = canvas.gameObject;

            var backdrop = MakeImage(canvas.transform, "Backdrop", Color.black);
            Stretch(backdrop.rectTransform);
            _plate = MakeImage(backdrop.transform, "Plate", Color.white);
            _plate.raycastTarget = false;
            _plateFit = _plate.gameObject.AddComponent<CoverFit>();
            var shade = MakeImage(backdrop.transform, "Shade", new Color(0.04f, 0.02f, 0f, 0.5f));
            Stretch(shade.rectTransform);

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)safe.transform);

            var card = BuildCard(safe.transform);

            var columnGo = new GameObject("Column", typeof(RectTransform));
            columnGo.transform.SetParent(card, false);
            var column = AddVertical(columnGo, 20, new RectOffset());
            Stretch(column);

            var title = MakeText(column, "SLACK WATER MOTEL", 48, TextAnchor.MiddleCenter, 64);
            title.color = Cream;
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 8;
            NoWrap(title);
            MakeSubtitle(column, "GUEST REGISTER");

            MakeHeading(column, "Name");
            _name = MakeNameField(column);

            MakeHeading(column, "Tick one");
            var row = MakeRow(column, "Boxes");
            row.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
            var rowLayout = row.GetComponent<LayoutElement>();
            rowLayout.minHeight = rowLayout.preferredHeight = TileHeight;
            rowLayout.flexibleHeight = 0;
            for (int i = 0; i < Boxes.Length; i++)
            {
                var box = Boxes[i].box;
                MakeBox(row, i, Boxes[i].label, () => Tick(box));
            }

            var spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(column, false);
            var spacerLayout = spacer.GetComponent<LayoutElement>();
            spacerLayout.minHeight = 16;
            spacerLayout.flexibleHeight = 1;

            _sign = MakeSign(column);

            var cardEdge = MakeImage(card, "Edge", EdgeOn);
            cardEdge.sprite = RoundedFrame;
            cardEdge.type = Image.Type.Sliced;
            cardEdge.pixelsPerUnitMultiplier = Roundness;
            cardEdge.raycastTarget = false;
            Stretch(cardEdge.rectTransform);

            OnTurn(canvas, landscape =>
            {
                // Landscape is only 1080 tall, so the card goes wider and trims its margins.
                var centre = new Vector2(0.5f, 0.5f);
                if (landscape) Pin(card, centre, centre, new Vector2(-560, -500), new Vector2(560, 500));
                else Pin(card, centre, centre, new Vector2(-470, -410), new Vector2(470, 650));
                int margin = landscape ? 36 : (int)Inset;
                column.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Inset, (int)Inset, margin, margin);
            });
            _root.SetActive(false);
        }

        /// <summary>
        /// The card, like the phone's home screen: navy, clipped to its rounded shape, with two
        /// faint diagonal bands and a sweep of dark red across its bottom-right corner.
        /// </summary>
        static RectTransform BuildCard(Transform parent)
        {
            var card = MakeImage(parent, "Card", PhoneFrame.Navy);
            card.sprite = Rounded;
            card.type = Image.Type.Sliced;
            card.pixelsPerUnitMultiplier = Roundness;
            card.gameObject.AddComponent<Mask>();

            foreach (var (name, offset) in new[] { ("Band", -0.15f), ("Band Low", 0.25f) })
            {
                var band = MakeImage(card.transform, name, new Color(Line.r, Line.g, Line.b, 0.035f));
                band.raycastTarget = false;
                band.rectTransform.anchorMin = band.rectTransform.anchorMax = new Vector2(0.5f + offset, 0.5f - offset);
                band.rectTransform.sizeDelta = new Vector2(3000, 200);
                band.rectTransform.localEulerAngles = new Vector3(0, 0, 42);
            }
            // The lamp's warmth, fading down from the top of the card.
            var glow = MakeImage(card.transform, "Lamplight", new Color(Line.r, Line.g, Line.b, 0.1f));
            glow.sprite = Fade;
            glow.raycastTarget = false;
            Pin(glow.rectTransform, new Vector2(0, 0.45f), Vector2.one, Vector2.zero, Vector2.zero);
            var sweep = MakeImage(card.transform, "Sweep", Sweep);
            sweep.raycastTarget = false;
            sweep.rectTransform.anchorMin = sweep.rectTransform.anchorMax = new Vector2(1, 0);
            sweep.rectTransform.sizeDelta = new Vector2(3000, 400);
            sweep.rectTransform.anchoredPosition = Vector2.zero;
            sweep.rectTransform.localEulerAngles = new Vector3(0, 0, 42);
            return card.rectTransform;
        }

        /// <summary>The subtitle between two teal rules, each stepping down toward it, as round the phone's spade.</summary>
        static void MakeSubtitle(Transform parent, string words)
        {
            var holder = new GameObject("Subtitle", typeof(RectTransform), typeof(LayoutElement));
            holder.transform.SetParent(parent, false);
            holder.GetComponent<LayoutElement>().preferredHeight = 64;

            var text = MakeText(holder.transform, words, 28, TextAnchor.MiddleCenter, 0);
            text.color = Line;
            text.fontStyle = FontStyles.Bold;
            text.characterSpacing = 12;
            NoWrap(text);
            Stretch(text.rectTransform);

            float gap = text.GetPreferredValues(words).x / 2 + 36;
            var rule = new Color(Line.r, Line.g, Line.b, 0.8f);
            foreach (int side in new[] { -1, 1 })
            {
                var line = MakeImage(holder.transform, side < 0 ? "Rule Left" : "Rule Right", rule);
                line.raycastTarget = false;
                var r = line.rectTransform;
                r.anchorMin = new Vector2(side < 0 ? 0 : 0.5f, 0.5f);
                r.anchorMax = new Vector2(side < 0 ? 0.5f : 1, 0.5f);
                r.offsetMin = new Vector2(side < 0 ? 0 : gap, 12.5f);
                r.offsetMax = new Vector2(side < 0 ? -gap : 0, 15.5f);
                var step = MakeImage(holder.transform, side < 0 ? "Notch Left" : "Notch Right", rule);
                step.raycastTarget = false;
                var n = step.rectTransform;
                n.anchorMin = n.anchorMax = new Vector2(0.5f, 0.5f);
                n.sizeDelta = new Vector2(40, 3);
                n.anchoredPosition = new Vector2(side * (gap - 14), 0);
                n.localEulerAngles = new Vector3(0, 0, side * 45);
            }
        }

        static void MakeHeading(Transform parent, string words)
        {
            var heading = MakeText(parent, words.ToUpperInvariant(), 28, TextAnchor.LowerLeft, 56);
            heading.color = Line;
            heading.fontStyle = FontStyles.Bold;
            heading.characterSpacing = 6;
        }

        /// <summary>
        /// A glass tile like an app on the phone's home screen: dark, a faint shine at its top,
        /// a pale teal edge and a red corner at its foot (hidden until it's wanted).
        /// </summary>
        static Tile MakeTile(Transform parent, string name)
        {
            var fill = MakeImage(parent, name, TileFill);
            fill.sprite = Rounded;
            fill.type = Image.Type.Sliced;
            fill.pixelsPerUnitMultiplier = Roundness * 1.4f;
            fill.gameObject.AddComponent<Mask>();
            var layout = fill.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = layout.preferredHeight = TileHeight;
            layout.flexibleWidth = 1;
            layout.flexibleHeight = 0;

            var shine = MakeImage(fill.transform, "Shine", TileShine);
            shine.sprite = Fade;
            shine.raycastTarget = false;
            Pin(shine.rectTransform, new Vector2(0, 0.4f), Vector2.one, Vector2.zero, Vector2.zero);
            var corner = MakeImage(fill.transform, "Corner", CornerColor);
            corner.raycastTarget = false;
            corner.rectTransform.anchorMin = corner.rectTransform.anchorMax = new Vector2(1, 0);
            corner.rectTransform.sizeDelta = Vector2.one * 50 * 2 / Mathf.Sqrt(2);
            corner.rectTransform.anchoredPosition = Vector2.zero;
            corner.rectTransform.localEulerAngles = new Vector3(0, 0, 45);
            corner.enabled = false;
            var edge = MakeImage(fill.transform, "Edge", EdgeOff);
            edge.sprite = RoundedFrame;
            edge.type = Image.Type.Sliced;
            edge.pixelsPerUnitMultiplier = Roundness * 1.4f;
            edge.raycastTarget = false;
            Stretch(edge.rectTransform);
            return new Tile(fill, edge, corner);
        }

        /// <summary>One of the boxes: a glass tile that lights up, with a tick and the red corner, when it's the one ticked.</summary>
        void MakeBox(Transform parent, int index, string label, UnityAction onClick)
        {
            var tile = MakeTile(parent, label + " Box");
            Pressable(tile.Fill.gameObject.AddComponent<Button>(), tile.Fill).onClick.AddListener(onClick);

            // A square of the ledger's paper at the tile's left, ticked in ink.
            var square = MakeImage(tile.Fill.transform, "Square", Page);
            square.sprite = Rounded;
            square.type = Image.Type.Sliced;
            square.pixelsPerUnitMultiplier = 3;
            square.raycastTarget = false;
            square.rectTransform.anchorMin = square.rectTransform.anchorMax = new Vector2(0, 0.5f);
            square.rectTransform.sizeDelta = new Vector2(CheckSide, CheckSide);
            square.rectTransform.anchoredPosition = new Vector2(20 + CheckSide / 2, 0);
            var tick = MakeImage(square.transform, "Tick", Ink);
            tick.sprite = Glyphs.Tick;
            tick.raycastTarget = false;
            Stretch(tick.rectTransform);
            tick.rectTransform.offsetMin = new Vector2(2, 2);
            tick.rectTransform.offsetMax = new Vector2(-2, -2);

            var text = MakeText(tile.Fill.transform, label, 32, TextAnchor.MiddleCenter, 0);
            Stretch(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(28 + CheckSide, 0);
            text.rectTransform.offsetMax = new Vector2(-14, 0);

            _boxTiles[index] = tile;
            _boxTicks[index] = tick;
            _boxLabels[index] = text;
        }

        /// <summary>The way on: dark glass until the register's filled in, then card-suit red.</summary>
        Button MakeSign(Transform parent)
        {
            _signTile = MakeTile(parent, "Sign Button");
            var button = Pressable(_signTile.Fill.gameObject.AddComponent<Button>(), _signTile.Fill);
            button.onClick.AddListener(Sign);
            _signLabel = MakeText(_signTile.Fill.transform, "SIGN", 40, TextAnchor.MiddleCenter, 0);
            _signLabel.fontStyle = FontStyles.Bold;
            _signLabel.characterSpacing = 10;
            Stretch(_signLabel.rectTransform);
            return button;
        }

        /// <summary>
        /// Darkens a little under your finger and nothing else: Refresh colours the tile itself,
        /// so a sign that can't be pressed yet isn't greyed twice.
        /// </summary>
        static Button Pressable(Button button, Graphic target)
        {
            button.targetGraphic = target;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = button.colors;
            colors.normalColor = colors.highlightedColor = colors.selectedColor = colors.disabledColor = Color.white;
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            return button;
        }

        TMP_InputField MakeNameField(Transform parent)
        {
            // A strip of the ledger's page: a red margin, a ruled line to write on, and ink.
            var tile = MakeTile(parent, "Name Field");
            tile.Fill.color = Page;
            tile.Edge.color = EdgeOn;
            Destroy(tile.Fill.transform.Find("Shine").gameObject);
            var margin = MakeImage(tile.Fill.transform, "Margin", Margin);
            margin.raycastTarget = false;
            Pin(margin.rectTransform, Vector2.zero, Vector2.up, new Vector2(84, 0), new Vector2(86, 0));
            var ruled = MakeImage(tile.Fill.transform, "Ruled Line", new Color(0.35f, 0.45f, 0.6f, 0.35f));
            ruled.raycastTarget = false;
            Pin(ruled.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(0, 28), new Vector2(0, 30));

            // The text area clips the typed line and the caret inside the field's margins.
            var area = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
            area.transform.SetParent(tile.Fill.transform, false);
            var areaRect = (RectTransform)area.transform;
            Stretch(areaRect);
            areaRect.offsetMin = new Vector2(108, 0);
            areaRect.offsetMax = new Vector2(-36, 0);

            var text = MakeText(areaRect, "", 48, TextAnchor.MiddleLeft, 0);
            text.color = Ink;
            text.richText = false;
            NoWrap(text);
            Stretch(text.rectTransform);

            var placeholder = MakeText(areaRect, "Your name", 48, TextAnchor.MiddleLeft, 0);
            placeholder.color = new Color(Ink.r, Ink.g, Ink.b, 0.4f);
            placeholder.fontStyle = FontStyles.Italic;
            Stretch(placeholder.rectTransform);

            var input = tile.Fill.gameObject.AddComponent<TMP_InputField>();
            input.targetGraphic = tile.Fill;
            input.textViewport = areaRect;
            input.textComponent = text;
            input.placeholder = placeholder;
            input.characterLimit = NameLimit;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.customCaretColor = true;
            input.caretColor = Ink;
            input.caretWidth = 3;
            input.selectionColor = new Color(Line.r, Line.g, Line.b, 0.35f);
            var colors = input.colors;
            colors.normalColor = colors.highlightedColor = colors.pressedColor = colors.selectedColor = Color.white;
            input.colors = colors;
            input.onValueChanged.AddListener(_ => Refresh());
            return input;
        }
    }
}
