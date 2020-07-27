using System;
using System.Runtime.Serialization;

namespace DataTransferObject.Model
{
    [DataContract]
    public class PropuestaMotivo
    {
        [DataMember]
        public int PropuestaMotivoId { get; set; }
        [DataMember]
        public int PropuestaId { get; set; }
        [DataMember]
        public int DevolucionMotivoId { get; set; }
        [DataMember]
        public DateTime FechaRegistro { get; set; }
        [DataMember]
        public bool EstadoRegistroId { get; set; }
        [DataMember]
        public int UsuarioId { get; set; }
    }
}