using System.IO;
using GraphMLReaderWriter;
using GraphMLReaderWriterTests.Commons;
using GraphMLReaderWriterTests.Models;
using Xunit;

namespace GraphMLReaderWriterTests
{
    public class RoundtripTests
        : Base
    {
        #region Public Methods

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

            Assert.True(output.Places.Length == 2);
            Assert.True(output.Places[1].Points[1].IsImportant);

            Assert.True(output.Links.Length == 3);
            Assert.True(output.Links[0].From == output.Places[0]);
            Assert.True(output.Links[0].To == output.Places[1].Points[0]);
            Assert.True(output.Links[1].From == output.Places[0]);
            Assert.True(output.Links[1].To == output.Places[1].Points[1]);
            Assert.True(output.Links[2].From == output.Places[1].Points[1]);
            Assert.True(output.Links[2].To == output.Places[1].Points[0]);
        }

        #endregion Public Methods
    }
}
