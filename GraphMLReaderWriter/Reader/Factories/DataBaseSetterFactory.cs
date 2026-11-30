using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GraphML;
using GraphMLReaderWriter.Attributes;
using GraphMLReaderWriter.Extensions;

namespace GraphMLReaderWriter.Reader.Factories
{
    internal abstract class DataBaseSetterFactory
    {
        #region Protected Fields

        protected IEnumerable<KeyType> keys;

        #endregion Protected Fields

        #region Public Methods

        public void Initialize(GraphmlType graphML)
        {
            keys = graphML.Key;
        }

        #endregion Public Methods

        #region Protected Methods

        protected static IEnumerable<Action<object, object>> GetSetters<T>(Type type, Func<PropertyInfo, KeyType> keyGetter,
            Func<KeyType, Func<object, string>> textGetterGetter)
            where T : KeyAttribute
        {
            var attributeProperties = type?.GetProperties<T>()?
                .Where(p => p.GetSetMethod() != default).ToArray();

            if (attributeProperties?.Any() ?? false)
            {
                foreach (var attributeProperty in attributeProperties)
                {
                    var key = keyGetter?.Invoke(attributeProperty);

                    if (key != default)
                    {
                        var textGetter = textGetterGetter?.Invoke(key);

                        if (textGetter != default)
                        {
                            var attributeType = attributeProperty.PropertyType;

                            yield return (element, output) => SetAttribute(
                                element: element,
                                attributeProperty: attributeProperty,
                                attributeType: attributeType,
                                textGetter: textGetter,
                                output: output);
                        }
                    }
                }
            }
        }

        #endregion Protected Methods

        #region Private Methods

        private static void SetAttribute(object element, PropertyInfo attributeProperty, Type attributeType,
            Func<object, string> textGetter, object output)
        {
            if (element != default)
            {
                var text = textGetter.Invoke(element);

                if (!string.IsNullOrWhiteSpace(text))
                {
                    var value = default(object);

                    try
                    {
                        value = text.ToType(attributeType);
                    }
                    catch (Exception exception) when (exception is FormatException
                        || exception is InvalidCastException
                        || exception is OverflowException
                        || exception is ArgumentException)
                    {
                        throw new FormatException(
                            message: $"The value '{text}' cannot be converted to {attributeType.Name} for the property {attributeProperty.Name}.",
                            innerException: exception);
                    }

                    attributeProperty.SetValue(
                        obj: output,
                        value: value);
                }
            }
        }

        #endregion Private Methods
    }
}
