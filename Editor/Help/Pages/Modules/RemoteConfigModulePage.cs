#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Icons;

namespace FlowIoC.Editor.Help.Pages.Modules
{
    /// <summary>
    /// The remote config module: the getters with the caller's own default, the launch fetch, the
    /// Firebase plug and its define, and the step a loading sequence waits on.
    /// </summary>
    internal class RemoteConfigModulePage : ModulePage
    {
        private readonly HelpImages _images = new HelpImages();

        public override string ModuleFolderName => "RemoteConfigModule";

        public override string Category => "Publishing";

        public override string Title => "Remote Config Module";

        public override string Subtitle => "Values the publisher sets from a console, read with your own default - Firebase, or your own backend";

        public override FlowIcon Icon => FlowIcon.Download;

        public override IReadOnlyList<HelpTab> MoreTabs => new[]
        {
            new HelpTab("Setup", DrawSetup,
                "The Root in the boot scene, CD_RemoteConfig on its adapter, the Firebase plug on its Sub Context Types.",
                "With no plug the module still runs: every fetch answers NoProvider and the getters answer "
                + "the editor values in the Editor, nothing in a build. With the define missing the plug is "
                + "not compiled and the Root reports a context it cannot find."),
            new HelpTab("Usage", DrawUsage,
                "Read with your own default; wait for the launch fetch where a flow needs this launch's values.",
                "A key with no value answers null or false, so the default the game ships is the one in its code."),
            new HelpTab("Providers", DrawProviders,
                "The socket, the shipped Firebase plug, and your own.",
                "A provider fetches, activates and hands on what the backend set; the module decides the rest.")
        };

        public override string InstalledHint =>
            "Drop RemoteConfigServiceRoot and FirebaseInitServiceRoot into your boot scene, add "
            + "FirebaseRemoteConfigServiceContext to its Sub Context Types, and read with TryGet and your own default; the Setup tab has the steps.";

        public override string BodyHeadline =>
            "A value the publisher changes in a console reaches the game without a new build.";

        public override string BodyTagline =>
            "An interstitial cap, a banner switch, a level's tuning as JSON - fetched and activated at launch, "
            + "kept for the next launch, and read with the default the game would use without it.";

        public override void DrawBody(HelpPainter painter)
        {
            painter.Image(_images.Get("RemoteConfigTestScene.png"),
                "RemoteConfigTestScene in play: the two editor values the test asset files, read the way a game reads them.");

            painter.Separator();
            painter.SubHeading("What it gives you");
            painter.Bullet(
                "IRemoteConfigService: GetString, TryGetBool, TryGetLong, TryGetDouble, the active values and "
                + "the last fetch's status. A Service, so any module references Modules.RemoteConfig and injects it.");
            painter.Bullet(
                "A key the backend never set answers null or false - Firebase's own static defaults are not "
                + "values - so the caller's default holds.");
            painter.Bullet(
                "A fetch and activate at launch, after the values an earlier launch activated are already "
                + "readable. The cache interval is 12 hours in a release build and none in the Editor and a "
                + "Development Build.");
            painter.Bullet(
                "Two steps a game binds: Commands.WaitUntilFetched in a loading sequence, and Commands.FetchNow, "
                + "which is also a Device Debugger button.");
            painter.Bullet(
                "Editor values in CD_RemoteConfig, on top of the provider's values in the Editor only - a "
                + "test scene files a copy with the values it needs.");

            painter.Separator();
            painter.SubHeading("Its signals");
            painter.Bullet("Outgoing.Activated - the active values changed: the persisted ones at launch, or a fetch that brought new ones.");
            painter.Bullet("Outgoing.Fetched(bool) - a fetch ended; true when it succeeded.");
            painter.Bullet("Outgoing.ActiveValuesText and StatusText - the Device Debugger's Active values and Last fetch rows.");
        }

