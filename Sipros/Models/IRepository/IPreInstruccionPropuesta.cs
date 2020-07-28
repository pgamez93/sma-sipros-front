using System;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionPropuesta.
    /// </summary>
    interface IPreInstruccionPropuesta
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        PreInstruccionPropuestaDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Objeto PreInstruccionPropuestaDto.</param>
        /// <returns></returns>
        PreInstruccionPropuestaDto Add(PreInstruccionPropuestaDto preInstruccionPropuestaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Objeto PreInstruccionPropuestaDto.</param>
        /// <returns></returns>
        PreInstruccionPropuestaDto Update(PreInstruccionPropuestaDto preInstruccionPropuestaDto);

        /// <summary>
        /// Función que retorna un listado de propuestas asociadas a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        IList<PreInstruccionPropuesta> FetchAllByPreInstruccionId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstrucción.</param>
        /// <returns></returns>
        PreInstruccionPropuestaDto ObtenerUltimaPropuestaGenerada(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstrucción.</param>
        /// <returns></returns>
        PreInstruccionPropuestaDto ObtenerUltimaPropuestaAprobada(int id);

        /// <summary>
        /// Función que valida si existe una propuesta asociada a una pre-instrucción sin respuesta de jefatura.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        Boolean ExistePropuestaSinRespuesta(int id);

        /// <summary>
        /// Función que retorna un listado de propuestas sin respuestas asociadas a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        IList<PreInstruccionPropuestaDto> ObtenerPropuestasSinRespuesta(int id);

        /// <summary>
        /// Función que retorna un listado de propuestas de pre-instrucción pendientes.
        /// </summary>
        /// <returns></returns>
        IList<VWS_ListadoPropuestaDto> ObtenerPropuestasPendientes();

        /// <summary>
        /// Función que retorna un listado de propuestas pendientes de un tipo de propuesta determinado.
        /// </summary>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <returns></returns>
        IList<SPS_ListadoPropuestaPreInstruccion_ResultDto> ObtenerPropuestasPendientes(byte tipoPropuestaId);

        /// <summary>
        /// Función que retorna un listado de propuestas de pre-instrucción pendientes.
        /// </summary>
        /// <param name="año">Año de las propuestas respondidas.</param>
        /// <returns></returns>
        IList<VWS_ListadoPropuestaDto> ObtenerPropuestasRespondidas(int año);

        /// <summary>
        /// Función que retorna un listado de propuestas respondidas de un tipo de propuestas determinado.
        /// </summary>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <param name="año">Año de las propuestas respondidas.</param>
        /// <returns></returns>
        IList<SPS_ListadoPropuestaPreInstruccion_ResultDto> ObtenerPropuestasRespondidas(byte tipoPropuestaId, int año);

        /// <summary>
        /// Función que retorna un listado de identificadores de propuestas de pre-instrucción asociadas a un usuario.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <param name="listadoPropuestaId">Listado que contiene identificadores de propuestas.</param>
        /// <returns></returns>
        IEnumerable<Int32> ObtenerPreInstruccionPropuestaId(int usuarioId, IEnumerable<int> listadoPropuestaId);

        /// <summary>
        /// Función que retorna un listado de identificadores de pre-instrucción asociadas a un usuario.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <param name="listadoPropuestaId">Listado que contiene identificadores de propuestas.</param>
        /// <returns></returns>
        IEnumerable<Int32> ObtenerPreInstruccionId(int usuarioId, IEnumerable<int> listadoPropuestaId);

        /// <summary>
        /// Función que retorna un resumen de una propuesta determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        PreInstruccionPropuesta Resumen(int id);
    }
}