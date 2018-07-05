using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionPropuestaAgrupacion.
    /// </summary>
    interface IPreInstruccionPropuestaAgrupacion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuestaAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        PreInstruccionPropuestaAgrupacionDto GetByPreInstruccionPropuestaId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionPropuestaAgrupacion.
        /// </summary>
        /// <param name="preInstruccionPropuestaAgrupacionDto">Objeto PreInstruccionPropuestaAgrupacionDto.</param>
        /// <returns></returns>
        PreInstruccionPropuestaAgrupacionDto Add(PreInstruccionPropuestaAgrupacionDto preInstruccionPropuestaAgrupacionDto);
    }
}