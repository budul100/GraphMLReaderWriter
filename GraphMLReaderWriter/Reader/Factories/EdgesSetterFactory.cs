using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GraphML;
using GraphMLReaderWriter.Attributes;
using GraphMLReaderWriter.Extensions;

namespace GraphMLReaderWriter.Factories
{
    internal class EdgesSetterFactory(DataTextSetterFactory dataSetterFactory)
    {

        #region Private Fields

        private readonly IDictionary<Type, Action<GraphType[], IDictionary<string, object>, object>> setters =
            new Dictionary<Type, Action<GraphType[], IDictionary<string, object>, object>>();

        #endregion Private Fields
        #region Public Constructors

        #endregion Public Constructors

        #region Public Methods

        public Action<GraphType[], IDictionary<string, object>, object> Get(Type type)
        {
            if (!setters.TryGetValue(type, out var result))
            {
                result = CreateSetter(type);

                setters.Add(
                    key: type,
                    value: result);
            }

            return result;
        }

        #endregion Public Methods

        #region Private Methods

        private static object GetNode(IDictionary<string, object> nodes, string nodeId, EdgeType edge)
        {
            if (!nodes.TryGetValue(nodeId ?? string.Empty, out var result))
            {
                throw new InvalidDataException(
                    $"The edge '{edge.Id}' references the node '{nodeId}', which does not exist in the graph.");
            }

            return result;
        }

        private Action<GraphType[], IDictionary<string, object>, object> CreateSetter(Type type)
        {
            var edgesProperty = type.GetProperty<EdgesAttribute>();

            if (edgesProperty?.GetSetMethod() != default)
            {
                var propertyType = edgesProperty.PropertyType;

                var edgesType = propertyType.GetItemType(
                    mustBeInstantiable: true);
                var listType = propertyType.GetListType();

                var sourceProperty = edgesType.GetProperty<SourceAttribute>(
                    isMandatory: true);
                var targetProperty = edgesType.GetProperty<TargetAttribute>(
                    isMandatory: true);

                return (graphs, nodes, output) => SetEdges(
                    graphs: graphs,
                    nodes: nodes,
                    edgesProperty: edgesProperty,
                    sourceProperty: sourceProperty,
                    targetProperty: targetProperty,
                    edgesType: edgesType,
                    listType: listType,
                    output: output);
            }

            return default;
        }

        private void SetEdges(GraphType[] graphs, IDictionary<string, object> nodes, PropertyInfo edgesProperty,
            PropertyInfo sourceProperty, PropertyInfo targetProperty, Type edgesType, Type listType, object output)
        {
            if (graphs?.Any() ?? false)
            {
                var edgesList = (IList)Activator.CreateInstance(listType);

                var dataSetters = dataSetterFactory.Get(
                    type: edgesType,
                    keyForType: KeyForType.Edge);

                foreach (var graph in graphs)
                {
                    if (graph.Edge?.Any() ?? false)
                    {
                        foreach (var edge in graph.Edge)
                        {
                            var content = Activator.CreateInstance(edgesType);

                            sourceProperty.SetValue(
                                obj: content,
                                value: GetNode(nodes, edge.Source, edge));

                            targetProperty.SetValue(
                                obj: content,
                                value: GetNode(nodes, edge.Target, edge));

                            if (dataSetters?.Any() ?? false)
                            {
                                foreach (var dataSetter in dataSetters)
                                {
                                    dataSetter.Invoke(
                                        arg1: edge,
                                        arg2: content);
                                }
                            }

                            edgesList.Add(content);
                        }
                    }
                }

                edgesProperty.SetCollection(
                    obj: output,
                    items: edgesList);
            }
        }

        #endregion Private Methods
    }
}
