using GraphMLReaderWriter.Attributes;

namespace GraphMLReaderWriter.Tests.Models;

public class Tree
{
    #region Public Properties

    [Nodes]
    public TreeNode[] Roots { get; set; }

    #endregion Public Properties
}
