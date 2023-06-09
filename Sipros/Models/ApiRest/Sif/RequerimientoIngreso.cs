using System;

namespace Sipros.Models.ApiRest.Sif
{
    public class RequerimientoIngreso
    {
        public int RequerimientoIngresoId { get; set; }
        public int RequerimientoIngresoTipoId { get; set; }
        public string Expediente { get; set; }
        public string FechaRequerimientoIngreso { get; set; }
        public string LinkExpedienteExterno { get; set; }
        public bool ProcesoPublico { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool EstadoRegistroId { get; set; }
    }
}