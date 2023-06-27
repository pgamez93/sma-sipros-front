using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using DataTransferObject.Model;
using LibreriaBaseSma.Base;

namespace Sipros.Models.Xml
{
    [Serializable]
    [XmlRoot("PropuestaDetalle")]
    public class PropuestaDetalle
    {
        #region Propiedades
        [XmlElement("TitularId")]
        public int? TitularId { get; set; }
        [XmlElement("Titular")]
        public string Titular { get; set; }
        [XmlElement("SuplenteId")]
        public int? SuplenteId { get; set; }
        [XmlElement("Suplente")]
        public string Suplente { get; set; }
        [XmlElement("TecnicoId")]
        public int? TecnicoId { get; set; }
        [XmlElement("Tecnico")]
        public string Tecnico { get; set; }
        [XmlArrayItem("UnidadFiscalizable"), XmlArray("UnidadesFiscalizables")]
        public List<Base> UnidadesFiscalizables { get; set; }
        [XmlArrayItem("Antecedente"), XmlArray("Antecedentes")]
        public List<DataTransferObject.Model.Antecedente> Antecedentes { get; set; }
        #endregion
    }
}