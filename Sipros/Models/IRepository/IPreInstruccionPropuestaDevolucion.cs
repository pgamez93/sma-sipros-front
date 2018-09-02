using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionPropuestaDevolucion.
    /// </summary>
    interface IPreInstruccionPropuestaDevolucion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuestaDevolucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        PreInstruccionPropuestaDevolucionDto GetByPreInstruccionPropuestaId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionPropuestaDevolucion.
        /// </summary>
        /// <param name="preInstruccionPropuestaDevolucionDto">Objeto PreInstruccionPropuestaDevolucionDto.</param>
        /// <returns></returns>
        PreInstruccionPropuestaDevolucionDto Add(PreInstruccionPropuestaDevolucionDto preInstruccionPropuestaDevolucionDto);
    }
}