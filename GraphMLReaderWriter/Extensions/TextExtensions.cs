using System;
using System.Globalization;

namespace GraphMLReaderWriter.Extensions
{
    internal static class TextExtensions
    {
        #region Public Methods

        /// <summary>
        /// Converts the culture independent text of a GraphML data element into the given type.
        /// </summary>
        public static object ToType(this string text, Type type)
        {
            var target = Nullable.GetUnderlyingType(type) ?? type;

            if (target == typeof(string)
                || target == typeof(object))
            {
                return text;
            }

            var trimmed = text.Trim();

            if (target.IsEnum)
            {
                return Enum.Parse(
                    enumType: target,
                    value: trimmed,
                    ignoreCase: true);
            }
            else if (target == typeof(bool))
            {
                return ParseBoolean(trimmed);
            }
            else if (target == typeof(DateTime))
            {
                return DateTime.Parse(
                    s: trimmed,
                    provider: CultureInfo.InvariantCulture,
                    styles: DateTimeStyles.RoundtripKind);
            }
            else if (target == typeof(DateTimeOffset))
            {
                return DateTimeOffset.Parse(
                    input: trimmed,
                    formatProvider: CultureInfo.InvariantCulture,
                    styles: DateTimeStyles.None);
            }
            else if (target == typeof(TimeSpan))
            {
                return TimeSpan.Parse(
                    input: trimmed,
                    formatProvider: CultureInfo.InvariantCulture);
            }
            else if (target == typeof(Guid))
            {
                return Guid.Parse(trimmed);
            }
            else
            {
                return Convert.ChangeType(
                    value: trimmed,
                    conversionType: target,
                    provider: CultureInfo.InvariantCulture);
            }
        }

        #endregion Public Methods

        #region Private Methods

        private static bool ParseBoolean(string text)
        {
            // xs:boolean allows "1" and "0" beside "true" and "false"
            if (text == "1")
            {
                return true;
            }
            else if (text == "0")
            {
                return false;
            }
            else
            {
                return bool.Parse(text);
            }
        }

        #endregion Private Methods
    }
}
