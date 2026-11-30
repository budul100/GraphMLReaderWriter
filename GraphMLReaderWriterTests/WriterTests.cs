using System;
using System.Linq;
using System.Threading.Tasks;
using GraphML;
using GraphMLReaderWriter;
using GraphMLReaderWriter.Writer;
using GraphMLReaderWriterTests.Commons;
using GraphMLReaderWriterTests.Models;
using Xunit;

namespace GraphMLReaderWriterTests
{
    public class WriterTests
        : Base
    {
        #region Public Methods

        [Fact]
        public void Save_Catalog_WritesGraphDataAndOnlyOneGraphKey()
        {
            var path = CreateTempFile();

            var input = new Catalog
            {
                Items = [new Item { Code = "A1" }],
                Title = "Spring",
            };

            var writer = new Writer<Catalog>();
            var result = writer.Save(
                input: input,
                path: path);

            var graphKeys = result.Key.Where(k => k.For == KeyForType.Graph).ToArray();

            var item = Assert.Single(graphKeys);
            Assert.Equal("Title", item.AttrName);

            var graphData = result.Graph[0].Data;

            var item_2 = Assert.Single(graphData);
            Assert.Equal(graphKeys[0].Id, item_2.Key);
        }

        [Fact]
        public void Save_DuplicateNodeIds_ThrowsInvalidOperationException()
        {
            var path = CreateTempFile();

            var input = new Catalog
            {
                Items =
                [
                    new Item { Code = "A1" },
                    new Item { Code = "A1" },
                ],
            };

            var writer = new Writer<Catalog>();

            Assert.Throws<InvalidOperationException>(() => writer.Save(
                input: input,
                path: path));
        }

        [Fact]
        public void Save_GermanCulture_WritesInvariantValues()
        {
            var path = CreateTempFile();

            var input = new Catalog
            {
                Items = [new Item { Code = "A1", IsActive = true, Price = 1.5 }],
            };

            RunWithCulture(
                cultureName: "de-DE",
                action: () => new Writer<Catalog>().Save(
                    input: input,
                    path: path));

            var text = System.IO.File.ReadAllText(path);

            Assert.Contains(">1.5<", text);
            Assert.Contains(">true<", text);
            Assert.DoesNotContain(">True<", text);
        }

        [Fact]
        public void Save_Network_SpecifiesAllKeyTypes()
        {
            var path = CreateTempFile();
            var input = GetNetwork();

            var writer = new Writer<Network>();
            var result = writer.Save(
                input: input,
                path: path);

            Assert.True(result.Key.All(k => k.AttrTypeSpecified));
        }

        [Fact]
        public void Save_ParallelWriters_DoNotShareState()
        {
            var paths = Enumerable.Range(0, 16)
                .Select(_ => CreateTempFile()).ToArray();

            Parallel.ForEach(
                source: paths,
                body: path =>
                {
                    var writer = new Writer<Network>();
                    var result = writer.Save(
                        input: GetNetwork(),
                        path: path);

                    Assert.Equal("Network-0", result.Graph[0].Id);
                });
        }

        [Fact]
        public void Save_Tree_NestsNodesOfTheSameType()
        {
            var path = CreateTempFile();

            var input = new Tree
            {
                Roots =
                [
                    new TreeNode
                    {
                        Name = "r",
                        Children = [new() { Name = "c" }],
                    },
                ],
            };

            var writer = new Writer<Tree>();
            var result = writer.Save(
                input: input,
                path: path);

            var root = result.Graph[0].Node.Single();
            var child = root.Graph.Single().Node.Single();

            Assert.Equal("c", child.Id);
            Assert.NotEqual(root.Id, root.Graph.Single().Id);
        }

        #endregion Public Methods
    }
}
