using System;

namespace DataTransferObject.Model
{
    public class Antecedente
    {
        public int AntecedenteId { get; set; }
        public string Tipo { get; set; }
        public string Detalle { get; set; }
        public string Expediente { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int EstadoId { get; set; }
        public string Estado { get; set; }
        public string Usuario { get; set; }
        public bool ProcesoPublico { get; set; }
        public string Instrumento { get; set; }
        public string UnidadFiscalizable { get; set; }
    }
}