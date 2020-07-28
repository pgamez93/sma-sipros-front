using System.Collections.Generic;
using System.Runtime.Serialization;

namespace DataTransferObject.Dto
{
    [DataContract]
    public class CorreoDTO
    {
        [DataMember]
        public string subject { get; set; }

        [DataMember]
        public string mensaje { get; set; }

        [DataMember]
        public string to { get; set; }

        [DataMember]
        public string cc { get; set; }

        [DataMember]
        public string bcc { get; set; }

        [DataMember]
        public int idSistema { get; set; }

        [DataMember]
        public ICollection<AdjuntoCorreoDTO> adjuntosCorreo { get; set; }
    }
}
