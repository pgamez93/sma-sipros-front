using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class ActividadEconomicaSubCategoria
    {
        [XmlElement("ActividadEconomicaSubCategoriaId")]
        public byte ActividadEconomicaSubCategoriaId { get; set; }
        [XmlElement("ActividadEconomicaSubCategoriaGlosa")]
        public string Nombre { get; set; }
    }

    public class PersonaActividadEconomica
    {
        [XmlElement("Item")]
        public List<ActividadEconomicaSubCategoria> ActividadEconomicaSubCategoria { get; set; }
    }
}