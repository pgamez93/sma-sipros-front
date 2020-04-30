using System.Threading.Tasks;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso al webservice del sistema de programa de cumplimiento.
    /// </summary>
    interface ISpdc
    {
        /// <summary>
        /// Función que retorna un listado de las acciones asociados a un proceso sanción.
        /// </summary>
        /// <param name="id">Identificador del procedimiento sancionatorio.</param>
        /// <returns></returns>
        Task<List<AccionMeta>> GetAccionMetaByProcesoSancionId(int id);
    }
}