using System;
using System.IO;
using System.Linq;
using GraphMLReaderWriter;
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
        public void Load_YEdSample_ReturnsPlacesAndLinks()
        {
            var path = Path.Combine(
                path1: AppContext.BaseDirectory,
                path2: "Samples",
                path3: "Example_yEd.graphml");

            var reader = new Reader<Network>();
            var output = reader.Load(path);

            Assert.True(output.Places.Length == 2);
            Assert.True(output.Places[1].Points[1].IsImportant);
            Assert.True(output.Places.All(l => l.Abbreviation.Length > 0));

            Assert.True(output.Links.Length == 3);

            Assert.True(output.Links.Count(l => l.From == output.Places[0]
                && l.To == output.Places[1].Points[0]) == 1);
            Assert.True(output.Links.Count(l => l.From == output.Places[0]
                && l.To == output.Places[1].Points[1]) == 1);
            Assert.True(output.Links.Count(l => l.From == output.Places[1].Points[1]
                && l.To == output.Places[1].Points[0]) == 1);
        }

        #endregion Public Methods
    }
}
