using System;
using System.Collections.Generic;
using System.Linq;
using GraphML;
using GraphMLReaderWriter.Attributes;
using GraphMLReaderWriter.Extensions;

namespace GraphMLReaderWriter.Writer.Factories
{
    internal class GraphFactory
        : ContentFactory<GraphType>
    {
        #region Private Fields

        private readonly Func<object, IEnumerable<EdgeType>> edgesGetter;
        private readonly bool isRoot;
        private readonly Func<object, IEnumerable<NodeType>> nodesGetter;

        #endregion Private Fields

        #region Public Constructors

        /// <summary>
        /// The root graph covers the data and the id of the graph class. Graphs nested in a node
        /// are created from the node class, whose data belongs to the node and not to the graph.
        /// </summary>
        public GraphFactory(Type type, DataFactory dataFactory, bool isRoot)
            : base(type: type, dataFactory: dataFactory, forType: KeyForType.Graph, includesData: isRoot)
        {
            this.isRoot = isRoot;

            var nodesFactoryGetter = GetNodeFactoryGetter(dataFactory);
            nodesGetter = type.GetItemsGetter<NodesAttribute, NodeType>(nodesFactoryGetter);

            var edgesFactoryGetter = GetEdgeFactoryGetter(dataFactory);
            edgesGetter = type.GetItemsGetter<EdgesAttribute, EdgeType>(edgesFactoryGetter);
        }

        #endregion Public Constructors

        #region Public Methods

        public override GraphType GetContent(object input)
        {
            // The order matters: it defines the generated ids
            var content = new GraphType
            {
                Id = isRoot
                    ? idGetter.Invoke(input)
                    : default,
                Data = GetData(input).ToArray(),
                Edge = GetEdges(input).ToArray(),
                Node = GetNodes(input).ToArray(),
            };

            return content;
        }

        #endregion Public Methods

        #region Private Methods

        private static Func<Type, ContentFactory<EdgeType>> GetEdgeFactoryGetter(DataFactory dataFactory)
        {
            return (propertyType) => new EdgeFactory(
                type: propertyType,
                dataFactory: dataFactory);
        }

        private static Func<Type, ContentFactory<NodeType>> GetNodeFactoryGetter(DataFactory dataFactory)
        {
            return (propertyType) => new NodeFactory(
                type: propertyType,
                dataFactory: dataFactory);
        }

        private IEnumerable<DataType> GetData(object input)
        {
            foreach (var dataGetter in dataGetters)
            {
                var data = dataGetter.Invoke(input);

                if (data != default)
                {
                    yield return data;
                }
            }
        }

        private IEnumerable<EdgeType> GetEdges(object input)
        {
            var edges = edgesGetter?.Invoke(input);

            if (edges != default)
            {
                foreach (var edge in edges)
                {
                    if (edge != default)
                    {
                        yield return edge;
                    }
                }
            }
        }

        private IEnumerable<NodeType> GetNodes(object input)
        {
            var nodes = nodesGetter?.Invoke(input);

            if (nodes != default)
            {
                foreach (var node in nodes)
                {
                    if (node != default)
                    {
                        yield return node;
                    }
                }
            }
        }

        #endregion Private Methods
    }
}
