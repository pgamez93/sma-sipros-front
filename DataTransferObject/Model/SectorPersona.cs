using System.Xml.Serialization;

namespace DataTransferObject.Model
{
    public class SectorPersona
    {
        [XmlElement("SectorPersonaId")]
        public byte SectorPersonaId { get; set; }
        [XmlElement("Nombre")]
        public string Nombre { get; set; }
    }
}