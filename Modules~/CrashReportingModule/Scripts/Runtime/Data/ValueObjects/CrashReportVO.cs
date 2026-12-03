using System;

namespace Modules.CrashReportingModule.Data.ValueObjects
{
    /// <summary>One thing for the crash SDK: a non-fatal exception, or a breadcrumb when Exception is null.</summary>
    public class CrashReportVO
    {
        public Exception Exception { get; }

        public string Message { get; }

        /// <summary>True for an error line taken from Unity's log rather than handed in by the game.</summary>
        public bool IsLoggedError { get; }

        /// <summary>What two reports of one fault share, so the second in a session is dropped.</summary>
        public string Key => Exception != null ? Exception.GetType().Name + ": " + Exception.Message : null;

        private CrashReportVO(Exception exception, string message, bool isLoggedError)
        {
            Exception = exception;
            Message = message;
            IsLoggedError = isLoggedError;
        }

        public static CrashReportVO Of(Exception exception) => new(exception, exception.Message, false);

        public static CrashReportVO LoggedError(Exception exception) => new(exception, exception.Message, true);

        public static CrashReportVO Breadcrumb(string message) => new(null, message, false);

        public override string ToString() => Exception != null ? "non-fatal " + Key : "breadcrumb " + Message;
    }
}
