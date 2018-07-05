using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataTransferObject.Dto;

namespace Logica.Models.IRepository
{
    public interface IProcesoSancionPersona
    {
        /// <summary>
        /// Obtiene los registros por procesoSancionId
        /// </summary>
        /// <param name="procesoSancionId"></param>
        /// <returns></returns>
        IList<ProcesoSancionPersonaDto> FetchAllByProcesoSancionId(int procesoSancionId);
    }
}
