using System.Xml.Serialization;

namespace DataTransferObject.Model
{
    public class TipoPersonaTamano
    {
        [XmlElement("TipoPersonaTamanoId")]
        public byte TipoPersonaTamanoId { get; set; }
        [XmlElement("Tamano")]
        public string Nombre { get; set; }
    }
}