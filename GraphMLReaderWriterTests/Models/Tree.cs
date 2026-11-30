using GraphMLReaderWriter.Attributes;

namespace GraphMLReaderWriterTests.Models
{
    public class Tree
    {
        #region Public Properties

        [Nodes]
        public TreeNode[] Roots { get; set; }

        #endregion Public Properties
    }
}
