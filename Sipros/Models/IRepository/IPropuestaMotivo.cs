using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PropuestaMotivo.
    /// </summary>
    interface IPropuestaMotivo
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PropuestaMotivo.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        PropuestaMotivoDto GetByPropuestaId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PropuestaMotivo.
        /// </summary>
        /// <param name="propuestaMotivoDto">Objeto PropuestaMotivoDto.</param>
        /// <returns></returns>
        PropuestaMotivoDto Add(PropuestaMotivoDto propuestaMotivoDto);
    }
}