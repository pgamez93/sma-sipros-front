using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PropuestaDerivacion.
    /// </summary>
    interface IPropuestaDerivacion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PropuestaDerivacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        PropuestaDerivacionDto GetByPropuestaId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PropuestaDerivacion.
        /// </summary>
        /// <param name="propuestaDerivacionDto">Objeto PropuestaDerivacionDto.</param>
        /// <returns></returns>
        PropuestaDerivacionDto Add(PropuestaDerivacionDto propuestaDerivacionDto);
    }
}