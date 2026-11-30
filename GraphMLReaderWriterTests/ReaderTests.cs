using System;
using System.IO;
using System.Linq;
using System.Text;
using GraphMLReaderWriter;
using GraphMLReaderWriter.Reader;
using GraphMLReaderWriter.Writer;
using GraphMLReaderWriterTests.Commons;
using GraphMLReaderWriterTests.Models;
using Xunit;

namespace GraphMLReaderWriterTests
{
    public class ReaderTests
        : Base
    {
        #region Public Methods

        [Fact]
        public void Load_EdgeWithUnknownNode_ThrowsInvalidDataException()
        {
            var path = CreateTempFile();

            var pointA = new Point("A");
            var pointZ = new Point("Z");

            var input = new Network
            {
                Links = [new Link(pointA, pointZ)],
                Places = [pointA],
            };

            new Writer<Network>().Save(
                input: input,
                path: path);

            var reader = new Reader<Network>();

            Assert.Throws<InvalidDataException>(() => reader.Load(path));
        }

        [Fact]
        public void Load_Latin1DeclaredFile_ReadsUmlauts()
        {
            var path = CreateTempFile();

            var input = new Catalog
            {
                Items = [new Item { Code = "A1" }],
                Title = "Müller",
            };

            new Writer<Catalog>().Save(
                input: input,
                path: path);

            var declaration = "encoding=\"utf-8\"";
            var text = File.ReadAllText(path);

            Assert.Contains(declaration, text);

            File.WriteAllText(
                path: path,
                contents: text.Replace(declaration, "encoding=\"iso-8859-1\""),
                encoding: Encoding.Latin1);

            var output = new Reader<Catalog>().Load(path);

            Assert.Equal("Müller", output.Title);
        }

        [Fact]
        public void Load_SameReaderTwice_ReturnsEqualResults()
        {
            var path = GetSamplePath();

            var reader = new Reader<Network>();

            var first = reader.Load(path);
            var second = reader.Load(path);

            Assert.Equal(first.Places.Length, second.Places.Length);
            Assert.Equal(first.Places[1].Points.Length, second.Places[1].Points.Length);
            Assert.Equal(first.Links.Length, second.Links.Length);
        }

        [Fact]
        public void Load_YEdSample_ReturnsPlacesAndLinks()
        {
            var path = GetSamplePath();

            var reader = new Reader<Network>();
            var output = reader.Load(path);

            Assert.Equal(2, output.Places.Length);
            Assert.True(output.Places[1].Points[1].IsImportant);
            Assert.True(output.Places.All(l => l.Abbreviation.Length > 0));

            Assert.Equal(3, output.Links.Length);

            Assert.Equal(1, output.Links.Count(l => l.From == output.Places[0]
                && l.To == output.Places[1].Points[0]));
            Assert.Equal(1, output.Links.Count(l => l.From == output.Places[0]
                && l.To == output.Places[1].Points[1]));
            Assert.Equal(1, output.Links.Count(l => l.From == output.Places[1].Points[1]
                && l.To == output.Places[1].Points[0]));
        }

        #endregion Public Methods

        #region Private Methods

        private static string GetSamplePath()
        {
            return Path.Combine(
                path1: AppContext.BaseDirectory,
                path2: "Samples",
                path3: "Example_yEd.graphml");
        }

        #endregion Private Methods
    }
}
