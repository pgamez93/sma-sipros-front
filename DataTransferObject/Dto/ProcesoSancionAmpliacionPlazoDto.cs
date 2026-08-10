using System.Runtime.Serialization;
using System;

namespace DataTransferObject.Dto
{
    [DataContract()]
    public partial class ProcesoSancionAmpliacionPlazoDto
    {
        [DataMember()]
        public int ProcesoSancionAmpliacionPlazoId { get; set; }

        [DataMember()]
        public int ProcesoSancionId { get; set; }
        
        [DataMember()]
        public byte ProcesoSancionAmpliacionPlazoTipoId { get; set; }

        [DataMember()]
        public byte? DiasAmpliacionPdc { get; set; }

        [DataMember()]
        public byte? DiasAmpliacionDescargos { get; set; }
        
        [DataMember()]
        public DateTime FechaRegistro { get; set; }
        
        [DataMember()]
        public bool EstadoRegistro { get; set; }
        
        [DataMember()]
        public int UsuarioId { get; set; }

        public ProcesoSancionAmpliacionPlazoDto() {}

        public ProcesoSancionAmpliacionPlazoDto(int procesoSancionAmpliacionPlazoId, int procesoSancionId, byte procesoSancionAmpliacionPlazoTipoId, DateTime fechaRegistro, bool estadoRegistro, int usuarioId)
        {
			this.ProcesoSancionAmpliacionPlazoId = procesoSancionAmpliacionPlazoId;
			this.ProcesoSancionId = procesoSancionId;
			this.ProcesoSancionAmpliacionPlazoTipoId = procesoSancionAmpliacionPlazoTipoId;
			this.FechaRegistro = fechaRegistro;
			this.EstadoRegistro = estadoRegistro;
			this.UsuarioId = usuarioId;
        }
    }
}