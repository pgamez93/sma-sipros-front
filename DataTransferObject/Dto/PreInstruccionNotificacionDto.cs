using System;
using System.Runtime.Serialization;

namespace DataTransferObject.Dto
{
    [DataContract()]
    public partial class PreInstruccionNotificacionDto
    {
        [DataMember()]
        public int PreInstruccionNotificacionId { get; set; }

        [DataMember()]
        public byte PreInstruccionNotificacionTipoId { get; set; }

        [DataMember()]
        public int PreInstruccionFechaId { get; set; }

        [DataMember()]
        public byte PreInstruccionEstadoId { get; set; }

        [DataMember()]
        public DateTime FechaRegistro { get; set; }

        [DataMember()]
        public bool EstadoRegistro { get; set; }

        [DataMember()]
        public int UsuarioId { get; set; }

        public PreInstruccionNotificacionDto()
        {
        }

        public PreInstruccionNotificacionDto(int preInstruccionNotificacionId, byte preInstruccionNotificacionTipoId, byte preInstruccionFechaId, byte preInstruccionEstadoId, DateTime fecha, bool estadoRegistro, int usuarioId)
        {
			this.PreInstruccionNotificacionId = preInstruccionNotificacionId;
			this.PreInstruccionNotificacionTipoId = preInstruccionNotificacionTipoId;
            this.PreInstruccionFechaId = preInstruccionFechaId;
            this.PreInstruccionEstadoId = preInstruccionEstadoId;
			this.FechaRegistro = fecha;
			this.EstadoRegistro = estadoRegistro;
			this.UsuarioId = usuarioId;
        }
    }
}