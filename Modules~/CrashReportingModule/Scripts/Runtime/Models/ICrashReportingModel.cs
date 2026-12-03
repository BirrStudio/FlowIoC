using System.Collections.Generic;
using Modules.CrashReportingModule.Data.ValueObjects;
using Modules.CrashReportingModule.Enums;
using Modules.CrashReportingModule.Services;

namespace Modules.CrashReportingModule.Models
{
    /// <summary>
    /// The provider in the socket, whether it is up, the reports waiting for it, and which faults
    /// this session has already reported, so an error logged every frame is one report rather than
    /// a flood.
    /// </summary>
    internal interface ICrashReportingModel
    {
        CrashReportingSettingsCVO Settings { get; }

        /// <summary>The plugged provider, or the built-in log provider when none is.</summary>
        ICrashReportingProvider Provider { get; }

        bool IsPlugged { get; }

        bool IsLaunched { get; }

        CrashReportingState State { get; }

        void Plug(ICrashReportingProvider provider);

        void Unplug();

        void MarkLaunched();

        void MarkReady();

        void MarkFailed();

        /// <summary>
        /// True when the report should go out: a breadcrumb always, a non-fatal the first time its
        /// fault is seen this session, while the session's cap allows.
        /// </summary>
        bool Accept(CrashReportVO report);

        /// <summary>Keeps a report for when the provider is up; past the cap the oldest goes.</summary>
        void Enqueue(CrashReportVO report);

        /// <summary>Hands back the waiting reports, oldest first, and forgets them.</summary>
        IReadOnlyList<CrashReportVO> TakePending();
    }
}
