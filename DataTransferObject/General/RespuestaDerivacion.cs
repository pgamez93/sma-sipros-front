using System.Runtime.Serialization;

namespace DataTransferObject.General
{
    [DataContract]
    public class RespuestaDerivacion : Proceso
    {
        [DataMember]
        public int RespuestaDerivacionId { get; set; }
    }
}