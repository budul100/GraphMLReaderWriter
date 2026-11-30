using GraphMLReaderWriter.Attributes;

namespace GraphMLReaderWriterTests.Models
{
    public class Item
    {
        #region Public Properties

        [Id]
        [Data]
        public string Code { get; set; }

        [Data]
        public bool IsActive { get; set; }

        [Data]
        public double Price { get; set; }

        [Data]
        public int Quantity { get; set; }

        #endregion Public Properties
    }
}
