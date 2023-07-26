using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccion.
    /// </summary>
    interface IPreInstruccion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        PreInstruccionDto GetById(int id);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccion.
        /// </summary>
        /// <param name="preInstruccionDto">Objeto PreInstruccionDto.</param>
        /// <returns></returns>
        PreInstruccionDto Update(PreInstruccionDto preInstruccionDto);

        /// <summary>
        /// Función que retorna un resumen de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        DatoPreInstruccion Resumen(int id);

        /// <summary>
        /// Función que obtiene pre-instrucciones mediante una unidad fiscalizable y exclusión de estados.
        /// </summary>
        /// <param name="unidadFiscalizableId">Identificador de la unidad fiscalizable</param>
        /// <param name="lstEstadosExcluidos">Colección de identificadores de estados a excluir</param>
        /// <returns></returns>
        IList<DatoPreInstruccion> GetPreInstruccionesByUnidadFiscalizable(int unidadFiscalizableId, List<byte> lstEstadosExcluidos);
    }
}