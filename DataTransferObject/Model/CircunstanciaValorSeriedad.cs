using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class CircunstanciaValorSeriedad
    {
        [XmlElement("CircunstanciaValorSeriedadId")]
        public byte CircunstanciaValorSeriedadId { get; set; }
        [XmlElement("GlosaCircunstanciaValorSeriedad")]
        public string Nombre { get; set; }
    }

    public class CircunstanciasValorSeriedad
    {
        [XmlElement("Item")]
        public List<CircunstanciaValorSeriedad> CircunstanciaValorSeriedad { get; set; }
    }
}