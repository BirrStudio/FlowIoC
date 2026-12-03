using System;

namespace Modules.CrashReportingModule.Services
{
    /// <summary>
    /// The module's one counterpart. Uncaught exceptions and native crashes need nothing from a game:
    /// the plugged SDK reports them as fatal by itself. Every error logged through
    /// FlowLogger.LogError is reported as a non-fatal on its own, so a caught error that is already
    /// logged needs no second call; LogException is for one a game catches and keeps quiet about.
    /// The steps a game binds sit under <see cref="Commands"/>, one file each beside this one.
    /// </summary>
    public partial interface ICrashReportingService
    {
        /// <summary>A caught exception, reported as a non-fatal. Queued until the provider is up.</summary>
        void LogException(Exception exception);

        /// <summary>A breadcrumb: shown beside the next report from this session, never reported alone.</summary>
        void Log(string message);

        /// <summary>Puts a provider in the socket. Called by a plug's hosted context in Setup.</summary>
        void Plug(ICrashReportingProvider provider);

        /// <summary>Takes a provider out again, from the plug's DestroyContext.</summary>
        void Unplug(ICrashReportingProvider provider);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        /// <summary>Crashes on purpose, to check that reports reach the console. Never compiled into a release build.</summary>
        void CrashForTest(bool native);
#endif

        /// <summary>
        /// The steps a game binds in a sequence of its own. They sit inside the interface so that
        /// the one name a game knows - the Service it injects - is also where its steps are found.
        /// </summary>
        public static partial class Commands
        {
        }
    }
}
