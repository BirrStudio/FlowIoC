using System;
using Modules.CrashReportingModule.Data.ValueObjects;

namespace Modules.CrashReportingModule.Services
{
    /// <summary>
    /// The crash SDK behind the service - the socket. One provider is plugged, by its own hosted
    /// context in Setup, and asked to initialize once the service launches. It sends what it is
    /// given and never throws back; whether to send is decided before it is asked. A failure in it
    /// is a warning, never an error: an error line would come straight back as a report.
    /// </summary>
    public interface ICrashReportingProvider
    {
        /// <summary>The name the console shows - "Firebase Crashlytics", "Log".</summary>
        string Name { get; }

        /// <summary>
        /// Brings the SDK up and reports once, on the main thread, whether it is usable. Until the
        /// report the service queues; a false report drops the queue.
        /// </summary>
        void Initialize(Action<bool> ready);

        /// <summary>A non-fatal exception, or a breadcrumb when the report carries none.</summary>
        void Send(CrashReportVO report);

        /// <summary>Crashes on purpose: an uncaught exception, or with native a process abort.</summary>
        void CrashForTest(bool native);
    }
}
