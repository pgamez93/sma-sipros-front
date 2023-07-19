
namespace DataTransferObject.Dto.ExternalDto
{
    public class ProcesoFiscalizacionDto
    {
        public int Id { get; set; }
        public string Expediente { get; set; }
        public BaseDto  UnidadFiscalizable { get; set; }
    }
}