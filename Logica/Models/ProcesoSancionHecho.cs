using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;


namespace Logica.Models
{
    [DataContract]
    public class ProcesoSancionHecho
    {
        [DataMember()]
        public int ProcesoSancionHechoId { get; set; }

        [DataMember()]
        public int ProcesoSancionId { get; set; }

        [DataMember()]
        public byte? TipoHechoId { get; set; }

        [DataMember()]
        public byte InfraccionId { get; set; }

        [DataMember()]
        public byte? SancionId { get; set; }

        [DataMember()]
        public byte OrigenHechoId { get; set; }

        [DataMember()]
        public byte? ClasificacionInfraccionId { get; set; }

        [DataMember()]
        public byte Numero { get; set; }

        [DataMember()]
        public string Detalle { get; set; }

        [DataMember()]
        public string DetalleSancion { get; set; }

        [DataMember()]
        public DateTime FechaRegistro { get; set; }

        [DataMember()]
        public bool EstadoRegistroId { get; set; }

        [DataMember()]
        public int UsuarioId { get; set; }

        /// <summary>
        /// Se transforma un objeto DataTransferObject.Dto.ProcesoSancionHechoDto en Logica.Models.ProcesoSancionHecho
        /// </summary>
        /// <param name="datos"></param>
        public static explicit operator ProcesoSancionHecho (DataTransferObject.Dto.ProcesoSancionHechoDto datos)
        {
            // Datos a retornar
            ProcesoSancionHecho procesoSancionHecho = null;

            // Se transforman los datos 
            if (datos!=null) // No deben ser nulos.
            {
                procesoSancionHecho = new ProcesoSancionHecho()
                {
                    ClasificacionInfraccionId = datos.ClasificacionInfraccionId,
                    Detalle = datos.Detalle,
                    DetalleSancion = datos.DetalleSancion,
                    EstadoRegistroId = datos.EstadoRegistroId,
                    FechaRegistro = datos.FechaRegistro,
                    InfraccionId = datos.InfraccionId,
                    Numero = datos.Numero,
                    OrigenHechoId = datos.OrigenHechoId,
                    ProcesoSancionHechoId = datos.ProcesoSancionHechoId,
                    ProcesoSancionId = datos.ProcesoSancionId,
                    SancionId = datos.SancionId,
                    TipoHechoId = datos.TipoHechoId,
                    UsuarioId = datos.UsuarioId,
                };
            }

            // Se retornan los datos obtenidos.
            return procesoSancionHecho;
        }
    }
}
