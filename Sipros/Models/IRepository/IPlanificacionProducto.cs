using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla Parametro.
    /// </summary>
    interface IPlanificacionProducto
    {
        /// <summary>
        /// Función que retorna todos los registros activos de la tabla PlanificacionProductoTipo.
        /// </summary>
        /// <returns></returns>
        IList<PlanificacionProductoTipoDto> FetchAllPlanificacionProductoTipo();
    }
}