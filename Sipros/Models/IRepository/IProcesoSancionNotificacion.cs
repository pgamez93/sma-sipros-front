using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionNotificacion.
    /// </summary>
    interface IProcesoSancionNotificacion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionNotificacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionNotificacion.</param>
        /// <returns></returns>
        ProcesoSancionNotificacionDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionNotificacion.
        /// </summary>
        /// <param name="procesoSancionNotificacionDto">Objeto ProcesoSancionNotificacionDto.</param>
        /// <returns></returns>
        ProcesoSancionNotificacionDto Add(ProcesoSancionNotificacionDto procesoSancionNotificacionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionNotificacion.
        /// </summary>
        /// <param name="procesoSancionNotificacionDto">Objeto ProcesoSancionNotificacionDto.</param>
        /// <returns></returns>
        ProcesoSancionNotificacionDto Update(ProcesoSancionNotificacionDto procesoSancionNotificacionDto);

        /// <summary>
        /// Método que desactiva todos los registros activos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int procesoSancionId, int usuarioId);
    }
}