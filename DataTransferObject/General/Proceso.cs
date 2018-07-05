using System.Runtime.Serialization;

namespace DataTransferObject.General
{
    [DataContract]
    public class Proceso
    {
        [DataMember]
        public bool Respuesta { get; set; }
        [DataMember]
        public string Mensaje { get; set; }
    }
}