using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class RepresentanteLegal
    {
        [XmlElement("PersonaId")]
        public int PersonaId { get; set; }
        [XmlElement("Rut")]
        public string Rut { get; set; }
        [XmlElement("Nombre")]
        public string Nombre { get; set; }
        [XmlElement("TipoPersona")]
        public string TipoPersona { get; set; }
    }

    public class RepresentantesLegales
    {
        [XmlElement("Item")]
        public List<RepresentanteLegal> RepresentanteLegal { get; set; }
    }
}