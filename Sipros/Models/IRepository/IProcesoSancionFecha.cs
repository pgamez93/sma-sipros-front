using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionFecha.
    /// </summary>
    interface IProcesoSancionFecha
    {
        /// <summary>
        /// Función que valida si existe un registro activo en la tabla ProcesoSancionFecha.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador de la tabla ProcesoSancionTipoFecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        Boolean Exists(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId);

        /// <summary>
        /// Función que obtiene un registro de la tabla ProcesoSancionFecha.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador de la tabla ProcesoSancionTipoFecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        ProcesoSancionFechaDto Get(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionFecha.
        /// </summary>
        /// <param name="procesoSancionFechaDto">Objeto ProcesoSancionFechaDto.</param>
        /// <returns></returns>
        ProcesoSancionFechaDto Add(ProcesoSancionFechaDto procesoSancionFechaDto);

        /// <summary>
        /// Método que desactiva un registro asociada a un proceso sancionatorio y tipología de fecha determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador de la tabla ProcesoSancionTipoFecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId, int usuarioId);

        /// <summary>
        /// Método que desactiva todos los registros activos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int procesoSancionId, int usuarioId);

        /// <summary>
        /// Función que retorna una fecha correspondiente a un proceso sancionatorio y tipología determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador de la tabla ProcesoSancionTipoFecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        DateTime? ObtenerFecha(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId);
        
        /// <summary>
        /// Función que retorna la fecha de la última formulación de cargos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        DateTime ObtenerFechaFormulacionCargos(int procesoSancionId);

        /// <summary>
        /// Actualiza un registro proceso sancion fecha
        /// </summary>
        /// <param name="procesoSancionFechaDto">objeto de tipo </param>
        ProcesoSancionFechaDto Update(ProcesoSancionFechaDto procesoSancionFechaDto);
    }
}