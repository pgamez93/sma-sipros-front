using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionPersonaActividadEconomica.
    /// </summary>
    interface IProcesoSancionPersonaActividadEconomica
    {
        /// <summary>
        /// Función que retorna un registro de la tabla a ProcesoSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="procesoSancionPersonaId">Identificador de la tabla ProcesoSancionPersona.</param>
        /// <param name="actividadEconomicaSubCategoriaId">Identificador de la subcategoría de la actividad económica.</param>
        /// <returns></returns>
        ProcesoSancionPersonaActividadEconomicaDto Get(int procesoSancionPersonaId, int actividadEconomicaSubCategoriaId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="procesoSancionPersonaActividadEconomicaDto">Objeto ProcesoSancionPersonaActividadEconomicaDto.</param>
        /// <returns></returns>
        ProcesoSancionPersonaActividadEconomicaDto Add(ProcesoSancionPersonaActividadEconomicaDto procesoSancionPersonaActividadEconomicaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="procesoSancionPersonaActividadEconomicaDto">Objeto ProcesoSancionPersonaActividadEconomicaDto.</param>
        /// <returns></returns>
        ProcesoSancionPersonaActividadEconomicaDto Update(ProcesoSancionPersonaActividadEconomicaDto procesoSancionPersonaActividadEconomicaDto);

        /// <summary>
        /// Función que retorna una lista de las actividades económicas asociadas a una persona de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionPersonaId">Identificador de la tabla ProcesoSancionPersona.</param>
        /// <returns></returns>
        IList<ProcesoSancionPersonaActividadEconomicaDto> FetchAll(int procesoSancionPersonaId);
    }
}