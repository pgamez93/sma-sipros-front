using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionInstructor.
    /// </summary>
    interface IPreInstruccionInstructor
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionInstructor.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionInstructor.</param>
        /// <returns></returns>
        PreInstruccionInstructorDto GetById(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionInstructor.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        PreInstruccionInstructorDto GetByPreInstruccionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionInstructor.
        /// </summary>
        /// <param name="preInstruccionInstructorDto">Objeto PreInstruccionInstructorDto.</param>
        /// <returns></returns>
        PreInstruccionInstructorDto Add(PreInstruccionInstructorDto preInstruccionInstructorDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionInstructor.
        /// </summary>
        /// <param name="preInstruccionInstructorDto">Objeto PreInstruccionInstructorDto.</param>
        /// <returns></returns>
        PreInstruccionInstructorDto Update(PreInstruccionInstructorDto preInstruccionInstructorDto);

        /// <summary>
        /// Función que valida si el usuario está asignado como instructor o técnico de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        Boolean ValidarEncargadoPreInstruccion(int preInstruccionId, int usuarioId);

        /// <summary>
        /// Función que retorna un listado histórico la asignación de encargados de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionInstructor.</param>
        /// <returns></returns>
        IList<SPS_PreInstruccionHistorialInstructor_ResultDto> ObtenerListadoHistoricoEncargados(int id);

        /// <summary>
        /// Función que retorna información básica de instructores asociados a un listado de pre-instrucciones.
        /// </summary>
        /// <param name="preInstruccionId">Identificadores de pre-instrucción.</param>
        /// <returns></returns>
        IList<SPS_InformacionInstructorByPreInstruccionId_ResultDto> ObtenerInformacionInstructor(IEnumerable<int> preInstruccionId);
    }
}