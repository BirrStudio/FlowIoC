using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Modules.AnalyticsModule.Data.ValueObjects;
using Modules.AnalyticsModule.Enums;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>
    /// The JSON the contract asks for, written by hand: JsonUtility cannot write a nested object
    /// whose keys are data, which <c>boosters {id: count}</c> is. Strings are cut to the
    /// contract's length.
    /// </summary>
    public class BirrJsonWriter
    {
        private readonly int _stringLength;

        public BirrJsonWriter(int stringLength) => _stringLength = stringLength;

        /// <summary>An event's parameters as one JSON object - its <c>p</c>.</summary>
        public string WriteParameters(IReadOnlyList<AnalyticsParameterVO> parameters)
        {
            var json = new StringBuilder();
            AppendObject(json, parameters);
            return json.ToString();
        }

        public void AppendObject(StringBuilder json, IReadOnlyList<AnalyticsParameterVO> parameters)
        {
            json.Append('{');

            for (int i = 0; i < parameters.Count; i++)
            {
                if (i > 0)
                    json.Append(',');

                AppendString(json, Cut(parameters[i].Name));
                json.Append(':');
                AppendValue(json, parameters[i]);
            }

            json.Append('}');
        }

        public void AppendString(StringBuilder json, string text)
        {
            json.Append('"');

            foreach (char c in text ?? string.Empty)
            {
                switch (c)
                {
                    case '"': json.Append("\\\""); break;
                    case '\\': json.Append("\\\\"); break;
                    case '\n': json.Append("\\n"); break;
                    case '\r': json.Append("\\r"); break;
                    case '\t': json.Append("\\t"); break;
                    default:
                        if (c < ' ')
                            json.Append("\\u").Append(((int) c).ToString("x4"));
                        else
                            json.Append(c);
                        break;
                }
            }

            json.Append('"');
        }

        public void AppendNumber(StringBuilder json, double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                json.Append('0');
            else
                json.Append(value.ToString("R", CultureInfo.InvariantCulture));
        }

        private void AppendValue(StringBuilder json, AnalyticsParameterVO parameter)
        {
            switch (parameter.Kind)
            {
                case AnalyticsParameterKind.Long:
                    json.Append(parameter.LongValue.ToString(CultureInfo.InvariantCulture));
                    break;
                case AnalyticsParameterKind.Double:
                    AppendNumber(json, parameter.DoubleValue);
                    break;
                case AnalyticsParameterKind.Bool:
                    json.Append(parameter.BoolValue ? "true" : "false");
                    break;
                case AnalyticsParameterKind.Map:
                    AppendObject(json, parameter.Children);
                    break;
                default:
                    AppendString(json, Cut(parameter.StringValue));
                    break;
            }
        }

        private string Cut(string text)
        {
            text ??= string.Empty;
            return text.Length > _stringLength ? text.Substring(0, _stringLength) : text;
        }
    }
}
