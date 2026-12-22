using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Phone
{
    /// <summary>
    /// The Calendar app: for planning only, with no skip (Mike, 2026-12-13). The days ahead, each
    /// with what you know is on: your own bookings (a shift, the wedding) in gold, then what's on
    /// around town. Opening hours are the Map's, later (Mike, 2026-12-21). The city works out what
    /// you know and hands it over; the app only shows it.
    /// </summary>
    public sealed class PhoneCalendar : MonoBehaviour
    {
        /// <summary>One thing on a day: its time ("8:00 PM", "12:00 PM – 2:00 AM") and what it is.</summary>
        public readonly struct Entry
        {
            public readonly string Time, What;

            /// <summary>Yours: something you've said yes to, which shows first and in gold.</summary>
            public readonly bool Yours;

            public Entry(string time, string what, bool yours = false)
            {
                Time = time;
                What = what;
                Yours = yours;
            }
        }

        /// <summary>A day: its heading ("Today · Wed, May 6") and what's on, in order.</summary>
        public readonly struct Day
        {
            public readonly string Heading;
            public readonly IReadOnlyList<Entry> Entries;

            public Day(string heading, IReadOnlyList<Entry> entries)
            {
                Heading = heading;
                Entries = entries;
            }
        }

        const int HeadingSize = 44, EntrySize = 38;

        PhoneFrame _frame;
        RectTransform _list;
        ScrollRect _scroll;
        Action _back;

        public bool Showing => _frame.Root.activeSelf;

        /// <summary>Every line showing, top to bottom, for tests.</summary>
        public IEnumerable<string> Lines
        {
            get
            {
                foreach (var text in _list.GetComponentsInChildren<TMP_Text>()) yield return text.text;
            }
        }

        void Awake() => Build();

        /// <summary>
        /// Opens on these days; Back goes to <paramref name="back"/>, the home screen. The status
        /// bar shows <paramref name="clock"/>, the day and time (PhoneFrame.ClockLabel).
        /// </summary>
        public void Show(IReadOnlyList<Day> days, Action back, string clock = "")
        {
            _frame.Clock.text = clock;
            _back = back;
            ClearChildren(_list);
            // ClearChildren destroys at the end of the frame; take the old rows out of the layout now.
            for (int i = _list.childCount - 1; i >= 0; i--) _list.GetChild(i).SetParent(null, false);
            foreach (var day in days) MakeDay(day);
            _frame.Root.SetActive(true);
            _scroll.verticalNormalizedPosition = 1;
        }

        public void Hide() => _frame.Root.SetActive(false);

        void GoBack()
        {
            Hide();
            _back?.Invoke();
        }

        void MakeDay(Day day)
        {
            var heading = MakeText(_list, day.Heading, HeadingSize, TextAnchor.LowerLeft, 0);
            heading.color = Teal;
            heading.fontStyle = FontStyles.Bold;
            heading.gameObject.AddComponent<LayoutElement>().minHeight = 84;

            if (day.Entries.Count == 0)
            {
                var none = MakeText(_list, "Nothing you know of.", EntrySize, TextAnchor.UpperLeft, 0);
                none.color = new Color(Paper.r, Paper.g, Paper.b, 0.6f);
                none.fontStyle = FontStyles.Italic;
                return;
            }
            foreach (var entry in day.Entries) MakeEntry(entry);
        }

        void MakeEntry(Entry entry)
        {
            var row = MakeRow(_list, entry.What);
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.childForceExpandWidth = false;
            group.spacing = 24;

            var time = MakeText(row, entry.Time, EntrySize, TextAnchor.UpperLeft, 0);
            time.color = entry.Yours ? Gold : Paper;
            var timeLayout = time.gameObject.AddComponent<LayoutElement>();
            timeLayout.preferredWidth = timeLayout.minWidth = 330;

            var what = MakeText(row, entry.What, EntrySize, TextAnchor.UpperLeft, 0);
            what.color = entry.Yours ? Gold : Paper;
            if (entry.Yours) what.fontStyle = FontStyles.Bold;
            what.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
        }

        void Build()
        {
            _frame = PhoneFrame.Build(transform, "Phone Calendar Canvas", "Calendar", Hide, GoBack);

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            viewport.transform.SetParent(_frame.App, false);
            var viewportRect = (RectTransform)viewport.transform;
            Stretch(viewportRect);
            viewportRect.offsetMax = new Vector2(0, -PhoneFrame.BarHeight);
            // Clear, but there to catch a drag anywhere in the list.
            viewport.GetComponent<Image>().color = Color.clear;

            var list = new GameObject("Days", typeof(RectTransform), typeof(ContentSizeFitter));
            list.transform.SetParent(viewport.transform, false);
            _list = (RectTransform)list.transform;
            _list.anchorMin = new Vector2(0, 1);
            _list.anchorMax = Vector2.one;
            _list.pivot = new Vector2(0.5f, 1);
            _list.offsetMin = _list.offsetMax = Vector2.zero;
            AddVertical(list, 8, new RectOffset(48, 48, 16, 64));
            list.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _scroll = viewport.AddComponent<ScrollRect>();
            _scroll.viewport = viewportRect;
            _scroll.content = _list;
            _scroll.horizontal = false;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            _scroll.scrollSensitivity = 40;
        }
    }
}
