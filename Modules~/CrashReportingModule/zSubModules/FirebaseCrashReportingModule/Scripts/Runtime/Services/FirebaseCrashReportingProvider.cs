using System;
using System.Threading;
using Firebase.Crashlytics;
using FlowIoC.ConsoleModule;
using Modules.CrashReportingModule.Data.ValueObjects;
using Modules.CrashReportingModule.Services;
using Modules.FirebaseInitModule.Services;
using UnityEngine.Diagnostics;

namespace Modules.CrashReportingModule.FirebaseCrashReportingModule.Services
{
    /// <summary>
    /// Firebase Crashlytics. The bring-up waits on FirebaseInit's one dependency check, answered on
    /// the main thread; once Firebase is available every uncaught exception is reported as fatal. A
    /// failure is a warning, never an error: an error line would come straight back as a report.
    /// </summary>
    public class FirebaseCrashReportingProvider : ICrashReportingProvider
    {
        private readonly IFirebaseInitService _firebase;

        public FirebaseCrashReportingProvider(IFirebaseInitService firebase)
        {
            _firebase = firebase;
        }

        public string Name => "Firebase Crashlytics";

        // No check of its own: Firebase refuses a second check while one runs, and checks side by
        // side kept refusing each other at boot. FirebaseInit runs the only one and answers once.
        public void Initialize(Action<bool> ready) => _firebase.WhenReady(available =>
        {
            if (available)
            {
                Crashlytics.ReportUncaughtExceptionsAsFatal = true;
                FlowLogger.Log("Initialize - Crashlytics is up; uncaught exceptions are fatal.");
            }
            else
            {
                FlowLogger.LogWarning("Initialize - Firebase is not available, crashes are not reported.");
            }

            ready(available);
        });

        public void Send(CrashReportVO report)
        {
            try
            {
                if (report.Exception != null)
                    Crashlytics.LogException(report.Exception);
                else
                    Crashlytics.Log(report.Message);
            }
            catch (Exception exception)
            {
                FlowLogger.LogWarning($"Send - Crashlytics threw on {report}: {exception.Message}");
            }
        }

        public void CrashForTest(bool native)
        {
#if UNITY_EDITOR
            FlowLogger.Log($"CrashForTest - would crash ({(native ? "native" : "exception")}); a device build does.");
#else
            if (native)
            {
                Utils.ForceCrash(ForcedCrashCategory.Abort);
                return;
            }

            // Thrown from the next frame's synchronization context, outside every Command, so nothing
            // catches it and Crashlytics sees it as uncaught.
            SynchronizationContext.Current.Post(_ => throw new InvalidOperationException("Crashlytics test crash"), null);
#endif
        }
    }
}
