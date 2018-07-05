using System;
using System.Xml.Serialization;

namespace DataTransferObject.Model
{
    public class Documento
    {
        [XmlElement("DocumentoId")]
        public int DocumentoId { set; get; }
        public byte TipoDocumentoId { set; get; }
        [XmlElement("TipoDocumento")]
        public string TipoDocumento { set; get; }
        [XmlElement("Orden")]
        public int Orden { set; get; }
        [XmlElement("FechaDocumento")]
        public DateTime FechaDocumento { set; get; }
        [XmlElement("Nombre")]
        public string Nombre { set; get; }
        [XmlElement("Numero")]
        public short? Numero { get; set; }
        public short? Año { get; set; }
        public bool Reservado { get; set; }
        public bool ProcesoPublico { get; set; }
        public int UsuarioId { get; set; }
        public string Usuario { get; set; }
    }
}