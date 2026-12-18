using System;
using System.Collections.Generic;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Phone.PageParts;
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
        const float TickSide = 52;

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
                PageText(_page, "No work yet. Get to know some people.", BodySize, Dim, FontStyles.Italic);
                return;
            }
            foreach (var (group, heading) in Headings)
            {
                bool headed = false;
                foreach (var job in _jobs)
                {
                    if (job.Group != group) continue;
                    if (!headed) Spaced(PageText(_page, heading, HeadingSize, Teal, FontStyles.Bold), _rows.Count > 0 ? 24 : 0);
                    headed = true;
                    Row(job);
                }
            }
        }

        static readonly (Group, string)[] Headings = { (Group.Yours, "Yours"), (Group.Open, "Open"), (Group.Done, "Done") };

        void Row(Job job)
        {
            bool done = job.Group == Group.Done;
            var row = TapRow(_page, "Job " + job.Id, () => ShowJob(job));
            _rows.Add(row);
            if (done)
            {
                // The red tick of the app's own clipboard.
                var tick = MakeImage(row.transform, "Tick", PhoneFrame.Red);
                tick.sprite = Glyphs.Tick;
                tick.preserveAspect = true;
                tick.raycastTarget = false;
                var side = tick.gameObject.AddComponent<LayoutElement>();
                side.minWidth = side.preferredWidth = side.minHeight = side.preferredHeight = TickSide;
            }

            var words = Column(row.transform);
            PageText(words, job.Name, NameSize, done ? Dim : job.Group == Group.Yours ? Gold : Paper, FontStyles.Bold);
            PageText(words, job.When.Length > 0 ? $"{job.Place} · {job.When}" : job.Place, SmallSize, done ? Dim : Teal);
            // Under the name rather than beside it, so "$60, or $40 if you're tired" has the width.
            if (job.Pay.Length > 0) PageText(words, job.Pay, SmallSize, done ? Dim : Paper);
        }

        void ShowJob(Job job)
        {
            Clear(job.Id, job.Name);

            PageTop(_page, job.Who, job.Face, job.Name, $"{job.Who}, at {job.Place}");
            Space(_page, 8);
            bool done = job.Group == Group.Done;
            if (job.When.Length > 0) Fact(_page, "When", job.When);
            if (job.Pay.Length > 0) Fact(_page, done ? "Paid" : "Pay", job.Pay);
            if (job.About.Length > 0) Spaced(PageText(_page, job.About, BodySize, Paper), 16);

            if (!done) GoButton = WayThere(_page, job.Place, job.PlaceId == _here, _trip, () => _go?.Invoke(job.PlaceId));
        }

        void Clear(string open, string title)
        {
            Open = open;
            _frame.Title.text = title;
            _rows.Clear();
            GoButton = null;
            Empty(_scroll);
        }
    }
}
