using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class Persona
    {
        [XmlElement("PersonaId")]
        public int PersonaId { get; set; }
        [XmlElement("Rut")]
        public string Rut { get; set; }
        [XmlElement("Nombre")]
        public string Nombre { get; set; }
        [XmlElement("TipoPersona")]
        public string TipoPersona { get; set; }
        [XmlElement("PctFactorTamañoEconomico")]
        public decimal? TamañoEconomico { get; set; }
        [XmlElement("PctTasaDescuento")]
        public decimal? TasaDescuento { get; set; }
        [XmlElement("PctFactorPonderacion")]
        public decimal? PctFactorPonderacion { get; set; }
        [XmlElement("TipoPersonaTamano")]
        public TipoPersonaTamano TipoPersonaTamano { get; set; }
        [XmlElement("SectorPersona")]
        public SectorPersona SectorPersona { get; set; }
        [XmlElement("PersonaActividadEconomica")]
        public PersonaActividadEconomica PersonaActividadEconomica { get; set; }
        public RepresentantesLegales RepresentantesLegales { get; set; }
    }

    public class Personas
    {
        [XmlElement("Item")]
        public List<Persona> Persona { get; set; }
    }
}