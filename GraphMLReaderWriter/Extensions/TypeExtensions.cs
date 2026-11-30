using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GraphMLReaderWriter.Attributes;
using GraphMLReaderWriter.Writer.Factories;

namespace GraphMLReaderWriter.Extensions
{
    internal static class TypeExtensions
    {
        #region Public Methods

        public static Func<object, string> GetAttributeGetter<T>(this Type type, bool isMandatory = false)
            where T : Attribute
        {
            var property = type.GetProperty<T>(
                isMandatory: isMandatory);

            return (input) => input != default
                ? property?.GetValue(input).ToInvariantText()
                : default;
        }

        public static Func<object, IEnumerable<U>> GetItemsGetter<T, U>(this Type type, Func<Type, ContentFactory<U>> factoryGetter)
            where T : Attribute
        {
            var property = type.GetProperty<T>();

            var itemType = property?.PropertyType.GetItemType();

            if (itemType != default)
            {
                var factory = factoryGetter?.Invoke(itemType);

                if (factory != default)
                {
                    return (input) => input.GetContents(
                        property: property,
                        factory: factory);
                }
            }

            return default;
        }

        public static Type GetItemType(this Type type, bool mustBeInstantiable = false)
        {
            var result = type.GetCollectionItemType()
                ?? throw new InvalidOperationException(
                    $"The type {type.Name} is not a supported collection type.");

            if (mustBeInstantiable
                && (result.IsAbstract || result.GetConstructor(Type.EmptyTypes) == default))
            {
                throw new InvalidOperationException(
                    $"The type {result.Name} cannot be an abstract type and must have a parameterless constructor.");
            }

            return result;
        }

        public static Type GetListType(this Type type)
        {
            var itemType = type.GetItemType();
            var result = typeof(List<>).MakeGenericType(itemType);

            if (!type.IsArray
                && !type.IsAssignableFrom(result))
            {
                throw new NotSupportedException(
                    $"The collection type {type.Name} is not supported. "
                    + "Use an array, List<T> or one of the interfaces IList<T>, ICollection<T>, IEnumerable<T> or IReadOnlyList<T>.");
            }

            return result;
        }

        public static Func<object, string> GetNodeIdGetter<T>(this Type type)
            where T : Attribute
        {
            var property = type.GetProperty<T>(
                isMandatory: true);

            var nodeIdGetter = property.PropertyType.GetAttributeGetter<IdAttribute>(
                isMandatory: true);

            return (input) => nodeIdGetter.Invoke(property.GetValue(input));
        }

        public static IEnumerable<PropertyInfo> GetProperties<T>(this Type type, bool isMandatory = false)
            where T : Attribute
        {
            var properties = type?.GetProperties()
                .Where(p => p.GetCustomAttribute(typeof(T)) != default).ToArray();

            if ((properties?.Length ?? 0) > 0)
            {
                return properties;
            }
            else if (isMandatory)
            {
                throw new TypeLoadException($"There is no property marked with {typeof(T)} in {type} type.");
            }

            return [];
        }

        public static PropertyInfo GetProperty<T>(this Type type, bool isMandatory = false)
            where T : Attribute
        {
            var properties = type.GetProperties<T>(isMandatory);

            if ((properties?.Count() ?? 0) > 1)
            {
                throw new TypeLoadException($"There can be only one property with the {typeof(T)} attribute in {type} type.");
            }

            return properties.SingleOrDefault();
        }

        #endregion Public Methods

        #region Private Methods

        private static Type GetCollectionItemType(this Type type)
        {
            if (type.IsArray)
            {
                return type.GetElementType();
            }

            var enumerableType = type.IsGenericType
                && type.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                    ? type
                    : type.GetInterfaces().FirstOrDefault(i => i.IsGenericType
                        && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));

            return enumerableType?.GetGenericArguments()[0];
        }

        private static IEnumerable<T> GetContents<T>(this object input, PropertyInfo property, ContentFactory<T> factory)
        {
            if (property.GetValue(input) is IEnumerable contents)
            {
                foreach (var content in contents)
                {
                    if (content != default)
                    {
                        yield return factory.GetContent(content);
                    }
                }
            }
        }

        #endregion Private Methods
    }
}
