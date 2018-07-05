using System.Xml.Serialization;

namespace DataTransferObject.Model
{
    public class Infraccion
    {
        [XmlElement("InfraccionId")]
        public byte? InfraccionId { get; set; }
        [XmlElement("GlosaInfraccion")]
        public string Nombre { get; set; }
    }
}