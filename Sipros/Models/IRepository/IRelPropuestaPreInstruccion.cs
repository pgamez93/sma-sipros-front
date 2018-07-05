using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla RelPropuestaPreInstruccion.
    /// </summary>
    interface IRelPropuestaPreInstruccion
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla RelPropuestaPreInstruccion.
        /// </summary>
        /// <param name="relPropuestaPreInstruccionDto">Objeto RelPropuestaPreInstruccionDto.</param>
        /// <returns></returns>
        RelPropuestaPreInstruccionDto Add(RelPropuestaPreInstruccionDto relPropuestaPreInstruccionDto);

        /// <summary>
        /// Función que retorna el identificador de una pre-instrucción asociada a una propuesta.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta de pre-instrucción.</param>
        /// <returns></returns>
        Int32 ObtenerPreInstruccionId(int preInstruccionPropuestaId);

        /// <summary>
        /// Función que retorna un listado de identificadores de pre-instrucción asociada a una propuesta.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta de pre-instrucción.</param>
        /// <returns></returns>
        IList<Int32> ObtenerListadoPreInstruccionId(int preInstruccionPropuestaId);

        /// <summary>
        /// Función que retorna un registro de la tabla RelPropuestaPreInstruccion.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        RelPropuestaPreInstruccionDto ObtenerRelacionUltimaPropuestaAprobada(int preInstruccionId);
    }
}