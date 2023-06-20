namespace Sipros.Models.ApiRest.Sipros
{
    public class AntecedenteDTO
    {
        public int Id { get; set; }
        public BaseDTO Tipo { get; set; }
        public BaseDTO Estado { get; set; }
        public string Expediente { get; set; }
        public bool ProcesoPublico { get; set; }
    }
}