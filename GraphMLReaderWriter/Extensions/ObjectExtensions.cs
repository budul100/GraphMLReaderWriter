using System;
using System.Globalization;

namespace GraphMLReaderWriter.Extensions
{
    internal static class ObjectExtensions
    {
        #region Public Methods

        /// <summary>
        /// Converts a value into the culture independent text which is written into GraphML files.
        /// </summary>
        public static string ToInvariantText(this object value)
        {
            switch (value)
            {
                case null:
                    return default;

                case string text:
                    return text;

                case bool flag:
                    return flag
                        ? "true"
                        : "false";

                case DateTime dateTime:
                    return dateTime.ToString(
                        format: "o",
                        provider: CultureInfo.InvariantCulture);

                case DateTimeOffset dateTimeOffset:
                    return dateTimeOffset.ToString(
                        format: "o",
                        formatProvider: CultureInfo.InvariantCulture);

                case IFormattable formattable:
                    return formattable.ToString(
                        format: default,
                        formatProvider: CultureInfo.InvariantCulture);

                default:
                    return value.ToString();
            }
        }

        #endregion Public Methods
    }
}
