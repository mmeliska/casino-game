using System;
using System.Collections.Generic;

namespace Starflare.State
{
    /// <summary>The box on Dot's register (A1.1): it sets honorifics, the rival and the first wedding dance.</summary>
    public enum RegisterBox { Unticked, Mr, Ms, PreferNotToAnswer }

    /// <summary>
    /// The slice of the GDD's player state model the prototype needs. NPC state, flags and
    /// Items join it as their systems are built.
    ///
    /// Every change goes through a method here and raises <see cref="Changed"/>, so the owner
    /// can save and the screens can redraw without polling. The fields stay public for the
    /// JSON save; nothing else should write them.
    /// </summary>
    [Serializable]
    public sealed class PlayerState
    {
        /// <summary>The save schema this code writes. Bump it with a migration step in the save store.</summary>
        public const int CurrentVersion = 8;

        /// <summary>You drive in with about $200 and a car (A1.1).</summary>
        public const int StartingBankroll = 200;

        public int Version = CurrentVersion;

        public int BankrollNow = StartingBankroll;

        /// <summary>Most of your own money ever held (cash minus debts). Only goes up; gates venues and acts.</summary>
        public int BestBankroll = StartingBankroll;

        /// <summary>Total owed, every creditor together: what the top bar shows as owed. The phone's Wallet splits it by creditor.</summary>
        public int Debts;

        /// <summary>
        /// Ray's part of <see cref="Debts"/>: "the envelope", the $2,000 plus interest he puts on
        /// you when Raffy names you (A1.5). There's no paying it off until Ray's loans are built.
        /// </summary>
        public int RayOwed;

        public int RoundsPlayed;

        /// <summary>Your name and box, signed once on Dot's register at check-in (A1.1).</summary>
        public string Name = "";
        public RegisterBox Box;

        /// <summary>Where you are: a place id, as on the docs' place pages. You start at the motel.</summary>
        public string Place = "slack-water";

        /// <summary>
        /// You pull into the Slack Water at 8:00 p.m. (Mike, 2026-12-13), so night one has hours
        /// at Kasia's before her midnight close ends it.
        /// </summary>
        public const int ArrivesAt = 20 * 60;

        /// <summary>You arrive in the evening (A1.1), under weather of this playthrough's own.</summary>
        public GameClock Clock = new GameClock { MinuteOfDay = ArrivesAt, WeatherSeed = NewWeatherSeed() };

        /// <summary>You've been on the road since 8:00 a.m. on day 1, so night one ends at Kasia's before the tired mark.</summary>
        public const int UpSinceOnArrival = 8 * 60;

        /// <summary>
        /// Where your hours awake count from, as a <see cref="GameClock.Stamp"/>: when you last woke
        /// fully rested, or as if you had, after a short sleep (<see cref="Sleep"/>). Everything
        /// after it counts as time awake: play, trips, jobs and waiting alike (§5, §7).
        /// </summary>
        public int AwakeSince = GameClock.MinutesPerDay + UpSinceOnArrival;

        [NonSerialized] Rest _rest;

        /// <summary>
        /// The sleep and tiredness numbers (<see cref="Rest"/>). Not saved: the playthrough's debug
        /// panel sets them from what this device keeps.
        /// </summary>
        public Rest Rest
        {
            get => _rest ??= new Rest();
            set => _rest = value ?? throw new ArgumentNullException(nameof(value));
        }

        /// <summary>The four hidden scales, nudged by choices in scenes and jobs.</summary>
        public Scales Scales = new Scales();

        /// <summary>What the police know about your illegal play (GDD, "Heat").</summary>
        public Heat Heat = new Heat();

        /// <summary>
        /// The boxes of break-open tickets in play at the venues, one per venue (Kasia's pull
        /// tabs): what's left in each carries over from night to night. Read them through
        /// <see cref="BoxAt"/>; a sale changes them through <see cref="ApplyBoxSale"/>.
        /// </summary>
        public List<TicketBox> Boxes = new List<TicketBox>();

        /// <summary>Raised after every settled change, once per change. Never mid-round.</summary>
        [field: NonSerialized]
        public event Action Changed;

        public int OwnMoney => BankrollNow - Debts;

        /// <summary>What you owe on Kasia's book: everything owed but Ray's part.</summary>
        public int KasiasBook => Debts - RayOwed;

        public bool HasSigned => !string.IsNullOrEmpty(Name);

