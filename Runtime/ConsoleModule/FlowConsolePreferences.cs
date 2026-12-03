using System;
using System.Collections.Generic;

namespace FlowIoC.ConsoleModule
{
    /// <summary>
    /// How much the logger does, as one developer set it: whether anything is recorded at all,
    /// whether it is mirrored into Unity's console, which logs work out where they came from, how
    /// many are kept, and how much the detail panel shows. In the Editor these live in EditorPrefs
    /// and are edited under Preferences ▸ FlowIoC ▸ Flow Console; they used to be fields of a
    /// committed asset, where one developer raising the capture while chasing a flow turned up in
    /// everybody else's diff.
    ///
    /// A player has nobody at the machine, so it reads the defaults written here: logging is on
    /// wherever it compiled in at all - the Editor and a Development Build - and nothing is
    /// mirrored - unless the player was launched with <see cref="LogcatArgument"/>, which mirrors
    /// the plain logs too, so a device test reads the whole flow in logcat:
    /// <c>adb shell am start -n &lt;package&gt;/com.unity3d.player.UnityPlayerActivity -e unity -flowioc-logcat</c>.
    /// Read once and kept, because the logger asks on every line; the setters write
    /// through, so a change is seen at once and survives the next domain reload.
    /// </summary>
    public class FlowConsolePreferences
    {
        private const string Prefix = "FlowIoC.Console.";

        /// <summary>The launch argument that mirrors plain logs into a player's log (logcat on Android).</summary>
        public const string LogcatArgument = "-flowioc-logcat";

        private bool _isLoggingEnabled = true;
        private bool _sendLogsToUnityConsole;
        private bool _deepAnalysis;
        private FlowStackTraceCapture _stackTraceCapture = FlowStackTraceCapture.WarningsAndErrors;
        private int _maxLogCount = 5000;

        public FlowConsolePreferences()
        {
#if UNITY_EDITOR
            _isLoggingEnabled = UnityEditor.EditorPrefs.GetBool(Prefix + nameof(IsLoggingEnabled), _isLoggingEnabled);
            _sendLogsToUnityConsole =
                UnityEditor.EditorPrefs.GetBool(Prefix + nameof(SendLogsToUnityConsole), _sendLogsToUnityConsole);
            _deepAnalysis = UnityEditor.EditorPrefs.GetBool(Prefix + nameof(DeepAnalysis), _deepAnalysis);
            _stackTraceCapture = (FlowStackTraceCapture) UnityEditor.EditorPrefs.GetInt(
                Prefix + nameof(StackTraceCapture), (int) _stackTraceCapture);
            _maxLogCount = UnityEditor.EditorPrefs.GetInt(Prefix + nameof(MaxLogCount), _maxLogCount);
#elif DEVELOPMENT_BUILD
            _sendLogsToUnityConsole = HasArgument(LaunchArguments(), LogcatArgument);
#endif
        }

        /// <summary>Whether any of the launch arguments, each possibly holding several, is exactly this flag.</summary>
        internal static bool HasArgument(IEnumerable<string> arguments, string flag)
        {
            if (arguments == null) return false;

            foreach (string argument in arguments)
            {
                if (string.IsNullOrEmpty(argument)) continue;

                foreach (string token in argument.Split(new[] {' ', '\t', '"'}, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (string.Equals(token, flag, StringComparison.Ordinal))
                        return true;
                }
            }

            return false;
        }

#if !UNITY_EDITOR && DEVELOPMENT_BUILD
        /// <summary>
        /// The process's command line, and on Android the "unity" extra of the intent that started
        /// the activity, read directly, because whether a player's command line carries it differs
        /// by Unity version. Any failure reads as no arguments: the default stays.
        /// </summary>
        private static List<string> LaunchArguments()
        {
            var arguments = new List<string>();

            try
            {
                arguments.AddRange(Environment.GetCommandLineArgs());
            }
            catch (Exception)
            {
                // A player that does not expose its command line simply has none.
            }

#if UNITY_ANDROID
            try
            {
                using var player = new UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<UnityEngine.AndroidJavaObject>("currentActivity");
                using var intent = activity?.Call<UnityEngine.AndroidJavaObject>("getIntent");
                string extra = intent?.Call<string>("getStringExtra", "unity");
                if (!string.IsNullOrEmpty(extra)) arguments.Add(extra);
            }
            catch (Exception)
            {
                // No activity or no intent: no extra.
            }
#endif

            return arguments;
        }
#endif

        /// <summary>The master switch. Off, nothing is recorded and nothing is mirrored; a warning and an error still reach Unity's console.</summary>
        public bool IsLoggingEnabled
        {
            get => _isLoggingEnabled;
            set => Set(ref _isLoggingEnabled, value, nameof(IsLoggingEnabled));
        }

        /// <summary>
        /// Mirror the plain logs into Unity's own console as well, for the two side by side - each
        /// only while its channel is on. Warnings and errors are never gated on this: they reach
        /// Unity's console whether it is on or off.
        /// </summary>
        public bool SendLogsToUnityConsole
        {
            get => _sendLogsToUnityConsole;
            set => Set(ref _sendLogsToUnityConsole, value, nameof(SendLogsToUnityConsole));
        }

        /// <summary>
        /// Whether the detail panel shows the class and the whole stack trace, or only the source
        /// line. Editor-only: a device builds no trace to show.
        /// </summary>
        public bool DeepAnalysis
        {
            get => _deepAnalysis;
            set => Set(ref _deepAnalysis, value, nameof(DeepAnalysis));
        }

        /// <summary>
        /// Which logs work out where they came from. Capturing a source means building the whole
        /// managed stack as a string and picking it apart, and the framework logs every signal,
        /// injection and command - so this is the most expensive thing the console does. Warnings
        /// and errors are the ones somebody follows back, so they are what it is spent on by
        /// default. Raise it to Always while following a flow.
        /// </summary>
        public FlowStackTraceCapture StackTraceCapture
        {
            get => _stackTraceCapture;
            set
            {
                if (_stackTraceCapture == value) return;

                _stackTraceCapture = value;
#if UNITY_EDITOR
                UnityEditor.EditorPrefs.SetInt(Prefix + nameof(StackTraceCapture), (int) value);
#endif
            }
        }

        /// <summary>
        /// How many logs the console keeps. The oldest are dropped past this, so a long play
        /// session does not hold every log it ever wrote. Zero keeps all of them.
        /// </summary>
        public int MaxLogCount
        {
            get => _maxLogCount;
            set
            {
                int clamped = value < 0 ? 0 : value;
                if (_maxLogCount == clamped) return;

                _maxLogCount = clamped;
#if UNITY_EDITOR
                UnityEditor.EditorPrefs.SetInt(Prefix + nameof(MaxLogCount), clamped);
#endif
            }
        }

        private static void Set(ref bool field, bool value, string name)
        {
            if (field == value) return;

            field = value;
#if UNITY_EDITOR
            UnityEditor.EditorPrefs.SetBool(Prefix + name, value);
#endif
        }
    }
}
