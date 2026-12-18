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
    /// The Wallet app (Mike, 2026-12-18): your cash, what you owe and what you're owed, a row for
    /// each person. A tap opens a debt's page: how much, the terms, how it came about, and a button
    /// that takes you there. You pay in person, so nothing here moves money, and it keeps no history
    /// of what came and went. Back steps up to the list, then home. The city works out what to show
    /// and makes the trip; the app only shows it.
    /// </summary>
    public sealed class PhoneWallet : MonoBehaviour
    {
        /// <summary>The list's parts, top to bottom.</summary>
        public enum Side { YouOwe, OwedToYou }

        /// <summary>A debt, as the list and its page show it. With no place there's no going to settle it.</summary>
        public readonly struct Debt
        {
            public readonly string Id, Name, Who, Interest, Due, PlaceId, Place, About;
            public readonly Side Side;
            public readonly Sprite Face;
            public readonly int Amount;

            public Debt(string id, string name, Side side, string who, Sprite face, int amount, string interest, string due, string placeId, string place, string about)
            {
                Id = id;
                Name = name;
                Side = side;
                Who = who;
                Face = face;
                Amount = amount;
                Interest = interest ?? "";
                Due = due ?? "";
                PlaceId = placeId ?? "";
                Place = place ?? "";
                About = about ?? "";
            }
        }

        public const string AppName = "Wallet";
        const int CashSize = 96;
        const float RowFace = 120;

        PhoneFrame _frame;
        RectTransform _page;
        ScrollRect _scroll;
        Action _back;
        Action<string> _go;
        IReadOnlyList<Debt> _debts = Array.Empty<Debt>();
        int _cash;
        string _here, _trip;
        readonly List<Button> _rows = new List<Button>();

        public bool Showing => _frame.Root.activeSelf;

        /// <summary>The debt whose page is up, or null on the list.</summary>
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
            _frame = PhoneFrame.Build(transform, "Phone Wallet Canvas", AppName, Hide, GoBack);
            _scroll = _frame.BuildPage();
            _page = _scroll.content;
        }

        /// <summary>
        /// Opens on your <paramref name="cash"/> and the list of <paramref name="debts"/>, in the
        /// order given on each side. A debt's button calls <paramref name="go"/> with its place,
        /// unless you're <paramref name="here"/> already; <paramref name="trip"/> is the line under
        /// it, how long getting there takes. Back from the list goes to <paramref name="back"/>, the
        /// home screen.
        /// </summary>
        public void Show(int cash, IReadOnlyList<Debt> debts, string here, string trip, Action<string> go, Action back, string clock = "")
        {
            _cash = cash;
            _debts = debts ?? Array.Empty<Debt>();
            _here = here;
            _trip = trip ?? "";
            _go = go;
            _back = back;
            _frame.Clock.text = clock;
            _frame.Root.SetActive(true);
            ShowList();
        }

        public void Hide() => _frame.Root.SetActive(false);

        /// <summary>Back: a debt goes to the list, the list home.</summary>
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
            PageText(_page, "Cash", BodySize, Dim);
            PageText(_page, Money(_cash), CashSize, Gold, FontStyles.Bold);
            // What you're owed stays out of this: it isn't yours to spend until it's paid.
            int owed = 0;
            foreach (var debt in _debts)
                if (debt.Side == Side.YouOwe) owed += debt.Amount;
            if (owed > 0) PageText(_page, $"Owed {Money(owed)}", NameSize, Paper);
            if (_debts.Count == 0)
            {
                Spaced(PageText(_page, "You don't owe anybody.", BodySize, Dim, FontStyles.Italic), 24);
                return;
            }
            List(Side.YouOwe, "You owe");
            List(Side.OwedToYou, "Owed to you");
        }

        void List(Side side, string heading)
        {
            bool headed = false;
            foreach (var debt in _debts)
            {
                if (debt.Side != side) continue;
                if (!headed) Spaced(PageText(_page, heading, HeadingSize, Teal, FontStyles.Bold), 24);
                headed = true;
                Row(debt);
            }
        }

        void Row(Debt debt)
        {
            var row = TapRow(_page, "Debt " + debt.Id, () => ShowDebt(debt));
            _rows.Add(row);
            FaceTile.Build((RectTransform)row.transform, debt.Who, debt.Face, RowFace);
            var words = Column(row.transform);
            PageText(words, debt.Name, NameSize, Paper, FontStyles.Bold);
            if (debt.Due.Length > 0) PageText(words, debt.Due, SmallSize, Teal);
            NoWrap(PageText(row.transform, Money(debt.Amount), NameSize, Gold, FontStyles.Bold));
        }

        void ShowDebt(Debt debt)
        {
            Clear(debt.Id, debt.Name);
            PageTop(_page, debt.Who, debt.Face, debt.Name, debt.Side == Side.YouOwe ? $"You owe {debt.Who}" : $"{debt.Who} owes you");
            Space(_page, 8);
            Fact(_page, "Amount", Money(debt.Amount));
            if (debt.Interest.Length > 0) Fact(_page, "Interest", debt.Interest);
            if (debt.Due.Length > 0) Fact(_page, "Due", debt.Due);
            if (debt.About.Length > 0) Spaced(PageText(_page, debt.About, BodySize, Paper), 16);
            if (debt.PlaceId.Length > 0) GoButton = WayThere(_page, debt.Place, debt.PlaceId == _here, _trip, () => _go?.Invoke(debt.PlaceId));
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
