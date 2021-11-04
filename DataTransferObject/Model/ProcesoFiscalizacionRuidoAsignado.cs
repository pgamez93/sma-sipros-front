using System;

namespace DataTransferObject.Model
{
    public class PreInstruccionRuidoAsignado
    {
        public int PreInstruccionId { get; set; }
        public int? ProcesoSancionId { get; set; }
        public string Expediente { get; set; }
        public string Antecedente { get; set; }
        public string UnidadFiscalizable { get; set; }
        public int? RegionId { get; set; }
        public string RegionNombre { get; set; }
        public DateTime? FechaPreInstruccion { get; set; }
        public DateTime? FechaFDC { get; set; }
        public string Instructor { get; set; }
        public string Suplente { get; set; }
        public string Tecnico { get; set; }
        public string Estado { get; set; }
        public int? MaximaSuperacion { get; set; }
    }
}