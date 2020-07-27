using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PropuestaAntecedente.
    /// </summary>
    interface IPropuestaAntecedente
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PropuestaAntecedente.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        PropuestaAntecedenteDto GetByPropuestaId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PropuestaAntecedente.
        /// </summary>
        /// <param name="propuestaAntecedenteDto">Objeto PropuestaAntecedenteDto.</param>
        /// <returns></returns>
        PropuestaAntecedenteDto Add(PropuestaAntecedenteDto propuestaAntecedenteDto);
    }
}