        public HeatStep HeatStep => Heat.Step;

        public int MinutesAwake => Clock.Stamp - AwakeSince;

        /// <summary>Whole hours awake, less what sleep has bought back.</summary>
        public int HoursAwake => MinutesAwake / 60;

        /// <summary>The tired mark by the clock, and people remarking (§7, about 18 hours).</summary>
        public bool Tired => HoursAwake >= Rest.TiredAt;

        /// <summary>Where the heavier costs start (§7, about 24 hours): step 7's written scenes.</summary>
        public bool Exhausted => HoursAwake >= Rest.ExhaustedAt;

        /// <summary>Signing the register: set once, used from then on.</summary>
        public void SignRegister(string name, RegisterBox box)
        {
            if (HasSigned) throw new InvalidOperationException("Already signed.");
            name = name?.Trim();
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("A name is required.", nameof(name));
            if (box == RegisterBox.Unticked) throw new ArgumentException("A box must be ticked.", nameof(box));
            Name = name;
            Box = box;
            Changed?.Invoke();
        }

        /// <summary>
        /// The debug panel's switch, for testing who asks first at the wedding (A1.4). Play never
        /// calls it: the box is ticked once, at Dot's register.
        /// </summary>
        public void RetickBox(RegisterBox box)
        {
            if (!HasSigned) throw new InvalidOperationException("Not signed yet.");
            if (box == RegisterBox.Unticked) throw new ArgumentException("A box must be ticked.", nameof(box));
            Box = box;
            Changed?.Invoke();
        }

        /// <summary>Called by a game module when a round settles, with the story minutes played (<see cref="Sitting"/>).</summary>
        public void ApplyRoundResult(int net, int minutes)
        {
            BankrollNow += net;
            RoundsPlayed++;
            Clock.Advance(minutes);
            ClockMoved();
            RaiseBestBankroll();
            Changed?.Invoke();
        }

        /// <summary>
        /// Tickets sold from a venue's box, settled as one round: the cash and minutes as
        /// <see cref="ApplyRoundResult"/>, and the box as it stands after the sale (a new one, if
        /// the old one sold out), kept in the same change so the save never has one without the other.
        /// </summary>
        public void ApplyBoxSale(TicketBox box, int net, int minutes)
        {
            if (box == null) throw new ArgumentNullException(nameof(box));
            if (string.IsNullOrEmpty(box.Id)) throw new ArgumentException("A box needs its venue's id.", nameof(box));
            int at = Boxes.FindIndex(b => b.Id == box.Id);
            if (at >= 0) Boxes[at] = box.Copy();
            else Boxes.Add(box.Copy());
            ApplyRoundResult(net, minutes);
        }

        /// <summary>A copy of the venue's box as it stands, or null before its first sale.</summary>
        public TicketBox BoxAt(string id) => Boxes.Find(b => b.Id == id)?.Copy();

        /// <summary>Cash in hand changes outside a game: a tip, a drink, a job's pay.</summary>
        public void Spend(int amount)
        {
            if (amount > BankrollNow) throw new InvalidOperationException("Not enough cash.");
            BankrollNow -= amount;
            Changed?.Invoke();
        }

        public void Earn(int amount)
        {
            BankrollNow += amount;
            RaiseBestBankroll();
            Changed?.Invoke();
        }

        /// <summary>A job's shift: its pay in cash, and its hours off the clock (the bar-back shift is about 4).</summary>
        public void WorkShift(int pay, int hours) => WorkMinutes(pay, hours * 60);

        /// <summary>A shift that ends at a set time whenever you turned up, as Kasia's mornings end at noon.</summary>
        public void WorkMinutes(int pay, int minutes)
        {
            if (pay < 0) throw new ArgumentOutOfRangeException(nameof(pay));
            if (minutes < 0) throw new ArgumentOutOfRangeException(nameof(minutes));
            BankrollNow += pay;
            Clock.Advance(minutes);
            ClockMoved();
            RaiseBestBankroll();
            Changed?.Invoke();
        }

        /// <summary>A choice nudges a hidden scale one step toward a pole, such as "crooked".</summary>
        public void Lean(string pole)
        {
            Scales.Lean(pole);
            Changed?.Invoke();
        }

        /// <summary>Credit: cash now, owed later. Own money, and so best bankroll, doesn't move.</summary>
        public void Borrow(int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            BankrollNow += amount;
            Debts += amount;
            Changed?.Invoke();
        }

