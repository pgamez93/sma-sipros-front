using System;

namespace DataTransferObject.Model
{
    public class Encargado
    {
        public int EncargadoId { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int? TitularId { get; set; }
        public string Titular { get; set; }
        public int? SuplenteId { get; set; }
        public string Suplente { get; set; }
        public int? TecnicoId { get; set; }
        public string Tecnico { get; set; }
    }
}