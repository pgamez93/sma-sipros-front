using System;
using System.Runtime.Serialization;

namespace DataTransferObject.Dto
{
    [DataContract]
    public class PropuestaDetalleDto
    {
        [DataMember]
        public int PropuestaDetalleId { get; set; }
        [DataMember]
        public int PropuestaId { get; set; }
        [DataMember]
        public string DetalleXml { get; set; }
        [DataMember]
        public DateTime FechaRegistro { get; set; }
        [DataMember]
        public bool EstadoRegistroId { get; set; }
        [DataMember]
        public int UsuarioId { get; set; }
    }
}