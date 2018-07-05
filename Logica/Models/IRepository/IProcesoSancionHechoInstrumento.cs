using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataTransferObject.Dto;

namespace Logica.Models.IRepository
{
    interface IProcesoSancionHechoInstrumento
    {
        /// <summary>
        /// Obtiene todos los registros asociados al hecho procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        IList<ProcesoSancionHechoInstrumentoDto> FetchAllByProcesoSancionHechoId(int procesoSancionHechoId);
    }
}
