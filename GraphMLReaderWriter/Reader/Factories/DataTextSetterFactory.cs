using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GraphML;
using GraphMLReaderWriter.Attributes;
using GraphMLReaderWriter.Reader.Extensions;

namespace GraphMLReaderWriter.Reader.Factories
{
    internal class DataTextSetterFactory
        : DataBaseSetterFactory
    {
        #region Private Fields

        private readonly IDictionary<(Type, KeyForType), Action<object, object>[]> setters =
            new Dictionary<(Type, KeyForType), Action<object, object>[]>();

        #endregion Private Fields

        #region Public Methods

        public IEnumerable<Action<object, object>> Get(Type type, KeyForType keyForType)
        {
            var result = default(IEnumerable<Action<object, object>>);

            if (keys?.Any() ?? false)
            {
                var cacheKey = (type, keyForType);

                if (!setters.TryGetValue(cacheKey, out var currentSetters))
                {
                    currentSetters = GetSetters<DataAttribute>(
                        type: type,
                        keyGetter: a => GetKey(keyForType, a),
                        textGetterGetter: k => keyForType.GetTextGetter(k)).ToArray();

                    setters.Add(
                        key: cacheKey,
                        value: currentSetters);
                }

                result = currentSetters;
            }

            return result;
        }

        #endregion Public Methods

        #region Private Methods

        private KeyType GetKey(KeyForType keyForType, PropertyInfo attributeProperty)
        {
            var name = attributeProperty.GetAttribute<DataAttribute>()?.Name
                ?? attributeProperty.Name;

            var result = keys.SingleOrDefault(k => k.For == keyForType
                && k.AttrName == name);

            return result;
        }

        #endregion Private Methods
    }
}
