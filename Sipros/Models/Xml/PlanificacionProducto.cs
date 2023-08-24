using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using DataTransferObject.Model;
using LibreriaBaseSma.Base;

namespace Sipros.Models.Xml
{
    [Serializable]
    [XmlRoot("PlanificacionProducto")]
    public class PlanificacionProducto
    {
        #region Propiedades
        [XmlElement("ProductoTipoId")]
        public int ProductoTipoId { get; set; }
        [XmlElement("FechaLimite")]
        public string FechaLimite { get; set; }
        #endregion
    }
}