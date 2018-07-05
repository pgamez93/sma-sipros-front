using System;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionRequerimientoInformacion.
    /// </summary>
    interface IPreInstruccionRequerimientoInformacion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionRequerimientoInformacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionRequerimientoInformacion.</param>
        /// <returns></returns>
        PreInstruccionRequerimientoInformacionDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionRequerimientoInformacion.
        /// </summary>
        /// <param name="preInstruccionRequerimientoInformacionDto">Objeto PreInstruccionRequerimientoInformacionDto.</param>
        /// <returns></returns>
        PreInstruccionRequerimientoInformacionDto Add(PreInstruccionRequerimientoInformacionDto preInstruccionRequerimientoInformacionDto);

        /// <summary>
        /// Función que retorna un listado de los requerimientos de información de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        IList<RequerimientoInformacion> FetchAll(int preInstruccionId);

        /// <summary>
        /// Función que retorna el último identificador de un destinatario de un requerimiento de información de solicitud asociada a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        Byte? ObtenerUltimoRequerimientoDestinatarioId(int preInstruccionId);
    }
}