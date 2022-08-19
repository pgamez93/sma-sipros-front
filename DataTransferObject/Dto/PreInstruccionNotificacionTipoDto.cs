using System.Runtime.Serialization;

namespace DataTransferObject.Dto
{
    [DataContract()]
    public partial class PreInstruccionNotificacionTipoDto
    {
        [DataMember()]
        public byte PreInstruccionNotificacionTipoId { get; set; }

        [DataMember()]
        public string GlosaPreInstruccionNotificacionTipo { get; set; }

        [DataMember()]
        public bool EstadoRegistro { get; set; }

        public PreInstruccionNotificacionTipoDto()
        {
        }

        public PreInstruccionNotificacionTipoDto(byte preInstruccionNotificacionTipoId, string glosaPreInstruccionNotificacionTipo, bool estadoRegistro)
        {
			this.PreInstruccionNotificacionTipoId = preInstruccionNotificacionTipoId;
			this.GlosaPreInstruccionNotificacionTipo = glosaPreInstruccionNotificacionTipo;
			this.EstadoRegistro = estadoRegistro;
        }
    }
}