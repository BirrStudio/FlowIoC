using System;
using Modules.AnalyticsModule.Enums;
using UnityEngine;

namespace Modules.AnalyticsModule.Data.ValueObjects
{
    /// <summary>
    /// One filter rule from CD_Analytics: which provider, which event, optionally which parameter
    /// value, and whether a match is kept from that provider or is the only thing it receives.
    /// Only Log is filtered; user id, user properties, consent and ResetData reach every provider.
    /// </summary>
    [Serializable]
    public class AnalyticsFilterCVO
    {
        [Tooltip("The provider's Name, as its plug reports it - Firebase, Facebook, Birr, or a game's own plug. A name no plugged provider carries is reported at launch.")]
        public string Provider;

        [Tooltip("The event name, matched exactly.")]
        public string Event;

        [Tooltip("Optional. Empty: the rule matches every event of that name. Set: only events carrying this parameter with Value.")]
        public string Parameter;

        [Tooltip("The parameter's value as text, compared with its invariant form - quit, 0, 1.5, true.")]
        public string Value;

        public AnalyticsFilterAction Action;

        /// <summary>A rule with no provider or no event can match nothing; it is reported at launch.</summary>
        public bool IsComplete => !string.IsNullOrEmpty(Provider) && !string.IsNullOrEmpty(Event);

        /// <summary>The event carries this rule's name and, when the rule names a parameter, that parameter with this value.</summary>
        public bool Matches(AnalyticsEventVO analyticsEvent)
        {
            if (!IsComplete || analyticsEvent == null || !string.Equals(analyticsEvent.Name, Event, StringComparison.Ordinal))
                return false;

            if (string.IsNullOrEmpty(Parameter))
                return true;

            foreach (AnalyticsParameterVO parameter in analyticsEvent.Parameters)
            {
                if (string.Equals(parameter.Name, Parameter, StringComparison.Ordinal)
                    && string.Equals(parameter.ValueText, Value ?? string.Empty, StringComparison.Ordinal))
                    return true;
            }

            return false;
        }

        /// <summary><c>Exclude level_end { result=quit }</c> - the rule as the console names it.</summary>
        public override string ToString() => string.IsNullOrEmpty(Parameter)
            ? $"{Action} {Event}"
            : $"{Action} {Event} {{ {Parameter}={Value} }}";
    }
}
