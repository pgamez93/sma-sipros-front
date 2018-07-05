using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using DataTransferObject.Dto;
namespace Logica.Models
{
    [DataContract]
    public class ProcesoSancionHechoInstrumento
    {
        [DataMember()]
        public int ProcesoSancionHechoInstrumentoId { get; set; }

        [DataMember()]
        public int ProcesoSancionHechoId { get; set; }

        [DataMember()]
        public int InstrumentoSmaId { get; set; }

        [DataMember()]
        public DateTime FechaRegistro { get; set; }

        [DataMember()]
        public bool EstadoRegistroId { get; set; }

        [DataMember()]
        public int UsuarioId { get; set; }

        /// <summary>
        /// Transforma un objeto ProcesoSancionHechoInstrumentoDto a Logica.Models.ProcesoSancionHechoInstrumento
        /// </summary>
        /// <param name="datos"></param>
        public static explicit operator ProcesoSancionHechoInstrumento(ProcesoSancionHechoInstrumentoDto datos)
        {
            // Resultado a retornar
            ProcesoSancionHechoInstrumento procesoSancionHechoInstrumento = null;

            // Se transforma el objeto
            if (datos!=null)
            {
                procesoSancionHechoInstrumento = new ProcesoSancionHechoInstrumento()
                {
                    EstadoRegistroId= datos.EstadoRegistroId,
                    FechaRegistro= datos.FechaRegistro,
                    InstrumentoSmaId = datos.InstrumentoSmaId,
                    ProcesoSancionHechoId = datos.ProcesoSancionHechoId,
                    ProcesoSancionHechoInstrumentoId = datos.ProcesoSancionHechoInstrumentoId,
                    UsuarioId = datos.UsuarioId,
                };
            }

            // Se retorna el objeto generado
            return procesoSancionHechoInstrumento;
        }
    }
}
