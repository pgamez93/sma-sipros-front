using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla MedidaProvisionalFecha.
    /// </summary>
    interface IMedidaProvisionalFecha
    {
        /// <summary>
        /// Función que retorna una bitácora de hitos asociados a una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        IList<DatoMedidaProvisionalFechaCalendario> FetchAllByMedidaProvisionalFechaCalendarioId(int id);
    }
}