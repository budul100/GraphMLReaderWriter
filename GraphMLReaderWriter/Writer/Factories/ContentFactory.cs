using System;
using System.Collections.Generic;
using System.Linq;
using GraphML;
using GraphMLReaderWriter.Attributes;
using GraphMLReaderWriter.Extensions;

namespace GraphMLReaderWriter.Writer.Factories
{
    internal abstract class ContentFactory<T>(Type type, DataFactory dataFactory, KeyForType forType, bool includesData = true)
    {
        #region Protected Fields

        protected readonly IEnumerable<Func<object, DataType>> dataGetters = includesData
                ? dataFactory.GetDataGetters(
                    type: type,
                    forType: forType).ToArray()
                : [];
        protected readonly Func<object, string> idGetter = GetIdGetter(
                type: type,
                dataFactory: dataFactory);

        #endregion Protected Fields

        #region Public Methods

        public abstract T GetContent(object input);

        #endregion Public Methods

        #region Private Methods

        private static string GetId(Func<object, string> currentIdGetter, Type type, ISet<string> ids, object input)
        {
            var id = currentIdGetter?.Invoke(input);

            if (string.IsNullOrWhiteSpace(id))
            {
                var newId = ids.Count;

                do
                {
                    id = $"{type.Name}-{newId++}";
                } while (ids.Contains(id));
            }

            if (!ids.Add(id))
            {
                throw new InvalidOperationException(
                    $"The id '{id}' of the {type.Name} is used more than once. Ids must be unique within a graph.");
            }

            return id;
        }

        private static Func<object, string> GetIdGetter(Type type, DataFactory dataFactory)
        {
            var currentIdGetter = type.GetAttributeGetter<IdAttribute>();
            var ids = dataFactory.Ids;

            return (input) => GetId(
                currentIdGetter: currentIdGetter,
                type: type,
                ids: ids,
                input: input);
        }

        #endregion Private Methods
    }
}
