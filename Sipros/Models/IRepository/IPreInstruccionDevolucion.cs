using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionDevolucion.
    /// </summary>
    interface IPreInstruccionDevolucion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDevolucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAccion.</param>
        /// <returns></returns>
        PreInstruccionDevolucionDto GetByPreInstruccionAccionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionDevolucion.
        /// </summary>
        /// <param name="preInstruccionDevolucionDto">Objeto PreInstruccionDevolucionDto.</param>
        /// <returns></returns>
        PreInstruccionDevolucionDto Add(PreInstruccionDevolucionDto preInstruccionDevolucionDto);

        /// <summary>
        /// Función que retorna un listado de las devoluciones definitivas de informe de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionTipoAccionId">Identificador del tipo de acción.</param>
        /// <returns></returns>
        IList<DevolucionDefinitiva> FetchAll(int preInstruccionId, byte preInstruccionTipoAccionId);
    }
}