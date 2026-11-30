# GraphMLReaderWriter

[![NuGet](https://img.shields.io/nuget/v/budul.GraphMLReaderWriter.svg)](https://www.nuget.org/packages/budul.GraphMLReaderWriter)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Class library for

* serialization of objects into GraphML files and
* deserialization of GraphML files back into objects.

The graph model is defined by your own classes, marked with attributes. The library also reads node labels and group nodes from files created with yEd.

## Installation

```
dotnet add package budul.GraphMLReaderWriter
```

Target framework: `net10.0`.

## Usage

### Writing

To write a GraphML file there must be a graph containing nodes and edges. The nodes are linked by the edges.

```csharp
using GraphMLReaderWriter.Attributes;

public class Node
{
    [Id]
    [Data]
    public required string Name { get; set; }
}

public class Edge
{
    [Source]
    public required Node From { get; set; }

    [Target]
    public required Node To { get; set; }
}

public class Graph
{
    [Edges]
    public Edge[] Edges { get; set; } = [];

    [Nodes]
    public Node[] Nodes { get; set; } = [];
}
```

Nodes must have a string property marked with the `Id` attribute. The `Data` attribute of nodes marks all properties which are used to cover data content in the resulting GraphML data.

Edges must have one node property marked with a `Source` attribute, this node represents the start of the edge. And edges must have one node property marked with a `Target` attribute, this node represents the end of the edge.

Nodes and edges must be combined in a joint class. The collection of nodes in this class must be marked with a `Nodes` attribute. The collection of edges in this class must be marked with an `Edges` attribute. The collections must be arrays.

The graph can be serialized by using the `Writer`.

```csharp
using GraphMLReaderWriter;

var nodeA = new Node { Name = "a" };
var nodeB = new Node { Name = "b" };
var nodeC = new Node { Name = "c" };

var edgeAB = new Edge { From = nodeA, To = nodeB };
var edgeAC = new Edge { From = nodeA, To = nodeC };

var graph = new Graph
{
    Edges = [edgeAB, edgeAC],
    Nodes = [nodeA, nodeB, nodeC],
};

var writer = new Writer<Graph>();

writer.Save(
    input: graph,
    path: path);
```

The example above creates the following GraphML file.

```xml
<?xml version="1.0" encoding="utf-8"?>
<graphml xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns="http://graphml.graphdrawing.org/xmlns">
  <key id="Key-0" for="node" attr.name="Name" attr.type="string" />
  <key id="Key-1" for="graph" attr.name="Name" attr.type="string" />
  <graph id="Graph-0" edgedefault="directed">
    <node id="a">
      <data key="Key-0">a</data>
    </node>
    <node id="b">
      <data key="Key-0">b</data>
    </node>
    <node id="c">
      <data key="Key-0">c</data>
    </node>
    <edge id="Edge-1" source="a" target="b" />
    <edge id="Edge-2" source="a" target="c" />
  </graph>
</graphml>
```

### Reading

An existing GraphML file can be deserialized by using the `Reader`.

```csharp
using GraphMLReaderWriter;

var reader = new Reader<Graph>();

var graph = reader.Load(
    path: path);
```

## Migration

### 1.x to 2.0

* The package targets `net10.0` only. Projects on older frameworks stay on 1.x.
* `Reader<T>` and `Writer<T>` moved to the namespace `GraphMLReaderWriter`. Replace the former `using GraphMLReader;` and `using GraphMLWriter;` accordingly.

## Build and test

Requires Visual Studio 2026 and the .NET 10 SDK (see `global.json`).

```
dotnet build
dotnet test
```

The tests use xUnit v3 on Microsoft.Testing.Platform. Package versions are managed centrally in `Directory.Packages.props`.

## License

MIT, see [LICENSE](LICENSE).