        /// <summary>Paying down Kasia's book. Ray's part isn't hers to take.</summary>
        public void Repay(int amount)
        {
            if (amount <= 0 || amount > KasiasBook) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > BankrollNow) throw new InvalidOperationException("Not enough cash.");
            BankrollNow -= amount;
            Debts -= amount;
            Changed?.Invoke();
        }

        /// <summary>
        /// Ray puts money on you with no cash changing hands: the envelope (A1.5). Own money,
        /// and so best bankroll's next rise, waits until it's paid.
        /// </summary>
        public void OweRay(int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            RayOwed += amount;
            Debts += amount;
            Changed?.Invoke();
        }

        /// <summary>
        /// Time passing with nothing else changing: waiting at a place, or the last of a sitting's
        /// play when you get up. No time, no change.
        /// </summary>
        public void PassTime(int minutes)
        {
            if (minutes < 0) throw new ArgumentOutOfRangeException(nameof(minutes));
            if (minutes == 0) return;
            Clock.Advance(minutes);
            ClockMoved();
            Changed?.Invoke();
        }

        /// <summary>
        /// Your room's Sleep, for the hours you pick (Mike, 2026-12-14): the clock moves on that long,
        /// and each hour buys back hours awake, two an hour for a real sleep and one for a nap
        /// (<see cref="Rest.MinutesRested"/>), down to none. Never forced; staying up costs instead.
        /// </summary>
        public void Sleep(int hours)
        {
            if (hours <= 0) throw new ArgumentOutOfRangeException(nameof(hours));
            int awake = Math.Max(0, MinutesAwake - Rest.MinutesRested(hours));
            Clock.Advance(hours * 60);
            AwakeSince = Clock.Stamp - awake;
            ClockMoved();
            Changed?.Invoke();
        }

        /// <summary>
        /// A night's sleep that lands on the next 6:00 a.m. however late it is, fully rested: a
        /// scene's <c>sleep()</c>, and the checkpoints and debug panel counting days forward.
        /// </summary>
        public void ToNextMorning()
        {
            Clock.ToNextMorning();
            AwakeSince = Clock.Stamp;
            ClockMoved();
            Changed?.Invoke();
        }

        /// <summary>The debug panel's switch for testing the tired mark, and checkpoints loading you rested. Play never calls it.</summary>
        public void SetHoursAwake(int hours)
        {
            if (hours < 0) throw new ArgumentOutOfRangeException(nameof(hours));
            AwakeSince = Clock.Stamp - hours * 60;
            Changed?.Invoke();
        }

        /// <summary>Different weather from now on, and back through the days already played (the debug panel).</summary>
        public void ChangeWeather()
        {
            Clock.WeatherSeed = NewWeatherSeed();
            Changed?.Invoke();
        }

        static int NewWeatherSeed() => Guid.NewGuid().GetHashCode();

        /// <summary>Arriving somewhere on the map, after the trip's minutes. Staying put takes none.</summary>
        public void MoveTo(string place, int travelMinutes = 0)
        {
            if (string.IsNullOrEmpty(place)) throw new ArgumentException("A place is required.", nameof(place));
            if (travelMinutes < 0) throw new ArgumentOutOfRangeException(nameof(travelMinutes));
            if (place == Place) return;
            Place = place;
            Clock.Advance(travelMinutes);
            ClockMoved();
            Changed?.Invoke();
        }

        /// <summary>
        /// Sitting down at an illegal game: <paramref name="place"/>'s heat points count once a
        /// night, however many sittings or rounds. A venue calls it, never a game, since the
        /// same table can be legal in one place and not in another.
        /// </summary>
        public void PlayIllegalGame(string place, int points)
        {
            if (Heat.Raise(place, points, Clock.Night)) Changed?.Invoke();
        }

        /// <summary>The debug panel's switch for testing heat. Play never calls it.</summary>
        public void SetHeatPoints(int points)
        {
            if (points < 0) throw new ArgumentOutOfRangeException(nameof(points));
            Heat.Points = points;
            Heat.CoolingFrom = Clock.Night;
            Changed?.Invoke();
        }

        /// <summary>Every move of the clock lets heat cool, a step per week with no illegal play.</summary>
        void ClockMoved() => Heat.Cool(Clock.Night);

        void RaiseBestBankroll()
        {
            if (OwnMoney > BestBankroll) BestBankroll = OwnMoney;
        }
    }
}
