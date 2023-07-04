namespace Sipros.Models.ApiRest.Sipros
{
    public class EncargadoDTO : BaseDTO
    {
        public string Email { get; set; }
        public BaseDTO Genero { get; set; }
    }

    public class EncargadosDTO
    {
        public EncargadoDTO Titular { get; set; }
        public EncargadoDTO Suplente { get; set; }
        public EncargadoDTO Tecnico { get; set; }
    }
}