namespace Sipros.Models.ApiRest.Sipros
{
    public class UbicacionDTO
    {
        public int Id { get; set; }
        public BaseDTO Comuna { get; set; }
        public BaseDTO Region { get; set; }
        public string Calle { get; set; }
        public string Numero { get; set; }
        public string Resto { get; set; }
        public string CodigoPostal { get; set; }
    }
}