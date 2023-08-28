using System;
using System.Runtime.Serialization;

namespace DataTransferObject.Dto
{
    [DataContract]
    public class PlanificacionProductoTipoDto
    {
        [DataMember]
        public byte PlanificacionProductoTipoId { get; set; }
        [DataMember]
        public string GlosaPlanificacionProductoTipo { get; set; }
        [DataMember]
        public bool EstadoRegistroId { get; set; }
    }
}