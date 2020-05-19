using System;
using System.Runtime.Serialization;

namespace DataTransferObject.Model
{
    [DataContract]
    public class PropuestaAntecedente
    {
        [DataMember]
        public int PropuestaAntecedenteId { get; set; }
        [DataMember]
        public int PropuestaId { get; set; }
        [DataMember]
        public int AntecedenteTipoId { get; set; }
        [DataMember]
        public int AntecedenteId { get; set; }
        [DataMember]
        public bool Origen { get; set; }
        [DataMember]
        public DateTime FechaRegistro { get; set; }
        [DataMember]
        public bool EstadoRegistroId { get; set; }
        [DataMember]
        public int UsuarioId { get; set; }
    }
}