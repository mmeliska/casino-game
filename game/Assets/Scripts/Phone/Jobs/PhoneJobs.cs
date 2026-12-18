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
    /// The Jobs app (Mike, 2026-12-18): the jobs that are yours, the ones open to you and the ones
    /// you've done, each a row with its pay. A tap opens a job's page: who it's for, when, the pay,
    /// what the work is, and a button that takes you there. You say yes in person, so nothing here
    /// takes a job. Back steps up to the list, then home. The city works out what to show and makes
    /// the trip; the app only shows it.
    /// </summary>
    public sealed class PhoneJobs : MonoBehaviour
    {
        /// <summary>The list's parts, top to bottom: said yes to, still open, finished.</summary>
        public enum Group { Yours, Open, Done }

        /// <summary>A job, as the list and its page show it. A done job has no time left to keep.</summary>
        public readonly struct Job
        {
            public readonly string Id, Name, Who, PlaceId, Place, When, Pay, About;
            public readonly Group Group;
            public readonly Sprite Face;

            public Job(string id, string name, Group group, string who, Sprite face, string placeId, string place, string when, string pay, string about)
            {
                Id = id;
                Name = name;
                Group = group;
                Who = who;
                Face = face;
                PlaceId = placeId;
                Place = place;
                When = when ?? "";
                Pay = pay ?? "";
                About = about ?? "";
            }
        }

        public const string AppName = "Jobs";
        const int NameSize = 44, SmallSize = 34, BodySize = 38, HeadingSize = 40;
        const float PageFace = 240, TickSide = 52, ActionHeight = 120, LabelWidth = 150;

        static readonly Color Dim = new Color(Paper.r, Paper.g, Paper.b, 0.6f);
        static readonly Color RowFill = new Color(1f, 1f, 1f, 0.05f);

        PhoneFrame _frame;
        RectTransform _page;
        ScrollRect _scroll;
        Action _back;
        Action<string> _go;
        IReadOnlyList<Job> _jobs = Array.Empty<Job>();
        string _here, _trip;
        readonly List<Button> _rows = new List<Button>();

        public bool Showing => _frame.Root.activeSelf;

        /// <summary>The job whose page is up, or null on the list.</summary>
        public string Open { get; private set; }

        public string Title => _frame.Title.text;

        /// <summary>The list's rows, top to bottom. For tests.</summary>
        public IReadOnlyList<Button> Rows => _rows;

        /// <summary>The open page's "Go to" button, or null without one. For tests.</summary>
        public Button GoButton { get; private set; }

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
            _frame = PhoneFrame.Build(transform, "Phone Jobs Canvas", AppName, Hide, GoBack);
            _scroll = _frame.BuildPage();
            _page = _scroll.content;
        }

        /// <summary>
        /// Opens on the list of <paramref name="jobs"/>, in the order given within each group. A
        /// job's button calls <paramref name="go"/> with its place, unless you're
        /// <paramref name="here"/> already; <paramref name="trip"/> is the line under it, how long
        /// getting there takes. Back from the list goes to <paramref name="back"/>, the home screen.
        /// </summary>
        public void Show(IReadOnlyList<Job> jobs, string here, string trip, Action<string> go, Action back, string clock = "")
        {
            _jobs = jobs ?? Array.Empty<Job>();
            _here = here;
            _trip = trip ?? "";
            _go = go;
            _back = back;
            _frame.Clock.text = clock;
            _frame.Root.SetActive(true);
            ShowList();
        }

        public void Hide() => _frame.Root.SetActive(false);

        /// <summary>Back: a job goes to the list, the list home.</summary>
        public void GoBack()
        {
            if (Open != null)
            {
                ShowList();
                return;
            }
            Hide();
            _back?.Invoke();
        }

        void ShowList()
        {
            Clear(null, AppName);
            if (_jobs.Count == 0)
            {
                Text(_page, "No work yet. Get to know some people.", BodySize, Dim, FontStyles.Italic);
                return;
            }
            foreach (var (group, heading) in Headings)
            {
                bool headed = false;
                foreach (var job in _jobs)
                {
                    if (job.Group != group) continue;
                    if (!headed) Spaced(Text(_page, heading, HeadingSize, Teal, FontStyles.Bold), _rows.Count > 0 ? 24 : 0);
                    headed = true;
                    Row(job);
                }
            }
        }

        static readonly (Group, string)[] Headings = { (Group.Yours, "Yours"), (Group.Open, "Open"), (Group.Done, "Done") };

        void Row(Job job)
        {
            bool done = job.Group == Group.Done;
            var fill = MakeImage(_page, "Job " + job.Id, RowFill);
            fill.sprite = Rounded;
            fill.type = Image.Type.Sliced;
            var button = fill.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => ShowJob(job));
            _rows.Add(button);
            var group = fill.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.padding = new RectOffset(24, 24, 18, 18);
            group.spacing = 24;
            group.childControlWidth = group.childControlHeight = true;
            group.childForceExpandWidth = group.childForceExpandHeight = false;
            group.childAlignment = TextAnchor.MiddleLeft;

            if (done)
            {
                // The red tick of the app's own clipboard.
                var tick = MakeImage(fill.transform, "Tick", PhoneFrame.Red);
                tick.sprite = Glyphs.Tick;
                tick.preserveAspect = true;
                tick.raycastTarget = false;
                var side = tick.gameObject.AddComponent<LayoutElement>();
                side.minWidth = side.preferredWidth = side.minHeight = side.preferredHeight = TickSide;
            }

            var words = Column(fill.rectTransform);
            Text(words, job.Name, NameSize, done ? Dim : job.Group == Group.Yours ? Gold : Paper, FontStyles.Bold);
            Text(words, job.When.Length > 0 ? $"{job.Place} · {job.When}" : job.Place, SmallSize, done ? Dim : Teal);
            // Under the name rather than beside it, so "$60, or $40 if you're tired" has the width.
            if (job.Pay.Length > 0) Text(words, job.Pay, SmallSize, done ? Dim : Paper);
        }

        void ShowJob(Job job)
        {
            Clear(job.Id, job.Name);

            var top = MakeRow(_page, "Who");
            var group = top.GetComponent<HorizontalLayoutGroup>();
            group.childForceExpandWidth = false;
            group.childAlignment = TextAnchor.MiddleLeft;
            group.spacing = 32;
            FaceTile.Build(top, job.Who, job.Face, PageFace);
            var words = Column(top);
            Text(words, job.Name, NameSize + 8, Paper, FontStyles.Bold);
            Text(words, $"{job.Who}, at {job.Place}", BodySize, Teal);

            Space(8);
            bool done = job.Group == Group.Done;
            if (job.When.Length > 0) Fact("When", job.When);
            if (job.Pay.Length > 0) Fact(done ? "Paid" : "Pay", job.Pay);
            if (job.About.Length > 0) Spaced(Text(_page, job.About, BodySize, Paper), 16);

            if (done) return;
            if (job.PlaceId == _here)
            {
                Spaced(Text(_page, "You're here.", BodySize, Dim, FontStyles.Italic), 16);
                return;
            }
            Space(8);
            GoButton = MakeChoiceButton(_page, $"Go to {job.Place}", () => _go?.Invoke(job.PlaceId));
            var layout = GoButton.GetComponent<LayoutElement>();
            if (layout == null) layout = GoButton.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = layout.preferredHeight = ActionHeight;
            if (_trip.Length > 0) Text(_page, _trip, SmallSize, Dim);
        }

        /// <summary>A label and what it's for, side by side: "When   Tomorrow night, 8:00 PM till close".</summary>
        void Fact(string label, string value)
        {
            var row = MakeRow(_page, label);
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.childForceExpandWidth = false;
            group.spacing = 24;
            var name = Text(row, label, BodySize, Dim);
            var width = name.gameObject.AddComponent<LayoutElement>();
            width.minWidth = width.preferredWidth = LabelWidth;
            Text(row, value, BodySize, Gold, FontStyles.Bold).gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
        }

        /// <summary>A gap on the page, on top of the space either side of everything in it.</summary>
        void Space(float height)
        {
            var gap = new GameObject("Space", typeof(RectTransform), typeof(LayoutElement));
            gap.transform.SetParent(_page, false);
            gap.GetComponent<LayoutElement>().preferredHeight = height;
        }

        void Clear(string open, string title)
        {
            Open = open;
            _frame.Title.text = title;
            _rows.Clear();
            GoButton = null;
            // Destroyed at the end of the frame; out of the layout now.
            for (int i = _page.childCount - 1; i >= 0; i--)
            {
                var child = _page.GetChild(i);
                child.SetParent(null, false);
                Destroy(child.gameObject);
            }
            _scroll.verticalNormalizedPosition = 1;
        }

        static RectTransform Column(RectTransform row)
        {
            var go = new GameObject("Words", typeof(RectTransform), typeof(LayoutElement));
            go.transform.SetParent(row, false);
            go.GetComponent<LayoutElement>().flexibleWidth = 1;
            var column = AddVertical(go, 4, new RectOffset());
            column.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
            return column;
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

        /// <summary>Room above a piece of text, so the parts of a page don't run together.</summary>
        static TMP_Text Spaced(TMP_Text text, float above)
        {
            text.margin = new Vector4(0, above, 0, 0);
            return text;
        }
    }
}
