using System;
using System.Text.RegularExpressions;

namespace Modules.CrashReportingModule.Services
{
    /// <summary>
    /// An error line from Unity's log, carried as an exception so the crash SDK can report it as a
    /// non-fatal: the line is the message, and the stack trace Unity recorded with it is the trace
    /// the console groups the reports by. The console's colour tags are taken off the line, so the
    /// report reads as plain text.
    /// </summary>
    public class LoggedErrorException : Exception
    {
        private readonly string _stackTrace;

        public LoggedErrorException(string message, string stackTrace) : base(StripRichText(message))
        {
            _stackTrace = stackTrace;
        }

        private static string StripRichText(string message) =>
            string.IsNullOrEmpty(message) ? message : Regex.Replace(message, "</?(color|b|i|size)[^>]*>", string.Empty);

        public override string StackTrace => string.IsNullOrEmpty(_stackTrace) ? base.StackTrace : _stackTrace;
    }
}
