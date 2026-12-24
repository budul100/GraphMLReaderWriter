namespace GraphMLReaderWriter.Example.Models;

internal sealed class Node
{
    #region Public Properties

    [Attributes.Id]
    [Attributes.Data]
    public string Name { get; set; }

    #endregion Public Properties
}
