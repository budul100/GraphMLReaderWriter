using System;
using System.Collections.Generic;
using System.Linq;
using GraphML;

namespace GraphMLReaderWriter.Writer.Factories
{
    internal class NodeFactory(Type type, DataFactory dataFactory)
        : ContentFactory<NodeType>(type: type, dataFactory: dataFactory, forType: KeyForType.Node)
    {
        #region Private Fields

        // Created on demand: a node class can contain nodes of its own type, an eager
        // creation would never end for such types.
        private readonly Lazy<GraphFactory> graphFactory = new(() => new GraphFactory(
            type: type,
            dataFactory: dataFactory,
            isRoot: false));

        #endregion Private Fields

        #region Public Methods

        public override NodeType GetContent(object input)
        {
            var id = idGetter.Invoke(input);
            var graph = GetGraph(
                input: input,
                nodeId: id);

            var content = new NodeType
            {
                Id = id,
                Data = GetDatas(input).ToArray(),
                Graph = graph != default
                    ? [graph]
                    : [],
            };

            return content;
        }

        #endregion Public Methods

        #region Private Methods

        private IEnumerable<DataType> GetDatas(object input)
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

        private GraphType GetGraph(object input, string nodeId)
        {
            var graph = graphFactory.Value.GetContent(input);

            if (graph.Node.Length > 0
                || graph.Edge.Length > 0)
            {
                // The id of a nested graph must differ from the id of its node
                graph.Id = $"{nodeId}:";

                return graph;
            }

            return default;
        }

        #endregion Private Methods
    }
}
