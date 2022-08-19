using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionNotificacion.
    /// </summary>
    interface IPreInstruccionNotificacion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionNotificacion.
        /// </summary>
        /// <param name="preInstruccionNotificacionId">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        Boolean Exists(int preInstruccionNotificacionId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionNotificacion.
        /// </summary>
        /// <param name="PreInstruccionNotificacionDto">Objeto PreInstruccionNotificacionDto.</param>
        /// <returns></returns>
        PreInstruccionNotificacionDto Add(PreInstruccionNotificacionDto preInstruccionNotificacionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionNotificacion.
        /// </summary>
        /// <param name="preInstruccionNotificacionDto">Objeto PreInstruccionNotificacionDto.</param>
        /// <returns></returns>
        PreInstruccionNotificacionDto Update(PreInstruccionNotificacionDto preInstruccionNotificacionDto);

    }
}