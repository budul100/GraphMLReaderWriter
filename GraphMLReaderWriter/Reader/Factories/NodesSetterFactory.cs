using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GraphML;
using GraphMLReaderWriter.Attributes;
using GraphMLReaderWriter.Extensions;

namespace GraphMLReaderWriter.Factories
{
    internal class NodesSetterFactory(DataTextSetterFactory dataTextSetterFactory, DataLabelSetterFactory dataLabelSetterFactory,
        Func<GraphType[], Type, object, IDictionary<string, object>> nodesGetter)
    {

        #region Private Fields

        private readonly IDictionary<Type, Func<GraphType[], object, IDictionary<string, object>>> getters =
            new Dictionary<Type, Func<GraphType[], object, IDictionary<string, object>>>();

        #endregion Private Fields
        #region Public Constructors

        #endregion Public Constructors

        #region Public Methods

        public Func<GraphType[], object, IDictionary<string, object>> Get(Type type)
        {
            if (!getters.TryGetValue(type, out var result))
            {
                result = CreateGetter(type);

                getters.Add(
                    key: type,
                    value: result);
            }

            return result;
        }

        #endregion Public Methods

        #region Private Methods

        private Func<GraphType[], object, IDictionary<string, object>> CreateGetter(Type type)
        {
            var nodesProperty = type.GetProperty<NodesAttribute>();

            if (nodesProperty?.GetSetMethod() != default)
            {
                var propertyType = nodesProperty.PropertyType;

                var nodesType = propertyType.GetItemType(
                    mustBeInstantiable: true);
                var listType = propertyType.GetListType();

                return (graphs, output) => GetNodes(
                    graphs: graphs,
                    nodesProperty: nodesProperty,
                    nodesType: nodesType,
                    listType: listType,
                    output: output);
            }

            return default;
        }

        private IDictionary<string, object> GetNodes(GraphType[] graphs, PropertyInfo nodesProperty, Type nodesType,
            Type listType, object output)
        {
            var result = new Dictionary<string, object>();

            if (graphs?.Any() ?? false)
            {
                // A new list per call, otherwise the nodes of different parents would be mixed up
                var nodesList = (IList)Activator.CreateInstance(listType);

                // TO DO: If graph.Node[].Graph != default, then the Node is a group => new attribute [Groups]
                // => There must be a nodesType and a groupsType
                var dataTextSetters = dataTextSetterFactory.Get(
                    type: nodesType,
                    keyForType: KeyForType.Node);

                var dataLabelSetters = dataLabelSetterFactory.Get(
                    type: nodesType);

                foreach (var graph in graphs)
                {
                    if (graph.Node?.Any() ?? false)
                    {
                        foreach (var node in graph.Node)
                        {
                            var content = Activator.CreateInstance(nodesType);

                            if (node.Graph != default)
                            {
                                var childNodes = nodesGetter.Invoke(
                                    arg1: node.Graph,
                                    arg2: nodesType,
                                    arg3: content);

                                if (childNodes?.Any() ?? false)
                                {
                                    foreach (var childNode in childNodes)
                                    {
                                        result.Add(
                                            key: childNode.Key,
                                            value: childNode.Value);
                                    }
                                }
                            }

                            if (dataTextSetters?.Any() ?? false)
                            {
                                foreach (var dataSetter in dataTextSetters)
                                {
                                    dataSetter.Invoke(
                                        arg1: node,
                                        arg2: content);
                                }
                            }

                            if (dataLabelSetters?.Any() ?? false)
                            {
                                foreach (var dataLabelSetter in dataLabelSetters)
                                {
                                    dataLabelSetter.Invoke(
                                        arg1: node,
                                        arg2: content);
                                }
                            }

                            nodesList.Add(content);

                            result.Add(
                                key: node.Id,
                                value: content);
                        }
                    }
                }

                nodesProperty.SetCollection(
                    obj: output,
                    items: nodesList);
            }

            return result;
        }

        #endregion Private Methods
    }
}