        private void DrawSetup(HelpPainter painter)
        {
            painter.SubHeading("The Root");
            painter.Bullet(
                "RemoteConfigServiceRoot into the scene the game boots from, Initialize Order -82. CD_RemoteConfig "
                + "ships filed on its adapter: MinimumFetchIntervalSeconds 43200, NoIntervalInDevelopment on, "
                + "FetchTimeoutSeconds 10, no editor values.");
            painter.Image(_images.Get("RemoteConfigRootAdapter.png"),
                "Its adapter as it ships: CD_RemoteConfig in the Scriptable Map.");

            painter.Separator();
            painter.SubHeading("The Firebase plug");
            painter.Note(
                "Important: the plug is an entry on RemoteConfigServiceRoot's Sub Context Types: Add Sub Context > "
                + "FirebaseRemoteConfigServiceContext, with AutoSetup left on - a Root runs a sub-context's Setup "
                + "only when the entry says so. With no entry, or an unticked one, nothing is fetched; the log "
                + "says 'no provider is plugged' and nothing else complains.");
            painter.Note(
                "The plug compiles only when com.google.firebase.remote-config is in the manifest (the SDK's "
                + "tgz). From the .unitypackage instead, add FLOWIOC_FIREBASE_REMOTE_CONFIG to Scripting Define "
                + "Symbols. A missing define is a missing class, and the Root reports 'Context Type couldn't "
                + "find!' at play.");
            painter.Note(
                "Important: the plug waits on FirebaseInitServiceRoot, from the Firebase Init module, which "
                + "checks Firebase once for the whole app. Without that Root in the scene the plug logs "
                + "'IFirebaseInitService is not bound' in Setup and is not plugged: nothing is fetched.");
            painter.Note(
                "Firebase's own setup is its own: google-services.json and GoogleService-Info.plist. In the "
                + "Editor without them Firebase reports its missing options, the plug warns once, and every "
                + "fetch is Failed - the editor values still answer.");

            painter.Separator();
            painter.SubHeading("The defaults in the console");
            painter.Paragraph(
                "Set each key's default in the Firebase console to the value the game already uses. The "
                + "module hands on only what the backend set, so a key missing there answers null and the "
                + "game's own default holds - the two should agree.");
        }

        private void DrawUsage(HelpPainter painter)
        {
            painter.SubHeading("Read with your own default");
            painter.Code(
                "[Inject] private IRemoteConfigService _remoteConfig { get; set; }\n"
                + "\n"
                + "public override void Execute()\n"
                + "{\n"
                + "    long timeCap = _remoteConfig.TryGetLong(\"time_cap\", out long cap) ? cap : 60;\n"
                + "    bool banner  = !_remoteConfig.TryGetBool(\"banner_enabled\", out bool on) || on;\n"
                + "    string json  = _remoteConfig.GetString(\"interstitial_values\");   // null: none\n"
                + "}",
                "In a Command of the module that uses the value. Bools read true/1/yes/on and false/0/no/off; "
                + "numbers in the invariant culture.");

            painter.Separator();
            painter.SubHeading("Start on this launch's values");
            painter.Code(
                "CommandBinder.Bind(_signals.Incoming.Load)\n"
                + "    .ToSequence<IRemoteConfigService.Commands.WaitUntilFetched>()\n"
                + "    .ToSequence<ApplyTuningCommand>()\n"
                + "    .ToSequence<OpenMainScreenCommand>();",
                "It carries on once the launch fetch has ended - at once if it already has - and after "
                + "FetchTimeoutSeconds at the latest.");
            painter.Paragraph(
                "A fetch that lands after the wait still activates and announces Outgoing.Activated. A module "
                + "whose value can change while the game runs has a Connector carry Activated to its own "
                + "re-read; one that reads once at boot gets the new value next launch.");

            painter.Separator();
            painter.SubHeading("Fetch again");
            painter.Code(
                ".ToSequence<IRemoteConfigService.Commands.FetchNow>()",
                "Past the cache, then activate; every outcome carries on, and Status says how it went. The "
                + "Device Debugger has the same button under Remote Config.");
        }

        private void DrawProviders(HelpPainter painter)
        {
            painter.SubHeading("The socket");
            painter.Code(
                "public interface IRemoteConfigProvider\n"
                + "{\n"
                + "    string Name { get; }\n"
                + "    void Initialize(Action<bool> ready);   // once, on the main thread\n"
                + "    IReadOnlyDictionary<string, string> ActiveValues { get; }   // what the backend set\n"
                + "    void FetchAndActivate(TimeSpan minimumInterval, TimeSpan timeout,\n"
                + "                          Action<RemoteConfigFetchResult> done);\n"
                + "}",
                "One provider: a second Plug is refused with an error naming both.");

            painter.Separator();
            painter.SubHeading("The shipped plug");
            painter.Table(new[] {"Plug", "Assembly", "Define", "Set by"},
                new[]
                {
                    "Firebase Remote Config", "Modules.FirebaseRemoteConfig", "FLOWIOC_FIREBASE_REMOTE_CONFIG",
                    "a version define on com.google.firebase.remote-config; by hand for the .unitypackage"
                });
            painter.Paragraph(
                "It retries Firebase's dependency check 20 times every half second, as the Analytics plug "
                + "does, then EnsureInitializedAsync so the values an earlier launch activated are readable. "
                + "Each fetch sets the interval and timeout, fetches, then activates; a throttled fetch "
                + "answers Throttled, anything else Failed, with one warning.");

            painter.Separator();
            painter.SubHeading("Your own plug");
            painter.Paragraph(
                "One class behind the socket and one hosted context whose Setup gets IRemoteConfigService "
                + "and calls Plug, and whose DestroyContext calls Unplug, listed on RemoteConfigServiceRoot - "
                + "FirebaseRemoteConfigServiceContext is the worked example.");
        }
    }
}

#endif
