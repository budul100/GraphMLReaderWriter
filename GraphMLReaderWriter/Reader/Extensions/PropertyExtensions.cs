using System;
using System.Collections;
using System.Reflection;

namespace GraphMLReaderWriter.Reader.Extensions
{
    internal static class PropertyExtensions
    {
        #region Public Methods

        public static T GetAttribute<T>(this PropertyInfo property)
            where T : class
        {
            return property.GetCustomAttribute(typeof(T)) as T;
        }

        public static void SetCollection(this PropertyInfo property, object obj, IList items)
        {
            if (items?.Count > 0)
            {
                var propertyType = property.PropertyType;

                if (propertyType.IsArray)
                {
                    var array = Array.CreateInstance(
                        elementType: propertyType.GetElementType(),
                        length: items.Count);

                    items.CopyTo(
                        array: array,
                        index: 0);

                    property.SetValue(
                        obj: obj,
                        value: array);
                }
                else
                {
                    // The list type is validated by TypeExtensions.GetListType
                    property.SetValue(
                        obj: obj,
                        value: items);
                }
            }
        }

        #endregion Public Methods
    }
}
