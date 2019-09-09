using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class DatoProcesoSancion
    {
        public ProcesoSancion ProcesoSancion { get; set; }
        public Estado Estado { get; set; }
        public Encargado EncargadoSancion { get; set; }
        public Encargado EncargadoFiscalia { get; set; }
        public List<Documento> Documentos { get; set; }
        public List<Hecho> Hechos { get; set; }
        public List<UnidadFiscalizable> UnidadesFiscalizables { get; set; }
        public List<Persona> Personas { get; set; }
        public List<Bitacora> Bitacoras { get; set; }
        public List<Antecedente> Antecedentes { get; set; }
    }

    public class ProcesoSancion
    {
        [XmlElement("ProcesoSancionId")]
        public int ProcesoSancionId { get; set; }
        [XmlElement("Expediente")]
        public string Expediente { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaTermino { get; set; }
        public string MultaTotalUta { get; set; }
        [XmlElement("ProgramaCumplimiento")]
        public bool ProgramaCumplimiento { get; set; }
        public bool ProcesoPublico { get; set; }
        public int UsuarioId { get; set; }
        [XmlElement("Estado")]
        public Estado Estado { get; set; }
        [XmlElement("UnidadesFiscalizables")]
        public UnidadesFiscalizables UnidadesFiscalizables { get; set; }
    }
}