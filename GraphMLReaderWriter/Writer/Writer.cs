using System;
using System.IO;
using System.Linq;
using System.Text;
using GraphML;
using GraphMLReaderWriter.Writer.Factories;

namespace GraphMLReaderWriter.Writer
{
    /// <summary>
    /// Writes objects of type <typeparamref name="T"/> into GraphML files. An instance keeps caches
    /// and the ids of the file which is currently written, so it must not be used by several threads
    /// at the same time. Use one instance per thread instead.
    /// </summary>
    public class Writer<T>
    {
        #region Private Fields

        private readonly DataFactory dataFactory;
        private readonly Encoding encoding;
        private readonly GraphFactory graphFactory;

        #endregion Private Fields

        #region Public Constructors

        public Writer()
            : this(Encoding.UTF8)
        { }

        public Writer(Encoding encoding)
        {
            this.encoding = encoding;

            dataFactory = new DataFactory();
            graphFactory = new GraphFactory(
                type: typeof(T),
                dataFactory: dataFactory,
                isRoot: true);
        }

        #endregion Public Constructors

        #region Public Methods

        public GraphmlType Save(T input, string path)
        {
            ArgumentNullException.ThrowIfNull(input);
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            var result = GetContent(input);

            using (var writer = new StreamWriter(
                path: path,
                append: false,
                encoding: encoding))
            {
                Serializers.Graph.Serialize(
                    textWriter: writer,
                    o: result);
            }

            return result;
        }

        #endregion Public Methods

        #region Private Methods

        private GraphmlType GetContent(T input)
        {
            dataFactory.Reset();

            var graph = graphFactory.GetContent(input);

            var content = new GraphmlType
            {
                Graph = [graph],
                Key = dataFactory.Keys.ToArray(),
            };

            return content;
        }

        #endregion Private Methods
    }
}
