using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using DataTransferObject.Model;
using LibreriaBaseSma.Base;

namespace Sipros.Models.Xml
{
    [Serializable]
    [XmlRoot("Planificacion")]
    public class Planificacion
    {
        #region Propiedades
        [XmlElement("AntecedenteId")]
        public int AntecedenteId { get; set; }
        [XmlElement("AntecedenteTipoId")]
        public int AntecedenteTipoId { get; set; }
        
        [XmlArrayItem("Producto"), XmlArray("Productos")]
        public List<PlanificacionProducto> Productos { get; set; }
        #endregion
    }
}