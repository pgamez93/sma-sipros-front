using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataTransferObject.Dto;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz para acceder a los hechos
    /// </summary>
    interface IProcesoSancionHecho
    {
        /// <summary>
        /// Obtiene el hecho por id
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        ProcesoSancionHechoDto GetById(int procesoSancionHechoId);

        /// <summary>
        /// Obtiene todos los hechos por procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        IList<ProcesoSancionHechoDto> FetchAllByProcesoSancionId(int procesoSancionHechoId);
    }
}
