using System;
using System.Collections.Generic;
using System.Linq;
using GraphML;
using GraphMLReaderWriter.Attributes;
using GraphMLReaderWriter.Reader.Extensions;

namespace GraphMLReaderWriter.Reader.Factories
{
    internal class DataLabelSetterFactory
        : DataBaseSetterFactory
    {
        #region Private Fields

        private readonly IDictionary<Type, Action<object, object>[]> setters =
            new Dictionary<Type, Action<object, object>[]>();

        #endregion Private Fields

        #region Public Methods

        public IEnumerable<Action<object, object>> Get(Type type)
        {
            var result = default(IEnumerable<Action<object, object>>);

            if (keys?.Any() ?? false)
            {
                if (!setters.TryGetValue(type, out var currentSetters))
                {
                    currentSetters = GetSetters<NodeLabelAttribute>(
                        type: type,
                        keyGetter: _ => GetKey(),
                        textGetterGetter: k => k.GetLabelTextGetter()).ToArray();

                    setters.Add(
                        key: type,
                        value: currentSetters);
                }

                result = currentSetters;
            }

            return result;
        }

        #endregion Public Methods

        #region Private Methods

        private KeyType GetKey()
        {
            var result = keys.SingleOrDefault(k => k.For == KeyForType.Node
                && k.YfilesType == "nodegraphics");

            return result;
        }

        #endregion Private Methods
    }
}
