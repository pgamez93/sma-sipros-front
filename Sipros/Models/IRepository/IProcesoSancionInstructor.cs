using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionInstructor.
    /// </summary>
    interface IProcesoSancionInstructor
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionInstructor.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionInstructor.</param>
        /// <returns></returns>
        ProcesoSancionInstructorDto GetById(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionInstructor.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        ProcesoSancionInstructorDto GetByProcesoSancionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionInstructor.
        /// </summary>
        /// <param name="procesoSancionInstructorDto">Objeto ProcesoSancionInstructorDto.</param>
        /// <returns></returns>
        ProcesoSancionInstructorDto Add(ProcesoSancionInstructorDto procesoSancionInstructorDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionInstructor.
        /// </summary>
        /// <param name="procesoSancionInstructorDto">Objeto ProcesoSancionInstructorDto.</param>
        /// <returns></returns>
        ProcesoSancionInstructorDto Update(ProcesoSancionInstructorDto procesoSancionInstructorDto);

        /// <summary>
        /// Función que valida si el usuario está asignado como instructor o técnico de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        Boolean ValidarEncargadoProcesoSancion(int procesoSancionId, int usuarioId);
    }
}