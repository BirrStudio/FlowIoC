using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Modules.AnalyticsModule.Enums;

namespace Modules.AnalyticsModule.Data.ValueObjects
{
    /// <summary>
    /// One named value on an event. Four scalar kinds and a Map of named children, one constructor
    /// each; the SDK decides how each kind travels.
    /// </summary>
    public readonly struct AnalyticsParameterVO
    {
        public readonly string Name;
        public readonly AnalyticsParameterKind Kind;
        public readonly string StringValue;
        public readonly long LongValue;
        public readonly double DoubleValue;
        public readonly bool BoolValue;
        private readonly IReadOnlyList<AnalyticsParameterVO> _children;

        public AnalyticsParameterVO(string name, string value) : this(name, AnalyticsParameterKind.String, value, 0, 0, false, null)
        {
        }

        public AnalyticsParameterVO(string name, long value) : this(name, AnalyticsParameterKind.Long, null, value, 0, false, null)
        {
        }

        public AnalyticsParameterVO(string name, double value) : this(name, AnalyticsParameterKind.Double, null, 0, value, false, null)
        {
        }

        public AnalyticsParameterVO(string name, bool value) : this(name, AnalyticsParameterKind.Bool, null, 0, 0, value, null)
        {
        }

        /// <summary>A Map: <c>rv { offer=1, show=1, reward=0 }</c>. The children are copied.</summary>
        public AnalyticsParameterVO(string name, IEnumerable<AnalyticsParameterVO> children)
            : this(name, AnalyticsParameterKind.Map, null, 0, 0, false, new List<AnalyticsParameterVO>(children ?? Array.Empty<AnalyticsParameterVO>()))
        {
        }

        private AnalyticsParameterVO(string name, AnalyticsParameterKind kind, string stringValue, long longValue, double doubleValue, bool boolValue,
            IReadOnlyList<AnalyticsParameterVO> children)
        {
            Name = name;
            Kind = kind;
            StringValue = stringValue;
            LongValue = longValue;
            DoubleValue = doubleValue;
            BoolValue = boolValue;
            _children = children;
        }

        /// <summary>A Map's named values; empty for every other kind.</summary>
        public IReadOnlyList<AnalyticsParameterVO> Children => _children ?? Array.Empty<AnalyticsParameterVO>();

        /// <summary>The value as the console shows it.</summary>
        public string ValueText => Kind switch
        {
            AnalyticsParameterKind.Long => LongValue.ToString(CultureInfo.InvariantCulture),
            AnalyticsParameterKind.Double => DoubleValue.ToString(CultureInfo.InvariantCulture),
            AnalyticsParameterKind.Bool => BoolValue ? "true" : "false",
            AnalyticsParameterKind.Map => MapText(),
            _ => StringValue ?? string.Empty
        };

        /// <summary>The same value under another name; what the trimmer builds.</summary>
        public AnalyticsParameterVO Renamed(string name) => new(name, Kind, StringValue, LongValue, DoubleValue, BoolValue, _children);

        /// <summary>The same parameter with a shorter string; what the trimmer builds.</summary>
        public AnalyticsParameterVO Shortened(string stringValue) => new(Name, Kind, stringValue, LongValue, DoubleValue, BoolValue, _children);

        private string MapText()
        {
            var text = new StringBuilder("{");
            IReadOnlyList<AnalyticsParameterVO> children = Children;

            for (int i = 0; i < children.Count; i++)
            {
                if (i > 0)
                    text.Append(", ");

                text.Append(children[i].Name).Append('=').Append(children[i].ValueText);
            }

            return text.Append('}').ToString();
        }
    }
}
