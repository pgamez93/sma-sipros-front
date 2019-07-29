using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class Hecho
    {
        [XmlElement("HechoId")]
        public int HechoId { get; set; }
        [XmlElement("ProcesoSancionHechoId")]
        public int ProcesoSancionHechoId { get; set; }
        [XmlElement("TipoHechoId")]
        public byte? TipoHechoId { get; set; }
        [XmlElement("Numero")]
        public byte Numero { get; set; }
        [XmlElement("Detalle")]
        public string Detalle { get; set; }
        [XmlElement("UsuarioId")]
        public int UsuarioId { get; set; }
        [XmlElement("Infraccion")]
        public Infraccion Infraccion { get; set; }
        [XmlElement("ClasificacionInfraccion")]
        public ClasificacionInfraccion ClasificacionInfraccion { get; set; }
        [XmlElement("Sancion")]
        public Sancion Sancion { get; set; }
        [XmlElement("CuerpoReceptor")]
        public CuerpoReceptor CuerposReceptores { get; set; }
        [XmlElement("Instrumentos")]
        public InstrumentosSma InstrumentosSma { get; set; }
        [XmlElement("ComponenteAfectacion")]
        public ComponenteAfectacion ComponenteAfectacion { get; set; }
        [XmlElement("BeneficioEconomico")]
        public BeneficioEconomico BeneficioEconomico { get; set; }
        [XmlElement("ProgramaCumplimiento")]
        public ProgramaCumplimiento ProgramaCumplimiento { get; set; }
    }

    public class HechosInfraccionales
    {
        [XmlElement("Item")]
        public List<Hecho> Hecho { get; set; }
    }
}