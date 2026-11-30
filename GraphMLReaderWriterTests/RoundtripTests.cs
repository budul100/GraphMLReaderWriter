using System.IO;
using GraphMLReaderWriter;
using GraphMLReaderWriter.Reader;
using GraphMLReaderWriter.Writer;
using GraphMLReaderWriterTests.Commons;
using GraphMLReaderWriterTests.Models;
using Xunit;

namespace GraphMLReaderWriterTests
{
    public class RoundtripTests
        : Base
    {
        #region Private Fields

        private static readonly string[] expectedAbbrevitions1 = ["B", "C"];
        private static readonly string[] expectedAbbrevitions2 = ["D", "E"];

        #endregion Private Fields

        #region Public Methods

        [Fact]
        public void SaveLoad_Catalog_RestoresGraphDataAndValuesInGermanCulture()
        {
            var path = CreateTempFile();

            var input = new Catalog
            {
                Items =
                [
                    new Item { Code = "A1", IsActive = true, Price = 1234.5, Quantity = 3 },
                    new Item { Code = "B2", IsActive = false, Price = 0.25, Quantity = 12 },
                ],
                Title = "Spring",
            };

            var output = default(Catalog);

            RunWithCulture(
                cultureName: "de-DE",
                action: () =>
                {
                    new Writer<Catalog>().Save(
                        input: input,
                        path: path);

                    output = new Reader<Catalog>().Load(path);
                });

            Assert.Equal("Spring", output.Title);
            Assert.Equal(2, output.Items.Count);

            Assert.Equal("A1", output.Items[0].Code);
            Assert.True(output.Items[0].IsActive);
            Assert.Equal(1234.5, output.Items[0].Price);
            Assert.Equal(3, output.Items[0].Quantity);

            Assert.False(output.Items[1].IsActive);
            Assert.Equal(0.25, output.Items[1].Price);
            Assert.Equal(12, output.Items[1].Quantity);
        }

        [Fact]
        public void SaveLoad_Network_RestoresStructure()
        {
            var path = CreateTempFile();
            var input = GetNetwork();

            var writer = new Writer<Network>();
            writer.Save(
                input: input,
                path: path);

            Assert.True(File.Exists(path));

            var reader = new Reader<Network>();
            var output = reader.Load(path);

            Assert.Equal(2, output.Places.Length);
            Assert.True(output.Places[1].Points[1].IsImportant);

            Assert.Equal(3, output.Links.Length);
            Assert.True(output.Links[0].From == output.Places[0]);
            Assert.True(output.Links[0].To == output.Places[1].Points[0]);
            Assert.True(output.Links[1].From == output.Places[0]);
            Assert.True(output.Links[1].To == output.Places[1].Points[1]);
            Assert.True(output.Links[2].From == output.Places[1].Points[1]);
            Assert.True(output.Links[2].To == output.Places[1].Points[0]);
        }

        [Fact]
        public void SaveLoad_Tree_RestoresAllLevels()
        {
            var path = CreateTempFile();

            var input = new Tree
            {
                Roots =
                [
                    new TreeNode
                    {
                        Name = "r",
                        Children =
                        [
                            new TreeNode
                            {
                                Name = "c1",
                                Children = [new TreeNode { Name = "g1" }],
                            },
                            new TreeNode { Name = "c2" },
                        ],
                    },
                ],
            };

            new Writer<Tree>().Save(
                input: input,
                path: path);

            var output = new Reader<Tree>().Load(path);

            var item = Assert.Single(output.Roots);
            Assert.Equal(2, item.Children.Length);
            Assert.Equal("g1", output.Roots[0].Children[0].Children[0].Name);
            Assert.Null(output.Roots[0].Children[1].Children);
        }

        [Fact]
        public void SaveLoad_TwoAreas_KeepsPointsSeparated()
        {
            var path = CreateTempFile();

            var input = new Network
            {
                Places =
                [
                    new Area("AREA1") { Points = [new Point("B"), new Point("C")] },
                    new Area("AREA2") { Points = [new Point("D"), new Point("E")] },
                ],
            };

            new Writer<Network>().Save(
                input: input,
                path: path);

            var output = new Reader<Network>().Load(path);

            Assert.Equal(2, output.Places.Length);
            Assert.Equal(expectedAbbrevitions1, new[] { output.Places[0].Points[0].Abbreviation, output.Places[0].Points[1].Abbreviation });
            Assert.Equal(expectedAbbrevitions2, new[] { output.Places[1].Points[0].Abbreviation, output.Places[1].Points[1].Abbreviation });
        }

        #endregion Public Methods
    }
}
