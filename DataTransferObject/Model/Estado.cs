using System.Xml.Serialization;

namespace DataTransferObject.Model
{
    public class Estado
    {
        [XmlElement("EstadoId")]
        public byte EstadoId { get; set; }
        [XmlElement("GlosaEstado")]
        public string Nombre { get; set; }
    }
}