using System.Runtime.Serialization;

namespace DataTransferObject.Model
{
    [DataContract]
    public class PropuestaTipo
    {
        [DataMember]
        public int PropuestaTipoId { get; set; }
        [DataMember]
        public string GlosaPropuestaTipo { get; set; }
        [DataMember]
        public bool EstadoRegistroId { get; set; }
    }
}