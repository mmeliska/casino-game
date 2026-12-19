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
    /// The Messages app (Mike, 2026-12-18): a thread for everyone who's texted you, the latest on
    /// top, with a count of what you haven't read. A tap opens the thread, oldest first: theirs in
    /// cream on the left, yours in red on the right, the app's own two speech bubbles. An
    /// invitation offers its two answers until it lapses; a text that's about a place takes you
    /// there while there's time. You never agree to a job here. The city works out what to show,
    /// takes your answer and makes the trip; the app only shows it.
    /// </summary>
    public sealed class PhoneMessages : MonoBehaviour
    {
        /// <summary>One text as the thread shows it, with your answer and theirs, if there are any.</summary>
        public readonly struct Text
        {
            public readonly string When, Words, Yours, Theirs, PlaceId, Place;

            /// <summary>The answers on offer; null when there's nothing to answer.</summary>
            public readonly (string yes, string no) Answers;

            public bool CanReply => !string.IsNullOrEmpty(Answers.yes);

            /// <param name="placeId">Where it would take you now, or empty.</param>
            public Text(string when, string words, string yours = "", string theirs = "", (string yes, string no) answers = default, string placeId = "", string place = "")
            {
                When = when;
                Words = words ?? "";
                Yours = yours ?? "";
                Theirs = theirs ?? "";
                Answers = answers;
                PlaceId = placeId ?? "";
                Place = place ?? "";
            }
        }

        /// <summary>Everything someone's texted you, oldest first.</summary>
        public readonly struct Thread
        {
            public readonly string Id, Name;
            public readonly Sprite Face;
            public readonly IReadOnlyList<Text> Texts;
            public readonly int Unread;

            public Thread(string id, string name, Sprite face, IReadOnlyList<Text> texts, int unread = 0)
            {
                Id = id;
                Name = name;
                Face = face;
                Texts = texts ?? Array.Empty<Text>();
                Unread = unread;
            }
        }

        public const string AppName = "Messages";
        const float RowFace = 128, BadgeSide = 52;
        /// <summary>How far a bubble stays from the other side of the thread.</summary>
        const int FarSide = 150;

        PhoneFrame _frame;
        RectTransform _page;
        ScrollRect _scroll;
        IReadOnlyList<Thread> _threads = Array.Empty<Thread>();
        string _here, _trip;
        Action<string> _read, _go;
        Func<string, int, bool, IReadOnlyList<Thread>> _reply;
        Action _back;
        readonly List<Button> _rows = new List<Button>();
        readonly List<Button> _replies = new List<Button>();

        public bool Showing => _frame.Root.activeSelf;

        /// <summary>Whose thread is up, or null on the list.</summary>
        public string Open { get; private set; }

        public string Title => _frame.Title.text;

        /// <summary>The list's rows, top to bottom. For tests.</summary>
        public IReadOnlyList<Button> Rows => _rows;

        /// <summary>The answers on offer in the open thread, yes then no for each. For tests.</summary>
        public IReadOnlyList<Button> Replies => _replies;

        /// <summary>The open thread's "Go to" button, or null without one. For tests.</summary>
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
            _frame = PhoneFrame.Build(transform, "Phone Messages Canvas", AppName, Hide, GoBack);
            _scroll = _frame.BuildPage();
            _page = _scroll.content;
        }

        /// <summary>
        /// Opens on the list of <paramref name="threads"/>, in the order given, or straight on
        /// <paramref name="open"/>'s. Opening a thread calls <paramref name="read"/>; an answer calls
        /// <paramref name="reply"/> with the thread, the text's place in it and yes or no, and shows the
        /// threads it gives back. A text's button calls <paramref name="go"/> with its place, unless
        /// you're <paramref name="here"/> already; <paramref name="trip"/> is how long getting there takes.
        /// </summary>
        public void Show(IReadOnlyList<Thread> threads, string here, string trip, Action<string> read,
            Func<string, int, bool, IReadOnlyList<Thread>> reply, Action<string> go, Action back, string clock = "", string open = null)
        {
            _threads = threads ?? Array.Empty<Thread>();
            _here = here;
            _trip = trip ?? "";
            _read = read;
            _reply = reply;
            _go = go;
            _back = back;
            _frame.Clock.text = clock;
            _frame.Root.SetActive(true);
            if (open == null || !ShowThread(open)) ShowList();
        }

        public void Hide() => _frame.Root.SetActive(false);

        /// <summary>Back: a thread goes to the list, the list home.</summary>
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
            if (_threads.Count == 0) PageText(_page, "No messages yet.", BodySize, Dim, FontStyles.Italic);
            foreach (var thread in _threads)
            {
                string id = thread.Id;
                bool unread = thread.Unread > 0;
                var row = TapRow(_page, "Thread " + id, () => ShowThread(id));
                _rows.Add(row);
                FaceTile.Build((RectTransform)row.transform, thread.Name, thread.Face, RowFace);
                var words = Column(row.transform);
                PageText(words, thread.Name, NameSize, unread ? Gold : Paper, FontStyles.Bold);
                var last = thread.Texts[thread.Texts.Count - 1];
                PageText(words, last.When, SmallSize, Teal);
                var line = PageText(words, LastWords(last), SmallSize, unread ? Paper : Dim);
                NoWrap(line);
                line.overflowMode = TextOverflowModes.Ellipsis;
                if (!unread) continue;
                var badge = CountBadge.Make(row.transform, BadgeSide);
                badge.Show(thread.Unread);
                var side = badge.gameObject.AddComponent<LayoutElement>();
                side.minWidth = side.preferredWidth = side.minHeight = side.preferredHeight = BadgeSide;
            }
        }

        static string LastWords(Text text) =>
            text.Theirs.Length > 0 ? text.Theirs : text.Yours.Length > 0 ? $"You: {text.Yours}" : text.Words;

        bool ShowThread(string id)
        {
            int at = -1;
            for (int i = 0; i < _threads.Count; i++)
                if (_threads[i].Id == id) at = i;
            if (at < 0) return false;
            var thread = _threads[at];
            Clear(id, thread.Name);
            for (int i = 0; i < thread.Texts.Count; i++) Add(thread, i, newest: i == thread.Texts.Count - 1);
            if (thread.Unread > 0)
            {
                // Read from here on, so the list shows no count when you go back to it.
                var threads = new List<Thread>(_threads);
                threads[at] = new Thread(thread.Id, thread.Name, thread.Face, thread.Texts);
                _threads = threads;
                _read?.Invoke(id);
            }
            // The newest is at the foot, where a phone opens a thread.
            Canvas.ForceUpdateCanvases();
            _scroll.verticalNormalizedPosition = 0;
            return true;
        }

        void Add(Thread thread, int index, bool newest)
        {
            var text = thread.Texts[index];
            var when = PageText(_page, text.When, SmallSize - 4, Dim);
            when.alignment = TextAlignmentOptions.Top;
            Spaced(when, index > 0 ? 24 : 0);
            Bubble(text.Words, yours: false);
            if (text.Yours.Length > 0) Bubble(text.Yours, yours: true);
            if (text.Theirs.Length > 0) Bubble(text.Theirs, yours: false);
            if (text.CanReply)
            {
                Space(_page, 8);
                foreach (bool yes in new[] { true, false })
                    _replies.Add(MakeChoiceButton(_page, yes ? text.Answers.yes : text.Answers.no, () => Answer(thread.Id, index, yes)));
            }
            // Only the newest takes you anywhere, so a thread never has two ways to go.
            if (newest && text.PlaceId.Length > 0)
                GoButton = WayThere(_page, text.Place, text.PlaceId == _here, _trip, () => _go?.Invoke(text.PlaceId));
        }

        void Answer(string thread, int index, bool yes)
        {
            _threads = _reply?.Invoke(thread, index, yes) ?? _threads;
            ShowThread(thread);
        }

        /// <summary>A speech bubble as wide as its words, up to most of the thread's width.</summary>
        void Bubble(string words, bool yours)
        {
            var row = MakeRow(_page, yours ? "Yours" : "Theirs");
            var line = row.GetComponent<HorizontalLayoutGroup>();
            line.childForceExpandWidth = false;
            line.padding = yours ? new RectOffset(FarSide, 0, 0, 0) : new RectOffset(0, FarSide, 0, 0);
            line.childAlignment = yours ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
            var fill = MakeImage(row, "Bubble", yours ? PhoneFrame.Red : PhoneFrame.Cream);
            fill.sprite = Rounded;
            fill.type = Image.Type.Sliced;
            fill.raycastTarget = false;
            AddVertical(fill.gameObject, 0, new RectOffset(28, 28, 18, 20));
            // Expanding the words would stretch the bubble across the thread.
            fill.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
            PageText(fill.transform, words, BodySize, yours ? PhoneFrame.Cream : PhoneFrame.Navy);
        }

        void Clear(string open, string title)
        {
            Open = open;
            _frame.Title.text = title;
            _rows.Clear();
            _replies.Clear();
            GoButton = null;
            Empty(_scroll);
        }
    }
}
