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
    }
}

#endif
