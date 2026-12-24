namespace GraphMLReaderWriter.Example.Models;

internal sealed class Edge
{
    #region Public Properties

    [Attributes.Source]
    public Node From { get; set; }

    [Attributes.Target]
    public Node To { get; set; }

    #endregion Public Properties
}
