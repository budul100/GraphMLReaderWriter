using System;
using System.Collections.Generic;
using System.Linq;
using GraphML;
using GraphMLReaderWriter.Reader.Factories;

namespace GraphMLReaderWriter.Reader
{
    /// <summary>
    /// Holds the factories and their caches for exactly one loaded file, because the
    /// cached setters depend on the keys of that file.
    /// </summary>
    internal class ContentReader<T>
        where T : class
    {
        #region Private Fields

        private readonly DataLabelSetterFactory dataLabelSetterFactory;
        private readonly DataTextSetterFactory dataTextSetterFactory;
        private readonly EdgesSetterFactory edgesSetterFactory;
        private readonly NodesSetterFactory nodesSetterFactory;

        #endregion Private Fields

        #region Public Constructors

        public ContentReader()
        {
            dataTextSetterFactory = new DataTextSetterFactory();
            dataLabelSetterFactory = new DataLabelSetterFactory();

            nodesSetterFactory = new NodesSetterFactory(
                dataTextSetterFactory: dataTextSetterFactory,
                dataLabelSetterFactory: dataLabelSetterFactory,
                nodesGetter: GetNodes);

            edgesSetterFactory = new EdgesSetterFactory(
                dataSetterFactory: dataTextSetterFactory);
        }

        #endregion Public Constructors

        #region Public Methods

        public T GetContent(GraphmlType graphML)
        {
            var output = default(T);

            var graphs = graphML.Graph;

            if (graphs?.Length >0)
            {
                dataTextSetterFactory.Initialize(graphML);
                dataLabelSetterFactory.Initialize(graphML);

                output = Activator.CreateInstance<T>();

                var dataSetters = dataTextSetterFactory.Get(
                    type: typeof(T),
                    keyForType: KeyForType.Graph);

                GetNodes(
                    graphs: graphs,
                    type: typeof(T),
                    output: output);

                if (dataSetters?.Any() ?? false)
                {
                    // The data of the graph is stored in the first (top level) graph
                    foreach (var dataSetter in dataSetters)
                    {
                        dataSetter.Invoke(
                            arg1: graphs[0],
                            arg2: output);
                    }
                }
            }

            return output;
        }

        #endregion Public Methods

        #region Private Methods

        private IDictionary<string, object> GetNodes(GraphType[] graphs, Type type, object output)
        {
            var result = default(IDictionary<string, object>);

            var nodesSetter = nodesSetterFactory.Get(type);

            if (nodesSetter != default)
            {
                result = nodesSetter.Invoke(
                    arg1: graphs,
                    arg2: output);

                if (result != default)
                {
                    var edgesSetter = edgesSetterFactory.Get(type);

                    if (edgesSetter != default)
                    {
                        edgesSetter.Invoke(
                            arg1: graphs,
                            arg2: result,
                            arg3: output);
                    }
                }
            }

            return result;
        }

        #endregion Private Methods
    }
}
