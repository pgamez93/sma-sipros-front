using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla EstadoProcesoFiscalizacionSancion.
    /// </summary>
    interface IEstadoProcesoFiscalizacionSancion
    {
        /// <summary>
        /// Función que retorna una lista de los estados de los procesos de fiscalización en DSC.
        /// </summary>
        /// <returns></returns>
        IList<EstadoProcesoFiscalizacionSancionDto> FetchAll();
    }
}