#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace FlowIoC.Editor.ModuleCards
{
    /// <summary>
    /// The shipped modules a module cannot compile without, named on its card above the generated
    /// block, one line each, by the folder the module ships under:
    ///
    /// <code>
    /// Requires: FirebaseInitModule
    /// </code>
    ///
    /// The line goes on the card of the part that needs it - a plug's card for a plug - and the
    /// Module Library reads every card in a module's payload. Installing or updating the module
    /// installs a required module the project does not have, because the module's asmdef references
    /// its assembly and a missing one stops the whole project compiling.
    /// </summary>
    internal class ModuleCardRequiresLine
    {
        private const string BLOCK_BEGIN = "<!-- FLOWIOC:BEGIN";

        private static readonly Regex _line = new Regex(
            @"^\s*Requires:\s*(?<value>\S.*?)\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>Every module the card's Requires lines name, in the order written.</summary>
        internal IReadOnlyList<string> Read(string cardText)
        {
            var modules = new List<string>();

            foreach (string line in (cardText ?? string.Empty).Replace("\r\n", "\n").Split('\n'))
            {
                if (line.TrimStart().StartsWith(BLOCK_BEGIN, StringComparison.Ordinal))
                    break;

                Match match = _line.Match(line);

                if (match.Success && !modules.Contains(match.Groups["value"].Value))
                    modules.Add(match.Groups["value"].Value);
            }

            return modules;
        }
    }
}

#endif
