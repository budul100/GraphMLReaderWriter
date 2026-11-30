using System.Collections.Generic;
using GraphMLReaderWriter.Attributes;

namespace GraphMLReaderWriterTests.Models
{
    public class Catalog
    {
        #region Public Properties

        [Nodes]
        public IList<Item> Items { get; set; }

        [Data]
        public string Title { get; set; }

        #endregion Public Properties
    }
}
