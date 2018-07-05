using System.Xml.Serialization;

namespace DataTransferObject.Model
{
    public class CategoriaClasificacionInfraccion
    {
        [XmlElement("CategoriaClasificacionInfraccionId")]
        public byte? CategoriaClasificacionInfraccionId { get; set; }
        [XmlElement("GlosaCategoria")]
        public string Nombre { get; set; }
    }
}