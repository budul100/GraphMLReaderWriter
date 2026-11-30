using GraphMLReaderWriter.Attributes;

namespace GraphMLReaderWriterTests.Models
{
    public class Network
    {
        #region Public Properties

        [Edges]
        public Link[] Links { get; set; }

        [Nodes]
        public Place[] Places { get; set; }

        #endregion Public Properties
    }
}
