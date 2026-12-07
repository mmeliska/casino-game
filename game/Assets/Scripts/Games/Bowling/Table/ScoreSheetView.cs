using System.Collections.Generic;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Bowling
{
    /// <summary>
    /// One bowler's line on the scoresheet: the name, ten boxes with the marks and the running
    /// totals, and the score so far in a bigger box at the end, as blackjack's hand windows hold
    /// their totals. The same strip in portrait and landscape. Dark, like the mock-up: the kit's
    /// glass boxes with paper figures (the look pass, phase 6; Mike, 2026-12-06; it was a cream
    /// paper sheet, Mike, 2026-11-24); the frame being bowled is edged in gold, as blackjack
    /// edges the hand in play. Clearer in phase 7c (Mike, 2026-12-07): a row of frame numbers
    /// over the boxes (<see cref="Numbers"/>), each frame's marks big along its top and the
    /// running score under them, and beside your total a box of the pins left.
    /// </summary>
    public sealed class ScoreSheetView : MonoBehaviour
    {
        /// <summary>The columns every row of the sheet shares, so the numbers sit over their frames.</summary>
        const float NameWidth = 120, ScoreWidth = 112, PinsWidth = 96, Spacing = 3, BoxHeight = 84, NumbersHeight = 26;

        TMP_Text _name, _total;
        Image _totalEdge;
        PinsLeft _pins;
        readonly List<TMP_Text> _marks = new List<TMP_Text>(), _totals = new List<TMP_Text>();
        readonly List<Image> _edges = new List<Image>();

        /// <summary>A box's fill and its figures: paper on the kit's dark glass, light on dark.</summary>
        public static readonly Color Box = ChoiceFill, Figures = Paper;

        /// <summary>A row with the sheet's columns: the name, ten frames, the score, the pins.</summary>
        static RectTransform SheetRow(Transform parent, string name, float height)
        {
            var row = MakeRow(parent, name);
            var element = row.GetComponent<LayoutElement>();
            element.preferredHeight = element.minHeight = height;
            element.flexibleHeight = 0;
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.spacing = Spacing;
            group.childForceExpandHeight = true;
            // Only the frames take the slack, so every row's columns line up.
            group.childForceExpandWidth = false;
            return row;
        }

        static float FrameShare(int i) => i == ScoreSheet.Frames - 1 ? 1.4f : 1;

        /// <summary>The frame numbers, 1 to 10, over the sheets' boxes (phase 7c).</summary>
        public static RectTransform Numbers(Transform parent)
        {
            var row = SheetRow(parent, "Frame Numbers", NumbersHeight);
            Space(row, NameWidth);
            for (int i = 0; i < ScoreSheet.Frames; i++)
            {
                var number = MakeText(row, (i + 1).ToString(), 22, TextAnchor.MiddleCenter, 0);
                number.name = $"Number {i + 1}";
                number.color = GlassBar.Label;
                NoWrap(number);
                var size = number.gameObject.AddComponent<LayoutElement>();
                size.flexibleWidth = FrameShare(i);
                size.minWidth = size.preferredWidth = 0;
            }
            Space(row, ScoreWidth);
            Space(row, PinsWidth);
            return row;
        }

        static void Space(Transform row, float width)
        {
            var gap = new GameObject("Space", typeof(RectTransform), typeof(LayoutElement));
            gap.transform.SetParent(row, false);
            var size = gap.GetComponent<LayoutElement>();
            size.preferredWidth = size.minWidth = width;
            size.flexibleWidth = 0;
        }

        /// <summary>A bowler's line; with <paramref name="pins"/>, the box of pins left beside the total (yours), else the space it takes.</summary>
        public static ScoreSheetView Make(Transform parent, string name, bool pins = false)
        {
            var row = SheetRow(parent, name, BoxHeight);
            var view = row.gameObject.AddComponent<ScoreSheetView>();
            view._name = Cell(row, "Name", 30, NameWidth, TextAnchor.MiddleLeft);
            for (int i = 0; i < ScoreSheet.Frames; i++)
            {
                var box = MakePanel(row, $"Frame {i + 1}", Box);
                box.raycastTarget = false;
                var boxSize = box.gameObject.AddComponent<LayoutElement>();
                boxSize.flexibleWidth = FrameShare(i);
                boxSize.minWidth = boxSize.preferredWidth = 0;
                // The balls' marks big along the top, not crowded into a corner.
                var marks = MakeText(box.transform, "", 34, TextAnchor.MiddleCenter, 0);
                marks.name = "Marks";
                NoWrap(marks);
                marks.color = Figures;
                marks.fontStyle = FontStyles.Bold;
                marks.enableAutoSizing = true;
                marks.fontSizeMin = 18;
                marks.fontSizeMax = 34;
                Pin(marks.rectTransform, new Vector2(0, 0.5f), Vector2.one, new Vector2(3, 0), new Vector2(-3, -2));
                // A thin rule under the marks, as on a sheet.
                var rule = MakeImage(box.transform, "Rule", new Color(Paper.r, Paper.g, Paper.b, 0.25f));
                rule.raycastTarget = false;
                Pin(rule.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(5, -1), new Vector2(-5, 1));
                var total = MakeText(box.transform, "", 32, TextAnchor.MiddleCenter, 0);
                total.name = "Total";
                NoWrap(total);
                total.color = Figures;
                total.fontStyle = FontStyles.Bold;
                total.enableAutoSizing = true;
                total.fontSizeMin = 18;
                total.fontSizeMax = 32;
                Pin(total.rectTransform, Vector2.zero, new Vector2(1, 0.5f), new Vector2(0, 2), new Vector2(0, 0));
                view._edges.Add(box.transform.Find("Edge").GetComponent<Image>());
                view._marks.Add(marks);
                view._totals.Add(total);
            }
            // The score, big, in a box of its own at the end of the row.
            var scoreBox = MakePanel(row, "Score Box", Box);
            scoreBox.raycastTarget = false;
            var scoreSize = scoreBox.gameObject.AddComponent<LayoutElement>();
            scoreSize.preferredWidth = scoreSize.minWidth = 112;
            scoreSize.flexibleWidth = 0;
            view._totalEdge = scoreBox.transform.Find("Edge").GetComponent<Image>();
            view._total = MakeText(scoreBox.transform, "", 44, TextAnchor.MiddleCenter, 0);
            view._total.name = "Score";
            Stretch(view._total.rectTransform);
            NoWrap(view._total);
            view._total.color = Figures;
            view._total.fontStyle = FontStyles.Bold;
            view._total.enableAutoSizing = true;
            view._total.fontSizeMin = 24;
            view._total.fontSizeMax = 44;

            // The pins left (Mike, 2026-12-07): yours only; the other line keeps its space so the columns hold.
            if (pins)
            {
                var pinsBox = MakePanel(row, "Pins Box", Box);
                pinsBox.raycastTarget = false;
                var pinsSize = pinsBox.gameObject.AddComponent<LayoutElement>();
                pinsSize.preferredWidth = pinsSize.minWidth = PinsWidth;
                pinsSize.flexibleWidth = 0;
                var pinsGo = new GameObject("Pins Left", typeof(RectTransform), typeof(CanvasRenderer), typeof(PinsLeft));
                pinsGo.transform.SetParent(pinsBox.transform, false);
                view._pins = pinsGo.GetComponent<PinsLeft>();
                view._pins.raycastTarget = false;
                Pin(view._pins.rectTransform, Vector2.zero, Vector2.one, new Vector2(8, 8), new Vector2(-8, -8));
                view._pins.Show(null);
            }
            else Space(row, PinsWidth);
            return view;
        }

        /// <summary>The pins standing now, in the box beside the total (yours only).</summary>
        public void ShowPins(PinDeck deck)
        {
            if (_pins != null) _pins.Show(deck);
        }

        static TMP_Text Cell(Transform row, string name, int size, float width, TextAnchor anchor)
        {
            var text = MakeText(row, "", size, anchor, 0);
            text.name = name;
            NoWrap(text);
            var layout = text.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = layout.minWidth = width;
            layout.flexibleWidth = 0;
            return text;
        }

        /// <summary>Shows a sheet under a name; the frame being bowled lights up when it's their turn.</summary>
        public void Show(string who, ScoreSheet sheet, bool up)
        {
            gameObject.SetActive(true);
            _name.text = who;
            _name.color = up ? Gold : Paper;
            for (int f = 1; f <= ScoreSheet.Frames; f++)
            {
                var frame = sheet.FrameList[f - 1];
                var marks = new List<string>();
                for (int b = 0; b < frame.Balls.Count; b++) marks.Add(sheet.Mark(f, b));
                _marks[f - 1].text = string.Join("  ", marks);
                _totals[f - 1].text = frame.Total.HasValue ? frame.Total.Value.ToString() : "";
                bool bowling = up && !sheet.IsComplete && sheet.CurrentFrame == f;
                _edges[f - 1].color = bowling ? Gold : Edge;
            }
            _totalEdge.color = up ? Gold : Edge;
            _total.text = sheet.Score.ToString();
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
