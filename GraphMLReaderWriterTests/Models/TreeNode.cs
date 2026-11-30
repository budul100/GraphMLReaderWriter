using GraphMLReaderWriter.Attributes;

namespace GraphMLReaderWriterTests.Models
{
    public class TreeNode
    {
        #region Public Properties

        [Nodes]
        public TreeNode[] Children { get; set; }

        [Id]
        [Data]
        public string Name { get; set; }

        #endregion Public Properties
    }
}
