using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataTransferObject.Model
{
    [DataContract]
    public class Propuesta
    {
        [DataMember]
        public int PropuestaId { get; set; }
        [DataMember]
        public int PropuestaTipoId { get; set; }
        [DataMember]
        public int PropuestaOrigenId { get; set; }
        [DataMember]
        public DateTime FechaRegistro { get; set; }
        [DataMember]
        public string PropuestaDetalle { get; set; }
        [DataMember]
        public int ResponsableUsuarioId { get; set; }
        [DataMember]
        public DateTime? FechaResolucion { get; set; }
        [DataMember]
        public string DetalleResolucion { get; set; }
        [DataMember]
        public int? ResolucionUsuarioId { get; set; }
        [DataMember]
        public bool? Resolucion { get; set; }
        [DataMember]
        public bool EstadoRegistroId { get; set; }
        [DataMember]
        public PropuestaTipo PropuestaTipo { get; set; }
        [DataMember]
        public PropuestaOrigen PropuestaOrigen { get; set; }
        [DataMember]
        public List<PropuestaAntecedente> PropuestaAntecedente { get; set; }
        [DataMember]
        public List<PropuestaDerivacion> PropuestaDerivacion { get; set; }
        [DataMember]
        public List<PropuestaMotivo> PropuestaMotivo { get; set; }
    }
}