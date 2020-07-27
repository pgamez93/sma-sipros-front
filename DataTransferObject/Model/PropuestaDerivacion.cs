using System;
using System.Runtime.Serialization;

namespace DataTransferObject.Model
{
    [DataContract]
    public class PropuestaDerivacion
    {
        [DataMember]
        public int PropuestaDerivacionId { get; set; }
        [DataMember]
        public int PropuestaId { get; set; }
        [DataMember]
        public string MotivoDerivacion { get; set; }
        [DataMember]
        public string EncabezadoXml { get; set; }
        [DataMember]
        public string ParrafoXml { get; set; }
        [DataMember]
        public string MotivoXml { get; set; }
        [DataMember]
        public DateTime FechaRegistro { get; set; }
        [DataMember]
        public bool EstadoRegistroId { get; set; }
        [DataMember]
        public int UsuarioId { get; set; }
        [DataMember]
        public byte? SistemaDestinoId { get; set; }
    }
}