using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionPersona.
    /// </summary>
    interface IModeloSancionPersona
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionPersona.
        /// </summary>
        /// <param name="modeloSancionId">Identificador de la tabla ModeloSancionPersona.</param>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <returns></returns>
        ModeloSancionPersonaDto Get(int modeloSancionId, int personaId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionPersona.
        /// </summary>
        /// <param name="modeloSancionPersonaDto">Objeto ModeloSancionPersonaDto.</param>
        /// <returns></returns>
        ModeloSancionPersonaDto Add(ModeloSancionPersonaDto modeloSancionPersonaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionPersona.
        /// </summary>
        /// <param name="modeloSancionPersonaDto">Objeto ModeloSancionPersonaDto.</param>
        /// <returns></returns>
        ModeloSancionPersonaDto Update(ModeloSancionPersonaDto modeloSancionPersonaDto);

        /// <summary>
        /// Función que retorna un listado de las personas asociadas a un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador de la tabla ModeloSancion.</param>
        /// <returns></returns>
        IList<ModeloSancionPersonaDto> FetchAll(int modeloSancionId);
    }
}