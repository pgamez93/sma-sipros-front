using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla RelPreInstruccionUnidadFiscalizable.
    /// </summary>
    interface IRelPreInstruccionUnidadFiscalizable
    {
        /// <summary>
        /// Función que retorna un registro de la tabla RelPreInstruccionUnidadFiscalizable.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        IList<RelPreInstruccionUnidadFiscalizableDto> GetByPreInstruccionId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla RelPreInstruccionUnidadFiscalizable.
        /// </summary>
        /// <param name="id">Listado que contiene identificadores de la tabla PreInstruccion.</param>
        /// <returns></returns>
        IList<RelPreInstruccionUnidadFiscalizableDto> GetByPreInstruccionId(IEnumerable<Int32> id);
    }
}