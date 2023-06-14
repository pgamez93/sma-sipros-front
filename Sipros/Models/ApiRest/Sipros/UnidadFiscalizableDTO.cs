namespace Sipros.Models.ApiRest.Sipros
{
    public class UnidadFiscalizableDTO
    {
        public int Id { get; set; }
        public BaseDTO Prefijo { get; set; }
        public BaseDTO Estado { get; set; }
        public string Nombre { get; set; }
        public string Complemento { get; set; }
        public bool InterRegional { get; set; }
        public bool Vinculada { get; set; }
        public string AliasRegulado { get; set; }
        public UbicacionUnidadFiscalizableDTO Ubicacion { get; set; }
    }
}