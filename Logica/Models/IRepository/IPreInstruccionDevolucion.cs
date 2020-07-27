using System;
using DataTransferObject.Dto;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionDevolucion.
    /// </summary>
    interface IPreInstruccionDevolucion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDevolucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <returns></returns>
        PreInstruccionDevolucionDto GetById(int id);

        /// <summary>
        /// Función que retorna el identificador de una pre-instrucción a través del identificador de la tabla PreInstruccionDevolucion.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <returns></returns>
        Int32 GetPreInstruccionIdByPreInstruccionDevolucionId(int preInstruccionDevolucionId);

        /// <summary>
        /// Funcion que obtiene el motivo de una devolución determinada
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identtificador de la devolución</param>
        /// <returns></returns>
        Int32 ObtenerTipoDevolucionMotivoId(int preInstruccionDevolucionId);
    }
}