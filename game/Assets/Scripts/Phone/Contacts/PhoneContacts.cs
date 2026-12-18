using System;
using System.Collections.Generic;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Phone
{
    /// <summary>
    /// The Contacts app (Mike, 2026-12-18): everyone you've met, by name, with their face and
    /// where they're usually found. A tap opens their page: what you know of them, then your
    /// conversations, newest first; a tap on one shows it as it played. Back steps up a level.
    /// It shows no hidden standing (Mike, 2026-12-16). The city works out what you know and
    /// hands it over; the app only shows it.
    /// </summary>
    public sealed class PhoneContacts : MonoBehaviour
    {
        /// <summary>Someone you've met: their name, face, where they're found (or empty), what you know, and your talks, newest first.</summary>
        public readonly struct Contact
        {
            public readonly string Id, Name, Where, About;
            public readonly Sprite Face;
            public readonly IReadOnlyList<Talk> Talks;

            public Contact(string id, string name, string where, string about, Sprite face, IReadOnlyList<Talk> talks)
            {
                Id = id;
                Name = name;
                Where = where ?? "";
                About = about ?? "";
                Face = face;
                Talks = talks ?? Array.Empty<Talk>();
            }
        }

        /// <summary>One conversation: when ("Wed, May 6 · 9:40 PM"), where, and its lines in order.</summary>
        public readonly struct Talk
        {
            public readonly string When, Where;
            public readonly IReadOnlyList<Line> Lines;

            public Talk(string when, string where, IReadOnlyList<Line> lines)
            {
                When = when;
                Where = where ?? "";
                Lines = lines ?? Array.Empty<Line>();
            }
        }

        /// <summary>A line as it showed: who said it ("KASIA"; empty for narration and choices), what, and which it was.</summary>
        public readonly struct Line
        {
            public readonly string Speaker, Text;
            public readonly LineKind Kind;

            public Line(LineKind kind, string speaker, string text)
            {
                Kind = kind;
                Speaker = speaker ?? "";
                Text = text ?? "";
            }
        }

        /// <summary>Which page is up: the list, someone's page, or one conversation.</summary>
        public enum Page { List, Person, Talk }

        public const string AppName = "Contacts";
        const int NameSize = 44, SmallSize = 34, BodySize = 38, HeadingSize = 40;
        const float RowFace = 128, PageFace = 240, FaceInset = 6;
        /// <summary>A choice you took, as the transcript marks it (the font's own mark, like the back button's "‹").</summary>
        public const string ChoiceMark = "\u203A ";

        static readonly Color Dim = new Color(Paper.r, Paper.g, Paper.b, 0.6f);
        static readonly Color RowFill = new Color(1f, 1f, 1f, 0.05f);

        PhoneFrame _frame;
        RectTransform _list;
        ScrollRect _scroll;
        Action _back;
        IReadOnlyList<Contact> _contacts = Array.Empty<Contact>();
        int _person = -1;
        readonly List<Button> _rows = new List<Button>();

        public bool Showing => _frame.Root.activeSelf;

        public Page ShowingPage { get; private set; }

        /// <summary>The app bar's title: "Contacts", or the name of the person whose page or conversation is up.</summary>
        public string Title => _frame.Title.text;

        /// <summary>What a tap opens on this page: the people on the list, or the conversations on someone's page. For tests.</summary>
        public IReadOnlyList<Button> Rows => _rows;

        /// <summary>Every line of text on the page, top to bottom, for tests.</summary>
        public IEnumerable<string> Lines
        {
            get
            {
                foreach (var text in _list.GetComponentsInChildren<TMP_Text>()) yield return text.text;
            }
        }

        void Awake() => Build();

        /// <summary>
        /// Opens on the list of <paramref name="contacts"/>, in the order given; Back from the list
        /// goes to <paramref name="back"/>, the home screen. The status bar shows <paramref name="clock"/>.
        /// </summary>
        public void Show(IReadOnlyList<Contact> contacts, Action back, string clock = "")
        {
            _contacts = contacts ?? Array.Empty<Contact>();
            _back = back;
            _frame.Clock.text = clock;
            ShowList();
            _frame.Root.SetActive(true);
        }

        public void Hide() => _frame.Root.SetActive(false);

        /// <summary>Back: a conversation goes to its person, a person to the list, the list home.</summary>
        public void GoBack()
        {
            switch (ShowingPage)
            {
                case Page.Talk:
                    ShowPerson(_person);
                    break;
                case Page.Person:
                    ShowList();
                    break;
                default:
                    Hide();
                    _back?.Invoke();
                    break;
            }
        }

        void ShowList()
        {
            Clear(Page.List, AppName);
            _person = -1;
            if (_contacts.Count == 0) Note("Nobody yet.");
            for (int i = 0; i < _contacts.Count; i++)
            {
                int index = i;
                var contact = _contacts[i];
                var row = TapRow("Contact " + contact.Id, () => ShowPerson(index));
                Face(row, contact, RowFace);
                var words = Column(row);
                Text(words, contact.Name, NameSize, Paper, FontStyles.Bold);
                if (contact.Where.Length > 0) Text(words, contact.Where, SmallSize, Teal);
            }
        }

        void ShowPerson(int index)
        {
            var contact = _contacts[index];
            Clear(Page.Person, contact.Name);
            _person = index;

            var top = MakeRow(_list, "Who");
            var group = top.GetComponent<HorizontalLayoutGroup>();
            group.childForceExpandWidth = false;
            group.childAlignment = TextAnchor.MiddleLeft;
            group.spacing = 32;
            Face(top, contact, PageFace);
            var words = Column(top);
            Text(words, contact.Name, NameSize + 8, Paper, FontStyles.Bold);
            if (contact.Where.Length > 0) Text(words, contact.Where, BodySize, Teal);

            if (contact.About.Length > 0) Spaced(Text(_list, contact.About, BodySize, Paper), 24);

            Spaced(Heading("Conversations"), 32);
            if (contact.Talks.Count == 0) Note("No conversations yet.");
            for (int i = 0; i < contact.Talks.Count; i++)
            {
                int talk = i;
                var row = TapRow("Talk " + i, () => ShowTalk(talk));
                var column = Column(row);
                Text(column, contact.Talks[i].When, SmallSize, Paper, FontStyles.Bold);
                string preview = Preview(contact.Talks[i]);
                if (preview.Length > 0) Text(column, preview, SmallSize, Dim).textWrappingMode = TextWrappingModes.NoWrap;
            }
        }

        void ShowTalk(int index)
        {
            var contact = _contacts[_person];
            var talk = contact.Talks[index];
            Clear(Page.Talk, contact.Name);
            Heading(talk.When);
            if (talk.Where.Length > 0) Text(_list, talk.Where, SmallSize, Teal);
            foreach (var line in talk.Lines)
            {
                switch (line.Kind)
                {
                    case LineKind.Said:
                        Spaced(Text(_list, line.Speaker, SmallSize - 4, Teal, FontStyles.Bold), 16);
                        Text(_list, line.Text, BodySize, Paper);
                        break;
                    case LineKind.Narration:
                        Spaced(Text(_list, line.Text, BodySize, Dim, FontStyles.Italic), 16);
                        break;
                    case LineKind.Choice:
                        Spaced(Text(_list, ChoiceMark + line.Text, BodySize, Gold), 16);
                        break;
                }
            }
        }

        /// <summary>The conversation's place and its first spoken line, to tell it apart in the list.</summary>
        static string Preview(Talk talk)
        {
            foreach (var line in talk.Lines)
                if (line.Kind == LineKind.Said)
                    return talk.Where.Length > 0 ? $"{talk.Where} · {line.Text}" : line.Text;
            return talk.Where;
        }

        // ---- building a page ----

        void Clear(Page page, string title)
        {
            ShowingPage = page;
            _frame.Title.text = title;
            _rows.Clear();
            ClearChildren(_list);
            // ClearChildren destroys at the end of the frame; take the old rows out of the layout now.
            for (int i = _list.childCount - 1; i >= 0; i--) _list.GetChild(i).SetParent(null, false);
            _scroll.verticalNormalizedPosition = 1;
        }

        /// <summary>A row that opens something: dark glass, its contents side by side.</summary>
        RectTransform TapRow(string name, Action onTap)
        {
            var fill = MakeImage(_list, name, RowFill);
            fill.sprite = Rounded;
            fill.type = Image.Type.Sliced;
            var button = fill.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => onTap());
            _rows.Add(button);
            var group = fill.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.padding = new RectOffset(20, 20, 16, 16);
            group.spacing = 28;
            group.childControlWidth = group.childControlHeight = true;
            group.childForceExpandWidth = group.childForceExpandHeight = false;
            group.childAlignment = TextAnchor.MiddleLeft;
            return fill.rectTransform;
        }

        /// <summary>A column of text that takes the rest of a row.</summary>
        static RectTransform Column(RectTransform row)
        {
            var go = new GameObject("Words", typeof(RectTransform), typeof(LayoutElement));
            go.transform.SetParent(row, false);
            go.GetComponent<LayoutElement>().flexibleWidth = 1;
            var column = AddVertical(go, 4, new RectOffset());
            column.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
            return column;
        }

        /// <summary>Their face in a square; their initial if there's no picture of them yet.</summary>
        static void Face(RectTransform row, Contact contact, float side)
        {
            var frame = MakePanel(row, "Face Frame", Panel);
            frame.raycastTarget = false;
            var layout = frame.gameObject.AddComponent<LayoutElement>();
            layout.minWidth = layout.preferredWidth = layout.minHeight = layout.preferredHeight = side;
            layout.flexibleWidth = 0;
            if (contact.Face != null)
            {
                FaceSquare.Fit(FaceSquare.Build(frame.transform, FaceInset), contact.Face, side - 2 * FaceInset);
                return;
            }
            string initial = contact.Name.Length > 0 ? contact.Name.Substring(0, 1) : "?";
            var letter = MakeText(frame.transform, initial, (int)(side * 0.5f), TextAnchor.MiddleCenter, 0);
            letter.name = "Initial";
            letter.color = Teal;
            Stretch(letter.rectTransform);
        }

        static TMP_Text Text(Transform parent, string content, int size, Color color, FontStyles style = FontStyles.Normal)
        {
            var text = MakeText(parent, content, size, TextAnchor.UpperLeft, 0);
            text.color = color;
            text.fontStyle = style;
            // What people say is shown as written, never read as markup.
            text.richText = false;
            return text;
        }

        TMP_Text Heading(string content) => Text(_list, content, HeadingSize, Teal, FontStyles.Bold);

        void Note(string content) => Text(_list, content, BodySize, Dim, FontStyles.Italic);

        /// <summary>Room above a piece of text, so the parts of a page don't run together.</summary>
        static TMP_Text Spaced(TMP_Text text, float above)
        {
            text.margin = new Vector4(0, above, 0, 0);
            return text;
        }

        void Build()
        {
            _frame = PhoneFrame.Build(transform, "Phone Contacts Canvas", AppName, Hide, GoBack);

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            viewport.transform.SetParent(_frame.App, false);
            var viewportRect = (RectTransform)viewport.transform;
            Stretch(viewportRect);
            viewportRect.offsetMax = new Vector2(0, -PhoneFrame.BarHeight);
            // Clear, but there to catch a drag anywhere in the list.
            viewport.GetComponent<Image>().color = Color.clear;

            var list = new GameObject("Page", typeof(RectTransform), typeof(ContentSizeFitter));
            list.transform.SetParent(viewport.transform, false);
            _list = (RectTransform)list.transform;
            _list.anchorMin = new Vector2(0, 1);
            _list.anchorMax = Vector2.one;
            _list.pivot = new Vector2(0.5f, 1);
            _list.offsetMin = _list.offsetMax = Vector2.zero;
            AddVertical(list, 12, new RectOffset(48, 48, 24, 64));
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
