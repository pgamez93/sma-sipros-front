using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PropuestaAntecedente.
    /// </summary>
    interface IPropuestaDetalle
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PropuestaDetalle.
        /// </summary>
        /// <param name="id">Identificador de la tabla PropuestaDetalle.</param>
        /// <returns></returns>
        PropuestaDetalleDto GetByPropuestaDetalleId(int id);

        /// <summary>
        /// Función que obtiene un registro de la tabla PropuestaDetalle mediante identificador de propuesta.
        /// </summary>
        /// <param name="id">Identificador de Propuesta</param>
        /// <returns></returns>
        PropuestaDetalleDto GetByPropuestaDetalleByPropuestaId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PropuestaDetalle.
        /// </summary>
        /// <param name="propuestaDetalleDto">Objeto PropuestaDetalleDto.</param>
        /// <returns></returns>
        PropuestaDetalleDto Add(PropuestaDetalleDto propuestaDetalleDto);
    }
}