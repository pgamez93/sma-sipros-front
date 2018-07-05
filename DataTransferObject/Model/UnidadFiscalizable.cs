using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class UnidadFiscalizable
    {
        [XmlElement("UnidadFiscalizableId")]
        public int UnidadFiscalizableId { get; set; }
        [XmlElement("Nombre")]
        public string Nombre { get; set; }
        public string Ubicacion { get { return String.Format("{0}, {1}", Comuna, Region); } }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        [XmlElement("ComunaId")]
        public int? ComunaId { get; set; }
        [XmlElement("NombreComuna")]
        public string Comuna { get; set; }
        [XmlElement("NombreRegion")]
        public string Region { get; set; }
    }

    public class UnidadesFiscalizables
    {
        [XmlElement("Item")]
        public List<UnidadFiscalizable> UnidadFiscalizable { get; set; }
    }
}