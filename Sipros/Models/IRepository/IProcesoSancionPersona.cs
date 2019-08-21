using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionPersona.
    /// </summary>
    interface IProcesoSancionPersona
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionPersona.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <returns></returns>
        ProcesoSancionPersonaDto Get(int procesoSancionId, int personaId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionPersona.
        /// </summary>
        /// <param name="procesoSancionPersonaDto">Objeto ProcesoSancionPersonaDto.</param>
        /// <returns></returns>
        ProcesoSancionPersonaDto Add(ProcesoSancionPersonaDto procesoSancionPersonaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionPersona.
        /// </summary>
        /// <param name="procesoSancionPersonaDto">Objeto ProcesoSancionPersonaDto.</param>
        /// <returns></returns>
        ProcesoSancionPersonaDto Update(ProcesoSancionPersonaDto procesoSancionPersonaDto);

        /// <summary>
        /// Función que retorna un listado personas asociadas a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        IList<ProcesoSancionPersonaDto> FetchAll(int procesoSancionId);

        bool Delete(int procesoSancionId, int usuarioId);
    }
}