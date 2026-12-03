using System;
using System.Globalization;

namespace Modules.RemoteConfigModule.Services
{
    /// <summary>Reads a value's text as a bool or a number, the way Firebase reads it.</summary>
    internal class RemoteConfigValueParser
    {
        public bool TryParseBool(string text, out bool value)
        {
            value = false;

            if (text == null)
                return false;

            switch (text.Trim().ToLowerInvariant())
            {
                case "1":
                case "true":
                case "t":
                case "yes":
                case "y":
                case "on":
                    value = true;
                    return true;
                case "0":
                case "false":
                case "f":
                case "no":
                case "n":
                case "off":
                    return true;
                default:
                    return false;
            }
        }

        public bool TryParseLong(string text, out long value)
        {
            value = 0;

            if (text == null)
                return false;

            if (long.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                return true;

            // 2^63 itself is out of range, and NaN passes every comparison, so both are refused here.
            if (!TryParseDouble(text, out double number) || Math.Abs(number % 1) > 0 ||
                number < -9223372036854775808d || number >= 9223372036854775808d)
                return false;

            value = (long) number;
            return true;
        }

        public bool TryParseDouble(string text, out double value)
        {
            value = 0;

            if (text == null ||
                !double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double number) ||
                double.IsNaN(number) || double.IsInfinity(number))
                return false;

            value = number;
            return true;
        }
    }
}
