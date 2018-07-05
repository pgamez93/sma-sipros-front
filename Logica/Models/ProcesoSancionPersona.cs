using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Logica.Models
{
    [DataContract()]
    public class ProcesoSancionPersona
    {
        [DataMember()]
        public int ProcesoSancionPersonaId { get; set; }

        [DataMember()]
        public int ProcesoSancionId { get; set; }

        [DataMember()]
        public int PersonaId { get; set; }

        [DataMember()]
        public byte SectorPersonaId { get; set; }

        [DataMember()]
        public byte TipoPersonaTamanoId { get; set; }

        [DataMember()]
        public string RutTitular { get; set; }

        [DataMember()]
        public string NombreTitular { get; set; }

        [DataMember()]
        public DateTime FechaRegistro { get; set; }

        [DataMember()]
        public bool EstadoRegistroId { get; set; }

        [DataMember()]
        public int UsuarioId { get; set; }


        /// <summary>
        /// Convierte un objeto DataTransferObject.Dto.ProcesoSancionPersonaDto en Logica.Models.ProcesoSancionPersona
        /// </summary>
        /// <param name="datos"></param>
        public static explicit operator ProcesoSancionPersona(DataTransferObject.Dto.ProcesoSancionPersonaDto datos)
        {
            // Resultado a retornar
            ProcesoSancionPersona procesoSancionPersona = null;

            // Se transforman los datos
            if (datos!=null)
            {
                procesoSancionPersona = new ProcesoSancionPersona()
                {
                    ProcesoSancionPersonaId = datos.ProcesoSancionPersonaId,
                    ProcesoSancionId = datos.ProcesoSancionId,
                    PersonaId = datos.PersonaId,
                    SectorPersonaId = datos.SectorPersonaId,
                    TipoPersonaTamanoId = datos.TipoPersonaTamanoId,
                    RutTitular = datos.RutTitular,
                    NombreTitular = datos.NombreTitular,
                    FechaRegistro = datos.FechaRegistro,
                    EstadoRegistroId = datos.EstadoRegistroId,
                    UsuarioId = datos.UsuarioId
                };
            }

            // Se retornan los datos generados
            return procesoSancionPersona;
        }
    }
}
