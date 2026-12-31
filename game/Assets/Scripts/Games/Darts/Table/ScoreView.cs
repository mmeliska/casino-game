using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Starflare.Ui;
using static Starflare.Ui.UiKit;

namespace Starflare.Darts
{
    /// <summary>
    /// The scores on the kit's glass: at 301 what each has left, big; at Cricket the seven numbers
    /// across with each player's hits and points. Whoever's up is in gold.
    /// </summary>
    public sealed class ScoreView : MonoBehaviour
    {
        public const float Height = 236;

        const float NameWidth = 190, PointsWidth = 140;

        static readonly Color Quiet = new Color(Paper.r, Paper.g, Paper.b, 0.75f), Dead = new Color(Paper.r, Paper.g, Paper.b, 0.3f);

        CanvasGroup _group;
        RectTransform _down, _cricket;
        readonly GameObject[] _sides = new GameObject[2], _rows = new GameObject[2];
        readonly TMP_Text[] _names = new TMP_Text[2], _left = new TMP_Text[2], _rowNames = new TMP_Text[2], _points = new TMP_Text[2];
        readonly TMP_Text[] _heads = new TMP_Text[CricketGame.Numbers.Length];
        readonly MarkView[,] _marks = new MarkView[2, CricketGame.Numbers.Length];

        /// <summary>What's showing for a player, as read: "180", or their points at Cricket. For tests.</summary>
        public string Reading(int seat) => _down.gameObject.activeSelf ? _left[seat].text : _points[seat].text;

        public static ScoreView Make(Transform parent)
        {
            var panel = MakePanel(parent, "Scores", new Color(Panel.r, Panel.g, Panel.b, 0.95f));
            panel.raycastTarget = false;
            var layout = panel.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = layout.minHeight = Height;
            var view = panel.gameObject.AddComponent<ScoreView>();
            view._group = panel.gameObject.AddComponent<CanvasGroup>();
            view._group.blocksRaycasts = false;
            view.BuildCountDown(panel.transform);
            view.BuildCricket(panel.transform);
            view.Clear();
            return view;
        }

        void BuildCountDown(Transform panel)
        {
            _down = MakeRow(panel, "Count Down");
            Stretch(_down);
            _down.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            for (int seat = 0; seat < 2; seat++)
            {
                var side = new GameObject(seat == 0 ? "You" : "Them", typeof(RectTransform), typeof(LayoutElement));
                side.transform.SetParent(_down, false);
                side.GetComponent<LayoutElement>().flexibleWidth = 1;
                AddVertical(side, 0, new RectOffset());
                _names[seat] = MakeText(side.transform, "", 36, TextAnchor.MiddleCenter, 48);
                NoWrap(_names[seat]);
                _left[seat] = MakeText(side.transform, "", 124, TextAnchor.MiddleCenter, 140);
                _left[seat].fontStyle = FontStyles.Bold;
                NoWrap(_left[seat]);
                _sides[seat] = side;
            }
        }

        void BuildCricket(Transform panel)
        {
            var go = new GameObject("Cricket", typeof(RectTransform));
            go.transform.SetParent(panel, false);
            _cricket = AddVertical(go, 2, new RectOffset(26, 26, 10, 10));
            Stretch(_cricket);
            _cricket.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;

            var head = Row("Numbers", 52, out _, out var points);
            points.text = "Points";
            points.fontSize = 28;
            points.color = Quiet;
            for (int i = 0; i < _heads.Length; i++)
            {
                int number = CricketGame.Numbers[i];
                _heads[i] = MakeText(head, number == Bed.Bull ? "Bull" : number.ToString(), number == Bed.Bull ? 30 : 38, TextAnchor.MiddleCenter, 52);
                _heads[i].fontStyle = FontStyles.Bold;
                NoWrap(_heads[i]);
                Cell(_heads[i]);
                points.transform.SetAsLastSibling();
            }
            for (int seat = 0; seat < 2; seat++)
            {
                var row = Row(seat == 0 ? "Your Row" : "Their Row", 76, out _rowNames[seat], out _points[seat]);
                for (int i = 0; i < _heads.Length; i++)
                {
                    _marks[seat, i] = MarkView.Make(row, $"Hits {CricketGame.Numbers[i]}");
                    Cell(_marks[seat, i]);
                }
                _points[seat].transform.SetAsLastSibling();
                _rows[seat] = row.gameObject;
            }
        }

        RectTransform Row(string name, float height, out TMP_Text label, out TMP_Text points)
        {
            var row = MakeRow(_cricket, name);
            row.GetComponent<LayoutElement>().preferredHeight = height;
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.spacing = 0;
            group.childForceExpandWidth = false;
            group.childForceExpandHeight = true;
            label = MakeText(row, "", 36, TextAnchor.MiddleLeft, height);
            Wide(label, NameWidth);
            label.enableAutoSizing = true;
            label.fontSizeMin = 22;
            label.fontSizeMax = 36;
            NoWrap(label);
            points = MakeText(row, "", 46, TextAnchor.MiddleRight, height);
            Wide(points, PointsWidth);
            points.fontStyle = FontStyles.Bold;
            NoWrap(points);
            return row;
        }

        static void Wide(TMP_Text text, float width)
        {
            var layout = text.GetComponent<LayoutElement>();
            layout.preferredWidth = layout.minWidth = width;
            layout.flexibleWidth = 0;
        }

        static void Cell(Component part)
        {
            var layout = part.GetComponent<LayoutElement>() ?? part.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = layout.minWidth = 0;
            layout.flexibleWidth = 1;
        }

        /// <summary>No game yet: nothing to show, though it keeps its place.</summary>
        public void Clear()
        {
            _group.alpha = 0;
            _down.gameObject.SetActive(false);
            _cricket.gameObject.SetActive(false);
        }

        public void Show(DartsGame game)
        {
            _group.alpha = 1;
            _down.gameObject.SetActive(game is Game301);
            _cricket.gameObject.SetActive(game is CricketGame);
            for (int seat = 0; seat < 2; seat++)
            {
                bool playing = seat < game.Seats;
                _sides[seat].SetActive(playing);
                _rows[seat].SetActive(playing);
                if (!playing) continue;
                string name = seat == DartsGame.You ? "You" : game.Opponent.Name;
                bool up = game.Up == seat && !game.IsComplete;
                if (game is Game301 down)
                {
                    _names[seat].text = name;
                    _names[seat].color = up ? Gold : Quiet;
                    _left[seat].text = down.Left(seat).ToString();
                    _left[seat].color = up ? Gold : Paper;
                }
                else if (game is CricketGame cricket)
                {
                    _rowNames[seat].text = name;
                    _rowNames[seat].color = up ? Gold : Quiet;
                    // On your own nothing scores.
                    _points[seat].text = game.Opponent == null ? "" : cricket.Points(seat).ToString();
                    _points[seat].color = up ? Gold : Paper;
                    for (int i = 0; i < _heads.Length; i++)
                    {
                        int number = CricketGame.Numbers[i];
                        _marks[seat, i].Hits = cricket.Marks(seat, number);
                        _marks[seat, i].color = IsDead(cricket, number) ? Dead : cricket.Closed(seat, number) ? Gold : Paper;
                        _heads[i].color = IsDead(cricket, number) ? Dead : Paper;
                    }
                }
            }
        }

        /// <summary>Closed by everyone playing: nothing more to get from it.</summary>
        static bool IsDead(CricketGame game, int number)
        {
            for (int seat = 0; seat < game.Seats; seat++)
                if (!game.Closed(seat, number)) return false;
            return true;
        }
    }
}
