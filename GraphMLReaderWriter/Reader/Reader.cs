using System;
using System.IO;
using System.Text;
using System.Xml;
using GraphML;

namespace GraphMLReaderWriter
{
    /// <summary>
    /// Reads GraphML files into objects of type <typeparamref name="T"/>. The instance holds no state
    /// between calls of <see cref="Load(string)"/>.
    /// </summary>
    public class Reader<T>
        where T : class
    {
        #region Private Fields

        private readonly Encoding encoding;

        #endregion Private Fields

        #region Public Constructors

        /// <summary>
        /// Creates a reader which detects the encoding from the byte order mark or the XML declaration of the file.
        /// </summary>
        public Reader()
            : this(encoding: default)
        { }

        /// <summary>
        /// Creates a reader which reads the file with the given encoding. If the encoding is null,
        /// it is detected from the byte order mark or the XML declaration of the file.
        /// </summary>
        public Reader(Encoding encoding)
        {
            this.encoding = encoding;
        }

        #endregion Public Constructors

        #region Public Methods

        public T Load(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            var graphML = GetGraphML(path);

            var reader = new ContentReader<T>();
            var result = reader.GetContent(graphML);

            return result;
        }

        #endregion Public Methods

        #region Private Methods

        private static GraphmlType Deserialize(Stream stream, Encoding encoding)
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = default,
            };

            if (encoding == default)
            {
                using var xmlReader = XmlReader.Create(stream, settings);
                
                return Serializers.Graph.Deserialize(xmlReader) as GraphmlType;
            }
            else
            {
                using var streamReader = new StreamReader(stream, encoding);
                using var xmlReader = XmlReader.Create(streamReader, settings);
                
                return Serializers.Graph.Deserialize(xmlReader) as GraphmlType;
            }
        }

        private GraphmlType GetGraphML(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    message: "The graphML file has not been found.",
                    fileName: path);
            }

            using var stream = File.OpenRead(path);
            
            return Deserialize(
                stream: stream,
                encoding: encoding);
        }

        #endregion Private Methods
    }
}
