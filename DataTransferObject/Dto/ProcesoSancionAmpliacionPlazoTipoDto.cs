using System.Runtime.Serialization;
using System;

namespace DataTransferObject.Dto
{
    [DataContract()]
    public partial class ProcesoSancionAmpliacionPlazoTipoDto
    {
        [DataMember()]
        public byte ProcesoSancionAmpliacionPlazoTipoId { get; set; }

        [DataMember()]
        public string GlosaTipo { get; set; }
        
        [DataMember()]
        public DateTime FechaRegistro { get; set; }
        
        [DataMember()]
        public bool EstadoRegistro { get; set; }
        
        [DataMember()]
        public int UsuarioId { get; set; }

        public ProcesoSancionAmpliacionPlazoTipoDto() {}

        public ProcesoSancionAmpliacionPlazoTipoDto(byte procesoSancionAmpliacionPlazoTipoId, string glosaTipo, DateTime fechaRegistro, bool estadoRegistro, int usuarioId)
        {
			this.ProcesoSancionAmpliacionPlazoTipoId = procesoSancionAmpliacionPlazoTipoId;
			this.GlosaTipo = glosaTipo;
			this.FechaRegistro = fechaRegistro;
			this.EstadoRegistro = estadoRegistro;
			this.UsuarioId = usuarioId;
        }
    }
}