using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    public class SaveStoreTests
    {
        string _folder;
        SaveStore _store;

        [SetUp]
        public void MakeFolder()
        {
            _folder = Path.Combine(Path.GetTempPath(), "starflare-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_folder);
            _store = new SaveStore(_folder);
        }

        [TearDown]
        public void RemoveFolder() => Directory.Delete(_folder, recursive: true);

        [Test]
        public void NoFile_StartsANewGame()
        {
            var state = _store.Load();
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll));
            Assert.That(state.Version, Is.EqualTo(PlayerState.CurrentVersion));
        }

        [Test]
        public void SaveThenLoad_KeepsTheState()
        {
            var state = new PlayerState();
            state.SignRegister("Lou", RegisterBox.Ms);
            state.Borrow(50);
            state.ApplyRoundResult(-30, 10);
            state.MoveTo("kasias-tap");
            state.Lean("crooked");
            _store.Save(state);

            var loaded = _store.Load();
            Assert.That(loaded.Name, Is.EqualTo("Lou"));
            Assert.That(loaded.Box, Is.EqualTo(RegisterBox.Ms));
            Assert.That(loaded.BankrollNow, Is.EqualTo(220));
            Assert.That(loaded.Debts, Is.EqualTo(50));
            Assert.That(loaded.RoundsPlayed, Is.EqualTo(1));
            Assert.That(loaded.Place, Is.EqualTo("kasias-tap"));
            Assert.That(loaded.Clock.TimeLabel, Is.EqualTo("8:10 PM"));
            Assert.That(loaded.Scales.Straight, Is.EqualTo(-1));
            Assert.That(loaded.Clock.WeatherSeed, Is.EqualTo(state.Clock.WeatherSeed), "the same weather after a restart");
            Assert.That(loaded.Version, Is.EqualTo(PlayerState.CurrentVersion));
        }

        /// <summary>A version 5 save has no weather seed; it reads as seed 0 and keeps everything else.</summary>
        [Test]
        public void VersionFive_MigratesForward_WithSeedZeroWeather()
        {
            const string versionFive = @"{
                ""Version"": 5,
                ""BankrollNow"": 300,
                ""Place"": ""kasias-tap"",
                ""Clock"": { ""Day"": 6, ""MinuteOfDay"": 1200 }
            }";
            var state = SaveStore.Parse(versionFive);
            Assert.That(state.Version, Is.EqualTo(PlayerState.CurrentVersion));
            Assert.That(state.BankrollNow, Is.EqualTo(300));
            Assert.That(state.Clock.Day, Is.EqualTo(6));
            Assert.That(state.Clock.WeatherSeed, Is.EqualTo(0));
        }

        /// <summary>
        /// A version 6 save has no waking time: up since 6:00 that morning, at most 12 hours, so
        /// nobody loads in tired. 2:00 p.m. is 8 hours; 11:00 p.m. and 2:00 a.m. are 12.
        /// </summary>
        [TestCase(14 * 60, 8)]
        [TestCase(23 * 60, 12)]
        [TestCase(2 * 60, 12)]
        public void VersionSix_MigratesForward_WokeThisMorning(int minuteOfDay, int hoursAwake)
        {
            string versionSix = @"{
                ""Version"": 6,
                ""BankrollNow"": 300,
                ""Clock"": { ""WeatherSeed"": 7, ""Day"": 6, ""MinuteOfDay"": " + minuteOfDay + @" }
            }";
            var state = SaveStore.Parse(versionSix);
            Assert.That(state.Version, Is.EqualTo(PlayerState.CurrentVersion));
            Assert.That(state.BankrollNow, Is.EqualTo(300));
            Assert.That(state.Clock.WeatherSeed, Is.EqualTo(7));
            Assert.That(state.HoursAwake, Is.EqualTo(hoursAwake));
            Assert.That(state.Tired, Is.False);
        }

        [Test]
        public void HoursAwake_RoundTrip()
        {
            var state = new PlayerState();
            state.SetHoursAwake(19);
            _store.Save(state);
            var loaded = _store.Load();
            Assert.That(loaded.HoursAwake, Is.EqualTo(19));
            Assert.That(loaded.Tired, Is.True);
        }

        [Test]
        public void StorySavesBesideTheState()
        {
            Assert.That(_store.LoadStory(), Is.Null);
            _store.SaveStory("{\"flags\":1}");
            Assert.That(_store.LoadStory(), Is.EqualTo("{\"flags\":1}"));
            _store.Wipe();
            Assert.That(_store.LoadStory(), Is.Null);
            Assert.That(File.Exists(Path.Combine(_folder, "save.json")), Is.False);
        }

        /// <summary>A save from before the Version field (the first prototype builds) reads as version 1.</summary>
        [Test]
        public void VersionZero_MigratesForward()
        {
            const string versionZero = @"{
                ""BankrollNow"": 175,
                ""BestBankroll"": 260,
                ""Debts"": 50,
                ""RoundsPlayed"": 12,
                ""Name"": ""Pat"",
                ""Box"": 1,
                ""Place"": ""millstone-lanes"",
                ""Clock"": { ""Day"": 3, ""Part"": 2, ""MinutesIntoPart"": 40 }
            }";
            var state = SaveStore.Parse(versionZero);
            Assert.That(state.Version, Is.EqualTo(PlayerState.CurrentVersion));
            Assert.That(state.BankrollNow, Is.EqualTo(175));
            Assert.That(state.BestBankroll, Is.EqualTo(260));
            Assert.That(state.Debts, Is.EqualTo(50));
            Assert.That(state.Name, Is.EqualTo("Pat"));
            Assert.That(state.Box, Is.EqualTo(RegisterBox.Mr));
            Assert.That(state.Place, Is.EqualTo("millstone-lanes"));
            Assert.That(state.Clock.Day, Is.EqualTo(3));
            Assert.That(state.Clock.Slot, Is.EqualTo(DaySlot.Evening));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("6:40 PM"));
        }

        /// <summary>A version 1 save had no hidden scales; it reads them as level.</summary>
        [Test]
        public void VersionOne_MigratesForward_WithLevelScales()
        {
            const string versionOne = @"{
                ""Version"": 1,
                ""BankrollNow"": 240,
                ""BestBankroll"": 260,
                ""Debts"": 0,
                ""RoundsPlayed"": 30,
                ""Name"": ""Pat"",
                ""Box"": 2,
                ""Place"": ""kasias-tap"",
                ""Clock"": { ""Day"": 4, ""Part"": 0, ""MinutesIntoPart"": 90 }
            }";
            var state = SaveStore.Parse(versionOne);
            Assert.That(state.Version, Is.EqualTo(PlayerState.CurrentVersion));
            Assert.That(state.BankrollNow, Is.EqualTo(240));
            Assert.That(state.Box, Is.EqualTo(RegisterBox.Ms));
            Assert.That(state.Clock.Day, Is.EqualTo(4));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("7:30 AM"));
            Assert.That(state.Scales, Is.Not.Null);
            Assert.That(state.Scales.Straight, Is.EqualTo(0));
            Assert.That(state.Scales.Reliable, Is.EqualTo(0));
        }

        /// <summary>
        /// A version 2 save kept a part of the day and minutes into it; version 3 keeps minutes
        /// since midnight. A night played to its end was "late": midnight, the next day.
        /// </summary>
        [TestCase(0, 90, 5, "7:30 AM", DaySlot.Morning)]
        [TestCase(1, 0, 5, "12:00 PM", DaySlot.Afternoon)]
        [TestCase(2, 200, 5, "9:20 PM", DaySlot.Evening)]
        [TestCase(2, 360, 6, "12:00 AM", DaySlot.LateNight)]
        public void VersionTwo_MigratesTheClock(int part, int minutesIntoPart, int day, string time, DaySlot newSlot)
        {
            string versionTwo = @"{
                ""Version"": 2,
                ""BankrollNow"": 310,
                ""BestBankroll"": 320,
                ""Debts"": 20,
                ""RoundsPlayed"": 44,
                ""Name"": ""Pat"",
                ""Box"": 3,
                ""Place"": ""kasias-tap"",
                ""Clock"": { ""Day"": 5, ""Part"": " + part + @", ""MinutesIntoPart"": " + minutesIntoPart + @" },
                ""Scales"": { ""Generous"": 1, ""Reliable"": -1, ""Ruthless"": 0, ""Straight"": 2 }
            }";
            var state = SaveStore.Parse(versionTwo);
            Assert.That(state.Version, Is.EqualTo(PlayerState.CurrentVersion));
            Assert.That(state.Clock.Day, Is.EqualTo(day));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo(time));
            Assert.That(state.Clock.Slot, Is.EqualTo(newSlot));
            Assert.That(state.BankrollNow, Is.EqualTo(310));
            Assert.That(state.Box, Is.EqualTo(RegisterBox.PreferNotToAnswer));
            Assert.That(state.Place, Is.EqualTo("kasias-tap"));
            Assert.That(state.Scales.Straight, Is.EqualTo(2));
            Assert.That(state.Scales.Reliable, Is.EqualTo(-1));
        }

        /// <summary>A version 3 save had no heat; it reads as none, with nothing played tonight.</summary>
        [Test]
        public void VersionThree_MigratesForward_WithNoHeat()
        {
            const string versionThree = @"{
                ""Version"": 3,
                ""BankrollNow"": 180,
                ""BestBankroll"": 260,
                ""Debts"": 0,
                ""RoundsPlayed"": 52,
                ""Name"": ""Pat"",
                ""Box"": 1,
                ""Place"": ""millstone-lanes"",
                ""Clock"": { ""Day"": 9, ""MinuteOfDay"": 30 },
                ""Scales"": { ""Generous"": 0, ""Reliable"": 1, ""Ruthless"": 0, ""Straight"": -1 }
            }";
            var state = SaveStore.Parse(versionThree);
            Assert.That(state.Version, Is.EqualTo(PlayerState.CurrentVersion));
            Assert.That(state.BankrollNow, Is.EqualTo(180));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("12:30 AM"));
            Assert.That(state.Heat, Is.Not.Null);
            Assert.That(state.HeatStep, Is.EqualTo(HeatStep.None));
            Assert.That(state.Heat.PlayedTonight, Is.Not.Null);

            state.PlayIllegalGame("millstone-lanes", 1);
            Assert.That(state.HeatStep, Is.EqualTo(HeatStep.Low));
        }

        /// <summary>Heat, with tonight's places, survives a save and a load.</summary>
        [Test]
        public void Heat_RoundTrips()
        {
            var state = new PlayerState();
            state.PlayIllegalGame("kasias-tap", 1);
            state.SetHeatPoints(5);
            _store.Save(state);

            var loaded = _store.Load();
            Assert.That(loaded.Heat.Points, Is.EqualTo(5));
            Assert.That(loaded.HeatStep, Is.EqualTo(HeatStep.Medium));
            Assert.That(loaded.Heat.PlayedTonight, Is.EquivalentTo(new[] { "kasias-tap" }));

            loaded.PlayIllegalGame("kasias-tap", 1);
            Assert.That(loaded.Heat.Points, Is.EqualTo(5), "The same place, the same night, counts once.");
        }

        /// <summary>A version 7 save had no pull tab boxes: none open yet, the rest as it was.</summary>
        [Test]
        public void VersionSeven_MigratesForward_WithNoBoxes()
        {
            const string versionSeven = @"{
                ""Version"": 7,
                ""BankrollNow"": 140,
                ""AwakeSince"": 2400,
                ""Place"": ""kasias-tap"",
                ""Clock"": { ""WeatherSeed"": 3, ""Day"": 2, ""MinuteOfDay"": 1260 }
            }";
            var state = SaveStore.Parse(versionSeven);
            Assert.That(state.Version, Is.EqualTo(PlayerState.CurrentVersion));
            Assert.That(state.BankrollNow, Is.EqualTo(140));
            Assert.That(state.AwakeSince, Is.EqualTo(2400));
            Assert.That(state.Boxes, Is.Not.Null.And.Empty);
            Assert.That(state.BoxAt("kasias-tap"), Is.Null);
        }

        /// <summary>Kasia's box of pull tabs, what's left in it, survives a save and a load.</summary>
        [Test]
        public void TicketBoxes_RoundTrip()
        {
            var state = new PlayerState();
            state.ApplyBoxSale(new TicketBox { Id = "kasias-tap", Number = 3, TicketsLeft = 41, WinnersLeft = new[] { 1, 0, 2, 9 } }, -5, 2);
            _store.Save(state);

            var box = _store.Load().BoxAt("kasias-tap");
            Assert.That(box.Number, Is.EqualTo(3));
            Assert.That(box.TicketsLeft, Is.EqualTo(41));
            Assert.That(box.WinnersLeft, Is.EqualTo(new[] { 1, 0, 2, 9 }));
        }

        [Test]
        public void ANewerSave_IsRefused()
        {
            string future = "{\"Version\": " + (PlayerState.CurrentVersion + 1) + ", \"BankrollNow\": 5}";
            Assert.Throws<FormatException>(() => SaveStore.Parse(future));
        }

        [Test]
        public void AnUnreadableFile_StartsFresh()
        {
            File.WriteAllText(Path.Combine(_folder, "save.json"), "not json at all");
            UnityEngine.TestTools.LogAssert.Expect(UnityEngine.LogType.Warning, new System.Text.RegularExpressions.Regex("Couldn't read the save"));
            var state = _store.Load();
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll));
        }

        [Test]
        public void LoadedState_RaisesChanged()
        {
            _store.Save(new PlayerState());
            var state = _store.Load();
            int changes = 0;
            state.Changed += () => changes++;
            state.Earn(5);
            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void ASnapshot_ComesBackAfterTheGameMovesOn()
        {
            var state = new PlayerState();
            state.SignRegister("Lou", RegisterBox.Ms);
            _store.Save(state);
            _store.SaveStory("{\"flags\":1}");
            _store.TakeSnapshot("before");

            state.Earn(500);
            _store.Save(state);
            _store.SaveStory("{\"flags\":2}");
            _store.RestoreSnapshot("before");

            Assert.That(_store.Load().BankrollNow, Is.EqualTo(PlayerState.StartingBankroll));
            Assert.That(_store.LoadStory(), Is.EqualTo("{\"flags\":1}"));
        }

        [Test]
        public void Snapshots_OutliveStartingOver_AndListLastFirst()
        {
            _store.Save(new PlayerState());
            _store.TakeSnapshot("2026-11-05 09.00.00 first");
            _store.TakeSnapshot("2026-11-05 10.00.00 second");
            _store.Wipe();

            Assert.That(_store.Snapshots(), Is.EqualTo(new[] { "2026-11-05 10.00.00 second", "2026-11-05 09.00.00 first" }));
            _store.DeleteSnapshot("2026-11-05 10.00.00 second");
            Assert.That(_store.Snapshots(), Is.EqualTo(new[] { "2026-11-05 09.00.00 first" }));
        }

        [Test]
        public void ASnapshotTakenBeforeTheStory_RestoresWithoutOne()
        {
            _store.Save(new PlayerState());
            _store.TakeSnapshot("no story");
            _store.SaveStory("{}");
            _store.RestoreSnapshot("no story");
            Assert.That(_store.LoadStory(), Is.Null);
        }

        static ConversationLog KasiaSaidHello()
        {
            var talk = new Conversation { Stamp = 1234, Place = "kasias-tap", Knot = "kasia_first" };
            talk.People.Add("kasia");
            talk.Lines.Add(SaidLine.Narration("The bar's warm."));
            talk.Lines.Add(SaidLine.Said("KASIA", "You look like you need a drink."));
            talk.Lines.Add(SaidLine.Choice("Take the stool."));
            var log = new ConversationLog();
            log.Add(talk);
            return log;
        }

        [Test]
        public void TheConversations_RoundTrip()
        {
            _store.SaveLog(KasiaSaidHello());
            var loaded = _store.LoadLog();

            var talk = loaded.Conversations.Single();
            Assert.That(talk.Stamp, Is.EqualTo(1234));
            Assert.That(talk.Place, Is.EqualTo("kasias-tap"));
            Assert.That(talk.Knot, Is.EqualTo("kasia_first"));
            Assert.That(talk.People, Is.EqualTo(new[] { "kasia" }));
            Assert.That(talk.Lines.Select(l => (l.Kind, l.Speaker, l.Text)), Is.EqualTo(new[]
            {
                (LineKind.Narration, "", "The bar's warm."),
                (LineKind.Said, "KASIA", "You look like you need a drink."),
                (LineKind.Choice, "", "Take the stool."),
            }));
            Assert.That(loaded.Dirty, Is.False, "just read, nothing to write back");
        }

        [Test]
        public void ASaveFromBeforeContacts_HasNoConversationsYet()
        {
            _store.Save(new PlayerState());
            Assert.That(_store.LoadLog().Conversations, Is.Empty);
        }

        [Test]
        public void ConversationsFromANewerBuild_AreRefused()
        {
            string json = $"{{\"Version\": {ConversationLog.CurrentVersion + 1}, \"Conversations\": []}}";
            Assert.Throws<FormatException>(() => SaveStore.ParseLog(json));
        }

        [Test]
        public void StartingOver_WipesTheConversations_AndSnapshotsKeepThem()
        {
            _store.SaveLog(KasiaSaidHello());
            _store.TakeSnapshot("talked");
            _store.Wipe();
            Assert.That(_store.LoadLog().Conversations, Is.Empty);

            _store.RestoreSnapshot("talked");
            Assert.That(_store.LoadLog().Conversations.Single().People, Is.EqualTo(new[] { "kasia" }));
        }

        static Inbox JuanAsked()
        {
            var inbox = Inbox.StartingAt(5000);
            inbox.Deliver(new[]
            {
                new TextMessage { Id = "juan_game", From = "juan", Stamp = 5100, Text = "Do you want to bowl one?", Yes = "I'll be there.", No = "Not tonight.", ReplyBy = 5400, Place = "millstone-lanes", GoBy = 5460 },
            }, 5110);
            inbox.Reply(inbox.Messages[0], true, "Good.", 5120);
            return inbox;
        }

        [Test]
        public void TheTexts_RoundTrip_AnswersAndAll()
        {
            _store.SaveInbox(JuanAsked());
            var loaded = _store.LoadInbox(9999);
            Assert.That(loaded.CheckedAt, Is.EqualTo(5110));
            Assert.That(loaded.Dirty, Is.False);
            var text = loaded.Messages.Single();
            Assert.That((text.Id, text.From, text.Stamp, text.ReplyBy, text.GoBy), Is.EqualTo(("juan_game", "juan", 5100, 5400, 5460)));
            Assert.That(text.YourAnswer, Is.EqualTo("I'll be there."));
            Assert.That(text.TheirAnswer, Is.EqualTo("Good."));
        }

        [Test]
        public void ASaveFromBeforeMessages_StartsThePostNow()
        {
            _store.Save(new PlayerState());
            var inbox = _store.LoadInbox(7000);
            Assert.That(inbox.Messages, Is.Empty);
            Assert.That(inbox.CheckedAt, Is.EqualTo(7000), "nothing from before it comes");
        }

        [Test]
        public void TextsFromANewerBuild_AreRefused()
        {
            string json = $"{{\"Version\": {Inbox.CurrentVersion + 1}, \"Messages\": []}}";
            Assert.Throws<FormatException>(() => SaveStore.ParseInbox(json));
        }

        [Test]
        public void StartingOver_WipesTheTexts_AndSnapshotsKeepThem()
        {
            _store.SaveInbox(JuanAsked());
            _store.TakeSnapshot("texted");
            _store.Wipe();
            Assert.That(_store.LoadInbox(0).Messages, Is.Empty);
            _store.RestoreSnapshot("texted");
            Assert.That(_store.LoadInbox(0).Messages.Single().From, Is.EqualTo("juan"));
        }

        [Test]
        public void ASnapshotName_CantLeaveTheSnapshotsFolder()
        {
            Assert.Throws<ArgumentException>(() => _store.TakeSnapshot("../save"));
            Assert.Throws<ArgumentException>(() => _store.TakeSnapshot(""));
        }
    }
}
