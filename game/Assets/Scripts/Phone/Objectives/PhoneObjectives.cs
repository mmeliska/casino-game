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
    /// The Objectives app, in Settings' place on the home screen (Mike, 2026-12-21): the things you've got
    /// to do that have no date or time. Anything booked is the Calendar's and work is Jobs', so the
    /// three don't overlap. Goals still to do come first; under Done, the ones you've seen through,
    /// with a red tick. A tap opens a goal's page: what it is, and a button that takes you there.
    /// Back steps up to the list, then home. The city works out what to show; the app only shows it.
    /// </summary>
    public sealed class PhoneObjectives : MonoBehaviour
    {
        /// <summary>The list's parts, top to bottom.</summary>
        public enum Group { Open, Done }

        /// <summary>A goal, as the list and its page show it. <see cref="PlaceId"/> is empty where there's nowhere to go.</summary>
        public readonly struct Entry
        {
            public readonly string Id, Name, PlaceId, Place, About;
            public readonly Group Group;

            public Entry(string id, string name, Group group, string placeId, string place, string about)
            {
                Id = id;
                Name = name;
                Group = group;
                PlaceId = placeId ?? "";
                Place = place ?? "";
                About = about ?? "";
            }
        }

        public const string AppName = "Objectives";
        const float TickSide = 52;

        PhoneFrame _frame;
        RectTransform _page;
        ScrollRect _scroll;
        Action _back;
        Action<string> _go;
        IReadOnlyList<Entry> _entries = Array.Empty<Entry>();
        string _here, _trip;
        readonly List<Button> _rows = new List<Button>();

        public bool Showing => _frame.Root.activeSelf;

        /// <summary>The goal whose page is up, or null on the list.</summary>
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
            _frame = PhoneFrame.Build(transform, "Phone Objectives Canvas", AppName, Hide, GoBack);
            _scroll = _frame.BuildPage();
            _page = _scroll.content;
        }

        /// <summary>
        /// Opens on the list of <paramref name="entries"/>, in the order given within each group. A
        /// goal's button calls <paramref name="go"/> with its place, unless you're
        /// <paramref name="here"/> already; <paramref name="trip"/> is the line under it. Back from
        /// the list goes to <paramref name="back"/>, the home screen.
        /// </summary>
        public void Show(IReadOnlyList<Entry> entries, string here, string trip, Action<string> go, Action back, string clock = "")
        {
            _entries = entries ?? Array.Empty<Entry>();
            _here = here;
            _trip = trip ?? "";
            _go = go;
            _back = back;
            _frame.Clock.text = clock;
            _frame.Root.SetActive(true);
            ShowList();
        }

        public void Hide() => _frame.Root.SetActive(false);

        /// <summary>Back: a goal goes to the list, the list home.</summary>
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
            if (_entries.Count == 0)
            {
                PageText(_page, "Nothing to do. Look around town.", BodySize, Dim, FontStyles.Italic);
                return;
            }
            // The goals to do need no heading; the app's name is over them.
            foreach (var entry in _entries)
                if (entry.Group == Group.Open) Row(entry);
            bool headed = false;
            foreach (var entry in _entries)
            {
                if (entry.Group != Group.Done) continue;
                if (!headed) Spaced(PageText(_page, "Done", HeadingSize, Teal, FontStyles.Bold), _rows.Count > 0 ? 24 : 0);
                headed = true;
                Row(entry);
            }
        }

        void Row(Entry entry)
        {
            bool done = entry.Group == Group.Done;
            var row = TapRow(_page, "Objective " + entry.Id, () => ShowEntry(entry));
            _rows.Add(row);
            if (done)
            {
                var tick = MakeImage(row.transform, "Tick", PhoneFrame.Red);
                tick.sprite = Glyphs.Tick;
                tick.preserveAspect = true;
                tick.raycastTarget = false;
                var side = tick.gameObject.AddComponent<LayoutElement>();
                side.minWidth = side.preferredWidth = side.minHeight = side.preferredHeight = TickSide;
            }

            var words = Column(row.transform);
            PageText(words, entry.Name, NameSize, done ? Dim : Gold, FontStyles.Bold);
            if (!done && entry.Place.Length > 0) PageText(words, entry.Place, SmallSize, Teal);
        }

        void ShowEntry(Entry entry)
        {
            Clear(entry.Id, entry.Name);
            bool done = entry.Group == Group.Done;
            if (!done && entry.Place.Length > 0) Fact(_page, "Where", entry.Place);
            if (entry.About.Length > 0) Spaced(PageText(_page, entry.About, BodySize, Paper), 16);
            if (!done && entry.PlaceId.Length > 0)
                GoButton = WayThere(_page, entry.Place, entry.PlaceId == _here, _trip, () => _go?.Invoke(entry.PlaceId));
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
