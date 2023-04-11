using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancion.
    /// </summary>
    interface IModeloSancion
    {
        /// <summary>
        /// Función que valida si existe un registro activo en la tabla ModeloSancion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        Boolean Exists(int procesoSancionId, int procesoSancionVersionId);

        /// <summary>
        /// Función que se encarga de validar si se encuentra disponible para edición el modelo sancionatorio de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        Boolean AvailableForEditing(int procesoSancionId, int procesoSancionVersionId);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        ModeloSancionDto Get(int procesoSancionId, int procesoSancionVersionId);

        /// <summary>
        /// Función que retorna el modelo sancionatorio disponible para edición de un proceso sancionatorio determinado
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        ModeloSancionDto GetAvailableForEditing(int procesoSancionId, int procesoSancionVersionId);
    }
}