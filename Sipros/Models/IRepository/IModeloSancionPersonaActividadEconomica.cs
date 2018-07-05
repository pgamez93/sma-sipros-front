using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionPersonaActividadEconomica.
    /// </summary>
    interface IModeloSancionPersonaActividadEconomica
    {
        /// <summary>
        /// Función que retorna un registro de la tabla a ModeloSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="modeloSancionPersonaId">Identificador de la tabla ModeloSancionPersona.</param>
        /// <param name="actividadEconomicaSubCategoriaId">Identificador de la subcategoría de la actividad económica.</param>
        /// <returns></returns>
        ModeloSancionPersonaActividadEconomicaDto Get(int modeloSancionPersonaId, int actividadEconomicaSubCategoriaId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="modeloSancionPersonaActividadEconomicaDto">Objeto ModeloSancionPersonaActividadEconomicaDto.</param>
        /// <returns></returns>
        ModeloSancionPersonaActividadEconomicaDto Add(ModeloSancionPersonaActividadEconomicaDto modeloSancionPersonaActividadEconomicaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="modeloSancionPersonaActividadEconomicaDto">Objeto ModeloSancionPersonaActividadEconomicaDto.</param>
        /// <returns></returns>
        ModeloSancionPersonaActividadEconomicaDto Update(ModeloSancionPersonaActividadEconomicaDto modeloSancionPersonaActividadEconomicaDto);

        /// <summary>
        /// Función que retorna una lista de las actividades económicas asociadas a una persona de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionPersonaId">Identificador de la tabla ModeloSancionPersona.</param>
        /// <returns></returns>
        IList<ModeloSancionPersonaActividadEconomicaDto> FetchAll(int modeloSancionPersonaId);
    }
}