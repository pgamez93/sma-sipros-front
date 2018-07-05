using System;
using System.Linq;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class Denuncia
    {
        public int DenunciaId { get; set; }
        public string Expediente { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string EtapaSancion { get; set; }
        public bool ProcesoPublico { get; set; }
        public Estado Estado { get; set; }
        public List<Persona> Persona { get; set; }
        public List<UnidadFiscalizable> UnidadFiscalizable { get; set; }

        public static explicit operator Denuncia(DenunciaXml denunciaXml)
        {
            var denuncia = new Denuncia
            {
                DenunciaId = denunciaXml.DenunciaId,
                Expediente = denunciaXml.Expediente,
                FechaRegistro = denunciaXml.FechaRegistro,
                EtapaSancion = denunciaXml.Etapa,
                ProcesoPublico = denunciaXml.ProcesoPublico,
                Estado = denunciaXml.Estado,
                Persona = new List<Persona>(),
                UnidadFiscalizable = new List<UnidadFiscalizable>()
            };
            if (denunciaXml.Personas != null && denunciaXml.Personas.Persona.Any())
                denuncia.Persona.AddRange(denunciaXml.Personas.Persona.ToList());
            if (denunciaXml.UnidadesFiscalizables != null && denunciaXml.UnidadesFiscalizables.UnidadFiscalizable.Any())
                denuncia.UnidadFiscalizable.AddRange(denunciaXml.UnidadesFiscalizables.UnidadFiscalizable.ToList());
            return denuncia;
        }
    }

    [XmlRoot("Denuncia")]
    public class DenunciaXml
    {
        [XmlElement("DenunciaId")]
        public int DenunciaId { get; set; }
        [XmlElement("Expediente")]
        public string Expediente { get; set; }
        [XmlElement("FechaRegistro")]
        public DateTime FechaRegistro { get; set; }
        [XmlElement("ProcesoPublico")]
        public bool ProcesoPublico { get; set; }
        [XmlElement("Etapa")]
        public string Etapa { get; set; }
        [XmlElement("Estado")]
        public Estado Estado { get; set; }
        [XmlElement("Personas")]
        public Personas Personas { get; set; }
        [XmlElement("UnidadesFiscalizables")]
        public UnidadesFiscalizables UnidadesFiscalizables { get; set; }
    }

    [XmlRoot("DenunciaCollection")]
    public class DenunciaCollection
    {
        [XmlElement("Denuncia")]
        public List<DenunciaXml> DenunciaXml { get; set; }
    }
}