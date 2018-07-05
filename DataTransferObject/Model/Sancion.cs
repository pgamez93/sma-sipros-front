using System.Xml.Serialization;

namespace DataTransferObject.Model
{
    public class Sancion
    {
        [XmlElement("SancionId")]
        public byte? SancionId { get; set; }
        [XmlElement("GlosaSancion")]
        public string Nombre { get; set; }
        [XmlElement("DetalleSancion")]
        public string DetalleSancion { get; set; }
    }
}