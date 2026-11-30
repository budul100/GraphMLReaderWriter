using System.Linq;
using GraphMLReaderWriter;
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

        #endregion Public Methods
    }
}
