using DataTransferObject.Dto;
using System.Runtime.Serialization;

namespace Logica.Models
{
    [DataContract]
    public class EstadoProcesoFiscalizacionSancion
    {
        [DataMember]
        public int EstadoProcesoFiscalizacionSancionId { get; set; }
        [DataMember]
        public string Nombre { get; set; }

        public static explicit operator EstadoProcesoFiscalizacionSancion(EstadoProcesoFiscalizacionSancionDto estadoProcesoFiscalizacionSancionDto)
        {
            return new EstadoProcesoFiscalizacionSancion
            {
                EstadoProcesoFiscalizacionSancionId = estadoProcesoFiscalizacionSancionDto.EstadoProcesoFiscalizacionSancionId,
                Nombre = estadoProcesoFiscalizacionSancionDto.GlosaEstadoProcesoFiscalizacionSancion
            };
        }
    }
}