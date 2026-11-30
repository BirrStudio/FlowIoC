#if UNITY_EDITOR

using System;
using System.Text.RegularExpressions;

namespace FlowIoC.Editor.ModuleCards
{
    /// <summary>
    /// The line a card carries above the generated block when the module it describes is the
    /// game's once installed:
    ///
    /// <code>
    /// Update: never
    /// </code>
    ///
    /// On a module's own card it means the Module Library offers no update. On a sub module's card -
    /// a screen a versioned module ships, Loading's <c>LoadingScreenModule</c> - it means every
    /// update of the parent leaves that folder to the game: never recorded, compared, written or
    /// deleted.
    /// </summary>
    internal class ModuleCardUpdateLine
    {
        private const string BLOCK_BEGIN = "<!-- FLOWIOC:BEGIN";

        private static readonly Regex _line = new Regex(
            @"^\s*Update:\s*never\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>True when a line above the generated block says Update: never.</summary>
        internal bool InstallsOnce(string cardText)
        {
            foreach (string line in (cardText ?? string.Empty).Replace("\r\n", "\n").Split('\n'))
            {
                if (line.TrimStart().StartsWith(BLOCK_BEGIN, StringComparison.Ordinal))
                    return false;

                if (_line.IsMatch(line))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// The card with the line above its generated block - or at its end when it has none - and
        /// a blank line either side; a card that already says it comes back as it was. An update
        /// uses it on a sub module installed before the rule, whose card would otherwise never say
        /// what the record knows.
        /// </summary>
        internal string Mark(string cardText)
        {
            string text = cardText ?? string.Empty;

            if (InstallsOnce(text))
                return text;

            string newLine = text.IndexOf("\r\n", StringComparison.Ordinal) >= 0 ? "\r\n" : "\n";
            var lines = new System.Collections.Generic.List<string>(text.Replace("\r\n", "\n").Split('\n'));

            int blockAt = lines.FindIndex(line => line.TrimStart().StartsWith(BLOCK_BEGIN, StringComparison.Ordinal));
            int insertAt = blockAt < 0 ? lines.Count : blockAt;

            // The blank lines before the insertion point are folded to one, then the line, then a
            // blank before whatever follows.
            while (insertAt > 0 && lines[insertAt - 1].Trim().Length == 0)
            {
                lines.RemoveAt(insertAt - 1);
                insertAt--;
            }

            var inserted = new System.Collections.Generic.List<string> {string.Empty, LINE, string.Empty};

            if (insertAt == 0)
                inserted.RemoveAt(0);

            lines.InsertRange(insertAt, inserted);

            return string.Join(newLine, lines);
        }

        private const string LINE = "Update: never";
    }
}

#endif
