using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// Smoke tests for a playthrough booting: into the arrival on a new game, and back to the place
    /// screen on a saved one. They use their own save folder so a real save is never touched.
    /// </summary>
    public class PlaythroughBootTests
    {
        string _folder;
        GameObject _root;

        [SetUp]
        public void UseATempSaveFolder()
        {
            _folder = Path.Combine(Path.GetTempPath(), "starflare-playmode-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_folder);
            Playthrough.SaveFolder = _folder;
        }

        [TearDown]
        public void CleanUp()
        {
            if (_root != null) UnityEngine.Object.Destroy(_root);
            Playthrough.SaveFolder = null;
            Directory.Delete(_folder, recursive: true);
        }

        [UnityTest]
        public IEnumerator ANewGame_OpensOnTheArrival()
        {
            var game = Boot();
            yield return null;

            Assert.That(game.State.HasSigned, Is.False);
            Assert.That(game.GetComponent<StoryPlayer>().IsPlaying, Is.True, "the arrival scene should be playing");
            Assert.That(PlaceScreen(game).activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator ACheckedInSave_OpensOnTheMotelLot()
        {
            // A saved night: signed in, and the story knows you've checked in.
            var saves = new SaveStore(_folder);
            var state = new PlayerState();
            state.SignRegister("Lou", RegisterBox.Ms);
            saves.Save(state);
            var story = StoryBridge.Load(null, state);
            story.Set(StoryContract.CheckedIn, true);
            saves.SaveStory(story.SaveJson());

            var game = Boot();
            yield return null;

            Assert.That(game.State.Name, Is.EqualTo("Lou"));
            Assert.That(game.State.Place, Is.EqualTo(SlackWaterMotel.PlaceId));
            Assert.That(game.GetComponent<StoryPlayer>().IsPlaying, Is.False);
            Assert.That(PlaceScreen(game).activeSelf, Is.True, "the motel lot should be showing");
        }

        [UnityTest]
        public IEnumerator ASettledChange_IsSavedAtOnce()
        {
            var game = Boot();
            yield return null;

            game.State.Earn(25);
            var reloaded = new SaveStore(_folder).Load();
            Assert.That(reloaded.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll + 25));
        }

        [UnityTest]
        public IEnumerator TheDebugPanel_OpensAndDrawsEverySection()
        {
            var game = Boot();
            yield return null;

            var panel = game.GetComponent<DebugPanel>();
            Assert.That(panel, Is.Not.Null, "every build should carry the debug panel");
            panel.Open();
            game.State.Earn(10);
            yield return null;
            Assert.That(panel.IsOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator APlacesBackdrop_LeavesTheSwipeAloneUnlessLookAroundIsOn()
        {
            SaveAt(Checkpoints.NightOneDone);
            Boot();
            yield return null;

            var look = UnityEngine.Object.FindAnyObjectByType<Starflare.Ui.LookAround>();
            Assert.That(look, Is.Not.Null, "the boot should land on a place screen");
            look.On = false;
            Assert.That(DebugPanel.Drags(look.gameObject), Is.False, "a backdrop that isn't panning shouldn't block the swipe");
            look.On = true;
            Assert.That(DebugPanel.Drags(look.gameObject), Is.True, "while you look around, the drag pans the plate");
        }

        [UnityTest]
        public IEnumerator TheDebugPanel_SlidesUpFromTheBottomAndAwayAgain()
        {
            var game = Boot();
            yield return null;

            var panel = game.GetComponent<DebugPanel>();
            var sheet = (RectTransform)panel.transform.Find("Debug Canvas/Debug Panel/Sheet");
            panel.Open();
            Assert.That(sheet.anchoredPosition.y, Is.LessThan(0), "the sheet should start below the screen");
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(sheet.anchoredPosition.y, Is.EqualTo(0).Within(0.01f), "the sheet should have slid all the way up");

            panel.transform.Find("Debug Canvas/Debug Panel/Backdrop").GetComponent<Button>().onClick.Invoke();
            Assert.That(panel.IsOpen, Is.False);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(sheet.gameObject.activeInHierarchy, Is.False, "the sheet should be gone once it slides off");
        }

        [UnityTest]
        public IEnumerator PullingIntoBridgeheadTheFirstTime_PlaysTheStopOnTheWayOver()
        {
            SaveAt(Checkpoints.OverTheBridge);
            var game = Boot();
            yield return null;

            Assert.That(game.State.Place, Is.EqualTo(Bridgehead.PlaceId));
            Assert.That(game.GetComponent<StoryPlayer>().IsPlaying, Is.True, "Mitch's first scene should be playing");
            Assert.That(game.GetComponent<Bridgehead>().OnMap, Is.True);
        }

        [UnityTest]
        public IEnumerator ANightAfterMeetingMitch_PlaysTheTruckerOnce()
        {
            SaveAt(Checkpoints.TruckerAtThePumps);
            var game = Boot();
            yield return null;

            Assert.That(game.GetComponent<StoryPlayer>().IsPlaying, Is.True, "the trucker should be at the pumps");
        }

        [UnityTest]
        public IEnumerator ArrivingAtTheFlareTheFirstTime_PlaysCoffeeWithGus()
        {
            SaveAt(Checkpoints.AtTheFlare);
            var game = Boot();
            yield return null;

            Assert.That(game.State.Place, Is.EqualTo(TheFlare.PlaceId));
            Assert.That(game.GetComponent<TheFlare>().OnMap, Is.True);
            Assert.That(game.GetComponent<StoryPlayer>().IsPlaying, Is.True, "Gus's coffee should be playing");
        }

        [UnityTest]
        public IEnumerator ARegularsVisit_IsGreetedAtTheDoors()
        {
            SaveAt(Checkpoints.ARegular);
            var game = Boot();
            yield return null;

            Assert.That(game.State.Place, Is.EqualTo(TheFlare.PlaceId));
            Assert.That(game.GetComponent<StoryPlayer>().IsPlaying, Is.True, "whoever's at the doors should be saying hello");
        }

        [UnityTest]
        public IEnumerator DaysAfterTheLie_RayComesToYouAtTheFlare()
        {
            SaveAt(Checkpoints.ToldRaffySettled);
            var game = Boot();
            yield return null;

            Assert.That(game.State.Place, Is.EqualTo(TheFlare.PlaceId));
            Assert.That(game.GetComponent<StoryPlayer>().IsPlaying, Is.True, "Ray should be at your table");
        }

        /// <summary>
        /// Coffee with Gus, played to its end, is saved as a conversation with him and shows on
        /// his page in Contacts (Mike, 2026-12-18).
        /// </summary>
        [UnityTest]
        public IEnumerator AScene_IsSavedAsAConversation_AndShowsInContacts()
        {
            SaveAt(Checkpoints.AtTheFlare);
            var game = Boot();
            yield return null;
            var player = game.GetComponent<StoryPlayer>();
            Assert.That(player.IsPlaying, Is.True, "Gus's coffee should be playing");

            for (int i = 0; i < 300 && player.IsPlaying; i++)
            {
                var choice = player.transform.GetComponentsInChildren<Button>()
                    .FirstOrDefault(b => b.transform.parent != null && b.transform.parent.name == "Choices" && b.IsInteractable());
                if (choice != null) choice.onClick.Invoke();
                else player.GetComponentsInChildren<Button>(true).First(b => b.name == "Backdrop").onClick.Invoke();
                yield return null;
            }
            Assert.That(player.IsPlaying, Is.False, "the scene should have played to its end");

            var saved = new SaveStore(_folder).LoadLog().With(StoryContract.People.Gus).ToList();
            Assert.That(saved, Has.Count.EqualTo(1), "saved as the scene ended");
            Assert.That(saved[0].Place, Is.EqualTo(TheFlare.PlaceId));
            Assert.That(saved[0].Lines.Any(l => l.Kind == LineKind.Said && l.Speaker == "GUS"), Is.True);
            Assert.That(saved[0].Lines.Any(l => l.Kind == LineKind.Choice), Is.True, "your choice is in it");

            var city = game.GetComponent<City>();
            city.OpenContacts();
            Assert.That(city.Contacts.Showing, Is.True);
            int gus = city.Contacts.Lines.ToList().IndexOf("Gus");
            Assert.That(gus, Is.GreaterThanOrEqualTo(0), "Gus is in Contacts");
            Assert.That(city.Contacts.Lines.ElementAt(gus + 1), Is.EqualTo("The Starflare"), "where he's found");
        }

        /// <summary>
        /// "Open it" on the envelope's page (Mike, 2026-12-18): the phone goes away, the scene plays
        /// over where you're standing, and you're back on the same screen with the phone to hand.
        /// </summary>
        [UnityTest]
        public IEnumerator OpeningTheEnvelope_FromItems_PlaysWhereYouAre_AndComesBack()
        {
            SaveAt(Checkpoints.LateGame);
            var game = Boot();
            var city = game.GetComponent<City>();
            var player = game.GetComponent<StoryPlayer>();
            for (int i = 0; i < 300 && !PlaceScreen(game).activeSelf; i++) yield return null;
            Assert.That(PlaceScreen(game).activeSelf, Is.True, "standing at the Lanes");
            string[] Actions() => PlaceScreen(game).GetComponentsInChildren<TMPro.TMP_Text>().Select(x => x.text).ToArray();
            var before = Actions();

            city.OpenItems();
            int at = city.Story.Carried().ToList().IndexOf(StoryContract.Items.RaffyEnvelope);
            city.Items.Tiles[at].onClick.Invoke();
            city.Items.ActionButton.onClick.Invoke();
            Assert.That(city.Items.Showing, Is.False, "the phone goes away");
            for (int i = 0; i < 300 && !player.IsPlaying; i++) yield return null;
            Assert.That(player.IsPlaying, Is.True);
            Assert.That(player.GetComponentsInChildren<Image>().Any(i => i.name == "Plate" && i.enabled && i.sprite != null), Is.True,
                "over the place you're in, not black");
            for (int i = 0; i < 300 && player.IsPlaying; i++)
            {
                player.GetComponentsInChildren<Button>(true).First(b => b.name == "Backdrop").onClick.Invoke();
                yield return null;
            }
            for (int i = 0; i < 300 && !PlaceScreen(game).activeSelf; i++) yield return null;
            Assert.That(Actions(), Is.EqualTo(before), "the same screen");
            Assert.That(city.Story.Flag(StoryContract.OpenedEnvelope), Is.True);

            city.OpenItems();
            city.Items.Tiles[at].onClick.Invoke();
            Assert.That(city.Items.ActionButton, Is.Null, "opened once");
        }

        /// <summary>Jobs on the phone takes you to a job's place, the same trip as the Map's (Mike, 2026-12-18).</summary>
        [UnityTest]
        public IEnumerator AJobsPage_TakesYouToItsPlace()
        {
            SaveAt(Checkpoints.CarryingCoupons);
            var city = Boot().GetComponent<City>();
            for (int i = 0; i < 300 && !PlaceScreen(city.GetComponent<Playthrough>()).activeSelf; i++) yield return null;
            city.Story.Set(StoryContract.OfferedBarBack, true);
            int before = city.State.Clock.Stamp;

            city.OpenJobs();
            Assert.That(city.Jobs.Showing, Is.True);
            Assert.That(city.Jobs.Lines, Does.Contain("Coupons for Juan").And.Contain("Bar-back shift"));
            city.Jobs.Rows[1].onClick.Invoke();
            city.Jobs.GoButton.onClick.Invoke();
            for (int i = 0; i < 300 && city.State.Place != KasiasTap.PlaceId; i++) yield return null;
            Assert.That(city.State.Place, Is.EqualTo(KasiasTap.PlaceId));
            Assert.That(city.Jobs.Showing, Is.False, "the phone goes away");
            Assert.That(city.State.Clock.Stamp - before, Is.EqualTo(30));
        }

        /// <summary>The Wallet's tile opens it, and a debt's page makes the same trip (Mike, 2026-12-18).</summary>
        [UnityTest]
        public IEnumerator TheWallet_OpensFromHome_AndADebtsPageTakesYouThere()
        {
            SaveAt(Checkpoints.CarryingCoupons);
            var city = Boot().GetComponent<City>();
            for (int i = 0; i < 300 && !PlaceScreen(city.GetComponent<Playthrough>()).activeSelf; i++) yield return null;
            city.State.Borrow(50);

            city.OpenPhone();
            city.Home.Tiles[City.WalletApp].onClick.Invoke();
            Assert.That(city.Home.Showing, Is.False);
            Assert.That(city.Wallet.Showing, Is.True);
            Assert.That(city.Wallet.Lines, Does.Contain("Kasia's ledger").And.Contain("Owed $50"));
            city.Wallet.Rows[0].onClick.Invoke();
            city.Wallet.GoButton.onClick.Invoke();
            for (int i = 0; i < 300 && city.State.Place != KasiasTap.PlaceId; i++) yield return null;
            Assert.That(city.State.Place, Is.EqualTo(KasiasTap.PlaceId));
            Assert.That(city.Wallet.Showing, Is.False, "the phone goes away");
        }

        /// <summary>A save at this checkpoint, the way the debug panel leaves one.</summary>
        /// <summary>
        /// Juan's invitation the whole way (Mike, 2026-12-18): it comes with the hour, a banner and a
        /// count say so, the banner opens it, and yes is in the story and the save.
        /// </summary>
        [UnityTest]
        public IEnumerator ATextComes_WithABannerAndACount_AndYourAnswerIsSaved()
        {
            SaveAt(Checkpoints.JuansInvitation);
            var game = Boot();
            yield return null;
            var city = game.GetComponent<City>();
            Assert.That(city.UnreadOnPhone, Is.Zero, "an old save has no backlog");

            game.State.PassTime(45);
            Assert.That(city.UnreadOnPhone, Is.Zero, "not till a place's screen comes up");
            city.Begin();
            for (int i = 0; i < 300 && !city.Banner.Showing; i++) yield return null;
            Assert.That(city.UnreadOnPhone, Is.EqualTo(1));
            Assert.That(city.Banner.Showing, Is.True);

            city.Banner.Button.onClick.Invoke();
            Assert.That(city.Messages.Open, Is.EqualTo(StoryContract.People.Juan));
            Assert.That(city.UnreadOnPhone, Is.Zero, "read");
            city.Messages.Replies[0].onClick.Invoke();
            Assert.That(city.Messages.Replies, Is.Empty);

            var saved = new SaveStore(_folder).LoadInbox(0);
            Assert.That(saved.LastOf(StoryContract.Texts.JuanGame).Answered, Is.EqualTo(Answer.Yes));
            Assert.That(game.Story.Int(StoryContract.JuanGameDay), Is.EqualTo(game.State.Clock.Day));
        }

        void SaveAt(Checkpoint checkpoint)
        {
            var saves = new SaveStore(_folder);
            var state = new PlayerState();
            var story = StoryBridge.Load(null, state);
            checkpoint.Apply(state, story);
            saves.Save(state);
            saves.SaveStory(story.SaveJson());
        }

        Playthrough Boot()
        {
            _root = new GameObject("Playthrough", typeof(Playthrough));
            return _root.GetComponent<Playthrough>();
        }

        static GameObject PlaceScreen(Playthrough game) => game.transform.Find("Place Canvas").gameObject;
    }
}
