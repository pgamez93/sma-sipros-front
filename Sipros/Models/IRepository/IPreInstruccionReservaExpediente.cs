using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionReservaExpediente.
    /// </summary>
    interface IPreInstruccionReservaExpediente
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        Boolean ExistsByPreInstruccionId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        PreInstruccionReservaExpedienteDto GetByPreInstruccionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="relPreInstruccionReservaExpedienteDto">Objeto PreInstruccionReservaExpedienteDto.</param>
        /// <returns></returns>
        PreInstruccionReservaExpedienteDto Add(PreInstruccionReservaExpedienteDto relPreInstruccionReservaExpedienteDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="preInstruccionReservaExpedienteDto">Objeto PreInstruccionReservaExpedienteDto.</param>
        /// <returns></returns>
        PreInstruccionReservaExpedienteDto Update(PreInstruccionReservaExpedienteDto preInstruccionReservaExpedienteDto);

        /// <summary>
        /// Función que se encarga de retorna el próximo número disponible de un expediente de sancionatorio.
        /// </summary>
        /// <param name="tipoSancionId">Identificador del tipo de sancionatorio.</param>
        /// <param name="añoSancionatorio">Año del tipo de sancionatorio.</param>
        /// <returns></returns>
        Int32 ObtenerProximoExpedienteDisponible(string tipoSancionId, string añoSancionatorio);

        /// <summary>
        /// Función que valida que exista un expediente ya reservado a una pre-instrucción.
        /// </summary>
        /// <param name="expediente">Expediente de sancionatorio.</param>
        /// <returns></returns>
        Boolean ExisteReservaExpediente(string expediente);

        /// <summary>
        /// Función que retorna un listado de la reserva de expedientes de sancionatorios realizados.
        /// </summary>
        /// <returns></returns>
        IList<VWS_ListadoReservaExpedienteDto> ListadoReservaExpediente();
    }
}