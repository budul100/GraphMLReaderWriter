namespace GraphMLReaderWriter.Example.Models;

internal sealed class Graph
{
    #region Public Properties

    [Attributes.Edges]
    public Edge[] Edges { get; set; }

    [Attributes.Nodes]
    public Node[] Nodes { get; set; }

    #endregion Public Properties
}
