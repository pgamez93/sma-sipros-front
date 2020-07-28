using System.Runtime.Serialization;

namespace DataTransferObject.Model
{
    [DataContract]
    public class MotivoDevolucion
    {
        [DataMember]
        public int TipoDevolucionMotivoId { get; set; }
        [DataMember]
        public int DevolucionMotivoId { get; set; }
        [DataMember]
        public string GlosaDevolucionMotivo { get; set; }
        [DataMember]
        public int TipoDevolucionId { get; set; }
        [DataMember]      
        public string GlosaTipoDevolucion { get; set; }
        [DataMember]
        public int SistemaId { get; set; }
    }
}