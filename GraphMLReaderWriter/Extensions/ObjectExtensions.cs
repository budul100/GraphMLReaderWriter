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
            return value switch
            {
                null => default,

                string text => text,

                bool flag => flag
                    ? "true"
                    : "false",

                DateTime dateTime => dateTime.ToString(
                    format: "o",
                    provider: CultureInfo.InvariantCulture),

                DateTimeOffset dateTimeOffset => dateTimeOffset.ToString(
                    format: "o",
                    formatProvider: CultureInfo.InvariantCulture),

                IFormattable formattable => formattable.ToString(
                    format: default,
                    formatProvider: CultureInfo.InvariantCulture),

                _ => value.ToString(),
            };
        }

        #endregion Public Methods
    }
}
