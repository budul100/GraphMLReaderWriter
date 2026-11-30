using System.Xml.Serialization;
using GraphML;

namespace GraphMLReaderWriter
{
    internal static class Serializers
    {
        #region Public Properties

        // Creating an XmlSerializer is expensive, instances are thread-safe and therefore shared.
        public static XmlSerializer Graph { get; } = new XmlSerializer(typeof(GraphmlType));

        #endregion Public Properties
    }
}
