using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GraphML;
using GraphMLReaderWriter.Attributes;
using GraphMLReaderWriter.Extensions;
using GraphMLReaderWriter.Reader.Extensions;

namespace GraphMLReaderWriter.Writer.Factories
{
    internal class DataFactory
    {
        #region Private Fields

        private int keyIndex;

        #endregion Private Fields

        #region Public Properties

        /// <summary>
        /// The ids used in the graph which is currently written. Cleared by <see cref="Reset"/>.
        /// </summary>
        public ISet<string> Ids { get; } = new HashSet<string>();

        public IList<KeyType> Keys { get; } = [];

        #endregion Public Properties

        #region Public Methods

        public IEnumerable<Func<object, DataType>> GetDataGetters(Type type, KeyForType forType = KeyForType.All)
        {
            var properties = type.GetProperties<DataAttribute>().ToArray();

            foreach (var property in properties)
            {
                var name = property.GetAttribute<DataAttribute>()?.Name
                    ?? property.Name;

                var key = GetKey(
                    name: name,
                    type: property.PropertyType,
                    forType: forType);

                yield return (input) => GetData(
                    input: input,
                    property: property,
                    key: key);
            }
        }

        public void Reset()
        {
            Ids.Clear();
        }

        #endregion Public Methods

        #region Private Methods

        private static DataType GetData(object input, PropertyInfo property, KeyType key)
        {
            var text = GetValue(
                input: input,
                property: property).ToArray();

            var result = new DataType
            {
                Key = key.Id,
                Text = text,
            };

            return result;
        }

        private static KeyTypeType GetKeyType(Type type)
        {
            var target = Nullable.GetUnderlyingType(type) ?? type;

            if (target == typeof(bool))
            {
                return KeyTypeType.Boolean;
            }
            else if (target == typeof(double))
            {
                return KeyTypeType.Double;
            }
            else if (target == typeof(float))
            {
                return KeyTypeType.Float;
            }
            else if (target == typeof(int))
            {
                return KeyTypeType.Int;
            }
            else if (target == typeof(long))
            {
                return KeyTypeType.Long;
            }
            else
            {
                return KeyTypeType.String;
            }
        }

        private static IEnumerable<string> GetValue(object input, PropertyInfo property)
        {
            var value = property.GetValue(input).ToInvariantText();

            if (!string.IsNullOrWhiteSpace(value))
            {
                yield return value;
            }
        }

        private KeyType GetKey(string name, Type type, KeyForType forType)
        {
            var keyType = GetKeyType(type);

            var result = Keys?.SingleOrDefault(k => k.AttrName == name
                && k.For == forType
                && k.AttrType == keyType);

            if (result == default)
            {
                result = new KeyType
                {
                    For = forType,
                    AttrName = name,
                    AttrType = keyType,
                    AttrTypeSpecified = true,
                    Id = $"Key-{keyIndex++}",
                };

                Keys.Add(result);
            }

            return result;
        }

        #endregion Private Methods
    }
}
