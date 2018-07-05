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
        /// Función que retorna un registro de la tabla ModeloSancion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        ModeloSancionDto Get(int procesoSancionId, int procesoSancionVersionId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancion.
        /// </summary>
        /// <param name="modeloSancionDto">Objeto ModeloSancionDto.</param>
        /// <returns></returns>
        ModeloSancionDto Add(ModeloSancionDto modeloSancionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancion.
        /// </summary>
        /// <param name="modeloSancionDto">Objeto ModeloSancionDto.</param>
        /// <returns></returns>
        ModeloSancionDto Update(ModeloSancionDto modeloSancionDto);

        /// <summary>
        /// Función que retorna el resumen de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        DataTransferObject.Model.ModeloSancion Resumen(int procesoSancionId);

        /// <summary>
        /// Función que retorna el resumen completo de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        DataTransferObject.Model.ModeloSancion ResumenCompleto(int procesoSancionId, int procesoSancionVersionId);

        /// <summary>
        /// Método que permite desactivar la versión activa de un modelo sancionatorio.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void DesactivarModeloSancion(int procesoSancionId, int procesoSancionVersionId, int usuarioId);
    }
}