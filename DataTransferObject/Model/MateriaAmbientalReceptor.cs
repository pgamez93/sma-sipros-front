using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class MateriaAmbientalReceptor
    {
        [XmlElement("MateriaAmbientalReceptorId")]
        public int MateriaAmbientalReceptorId { get; set; }
        [XmlElement("GlosaMateriaReceptor")]
        public string Nombre { get; set; }
    }

    public class CuerpoReceptor
    {
        [XmlElement("Item")]
        public List<MateriaAmbientalReceptor> MateriaAmbientalReceptor { get; set; }
    }
}