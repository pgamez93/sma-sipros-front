using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    [XmlRoot("ProcesoSancion")]
    public class ProcesoSancionPdC : DataTransferObject.Model.ProcesoSancion
    {
        [XmlElement("EncargadosSancion")]
        public Encargado Encargado { get; set; }

        [XmlElement("UnidadFiscalizable")]
        public UnidadesFiscalizables UnidadesFiscalizablesPdC { get; set; }

        [XmlElement("Personas")]
        public Personas Personas { get; set; }
        
        [XmlElement("Infracciones")]
        public HechosInfraccionales HechosInfraccionales { get; set; }

        [XmlElement("Documentos")]
        public Documentos Documentos { get; set; }
    }
    
    public class Documentos
    {
        [XmlElement("Item")]
        public List<Documento> Items { get; set; }
    }
}