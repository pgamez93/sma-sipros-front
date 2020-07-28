using System.Runtime.Serialization;

namespace DataTransferObject.Model
{
    [DataContract]
    public class PropuestaOrigen
    {
        [DataMember]
        public int PropuestaOrigenId { get; set; }
        [DataMember]
        public string GlosaPropuestaOrigen { get; set; }
        [DataMember]
        public bool EstadoRegistroId { get; set; }
    }
}