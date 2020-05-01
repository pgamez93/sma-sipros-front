using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionAccion.
    /// </summary>
    public interface IPreInstruccionAccion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionAccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAccion.</param>
        /// <returns></returns>
        PreInstruccionAccionDto GetById(int id);
        
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionAccion.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla aaaa.</param>
        /// <param name="preInstruccionTipoAccionId">Identificador de la tabla aaaa.</param>
        /// <returns></returns>
        PreInstruccionAccionDto Get(int preInstruccionId, byte preInstruccionTipoAccionId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionAccion.
        /// </summary>
        /// <param name="preInstruccionAccionDto">Objeto PreInstruccionAccionDto.</param>
        /// <returns></returns>
        PreInstruccionAccionDto Add(PreInstruccionAccionDto preInstruccionAccionDto);

        /// <summary>
        /// Función que retorna un listado de los archivos provisionales de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        IList<PreInstruccionAccionDto> FetchAllArchivoProvisional(int preInstruccionId);

        /// <summary>
        /// Función que retorna un listado de las asistencias de corrección temprana de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        IList<PreInstruccionAccion> FetchAllCorreccionTemprana(int preInstruccionId);
    }
}