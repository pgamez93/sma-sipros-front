using System.Xml.Serialization;

namespace DataTransferObject.Model
{
    public class ClasificacionInfraccion
    {
        [XmlElement("ClasificacionInfraccionId")]
        public byte? ClasificacionInfraccionId { get; set; }
        [XmlElement("GlosaClasificacionInfraccion")]
        public string Nombre { get; set; }
        [XmlElement("CategoriaClasificacionInfraccion")]
        public CategoriaClasificacionInfraccion CategoriaClasificacionInfraccion { get; set; }
    }
}