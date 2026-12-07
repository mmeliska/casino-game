using System.Collections.Generic;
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
    /// edges the hand in play.
    /// </summary>
    public sealed class ScoreSheetView : MonoBehaviour
    {
        TMP_Text _name, _total;
        Image _totalEdge;
        readonly List<TMP_Text> _marks = new List<TMP_Text>(), _totals = new List<TMP_Text>();
        readonly List<Image> _edges = new List<Image>();

        /// <summary>A box's fill and its figures: paper on the kit's dark glass, light on dark.</summary>
        public static readonly Color Box = ChoiceFill, Figures = Paper;

        public static ScoreSheetView Make(Transform parent, string name)
        {
            var row = MakeRow(parent, name);
            var element = row.GetComponent<LayoutElement>();
            element.preferredHeight = 76;
            element.flexibleHeight = 0;
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.spacing = 3;
            group.childForceExpandHeight = true;
            var view = row.gameObject.AddComponent<ScoreSheetView>();
            view._name = Cell(row, "Name", 30, 120, TextAnchor.MiddleLeft);
            for (int i = 0; i < ScoreSheet.Frames; i++)
            {
                var box = MakePanel(row, $"Frame {i + 1}", Box);
                box.raycastTarget = false;
                box.gameObject.AddComponent<LayoutElement>().flexibleWidth = i == ScoreSheet.Frames - 1 ? 1.4f : 1;
                var marks = MakeText(box.transform, "", 26, TextAnchor.UpperRight, 0);
                marks.name = "Marks";
                NoWrap(marks);
                marks.color = Figures;
                marks.fontStyle = FontStyles.Bold;
                marks.enableAutoSizing = true;
                marks.fontSizeMin = 16;
                marks.fontSizeMax = 26;
                Pin(marks.rectTransform, new Vector2(0, 0.5f), Vector2.one, new Vector2(2, 0), new Vector2(-6, -3));
                // A thin rule under the marks, as on a sheet.
                var rule = MakeImage(box.transform, "Rule", new Color(Paper.r, Paper.g, Paper.b, 0.25f));
                rule.raycastTarget = false;
                Pin(rule.rectTransform, new Vector2(0, 0.52f), new Vector2(1, 0.52f), new Vector2(5, -1), new Vector2(-5, 1));
                var total = MakeText(box.transform, "", 30, TextAnchor.LowerCenter, 0);
                total.name = "Total";
                NoWrap(total);
                total.color = Figures;
                total.fontStyle = FontStyles.Bold;
                total.enableAutoSizing = true;
                total.fontSizeMin = 18;
                total.fontSizeMax = 30;
                Pin(total.rectTransform, Vector2.zero, new Vector2(1, 0.52f), new Vector2(0, 3), new Vector2(0, 0));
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
            return view;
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
                _marks[f - 1].text = string.Join(" ", marks);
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
