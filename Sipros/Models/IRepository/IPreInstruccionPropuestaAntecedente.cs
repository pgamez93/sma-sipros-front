using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionPropuestaAntecedente.
    /// </summary>
    interface IPreInstruccionPropuestaAntecedente
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuestaAntecedente.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        PreInstruccionPropuestaAntecedenteDto GetByPreInstruccionPropuestaId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionPropuestaAntecedente.
        /// </summary>
        /// <param name="preInstruccionPropuestaAntecedenteDto">Objeto PreInstruccionPropuestaAntecedenteDto.</param>
        /// <returns></returns>
        PreInstruccionPropuestaAntecedenteDto Add(PreInstruccionPropuestaAntecedenteDto preInstruccionPropuestaAntecedenteDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionPropuestaAntecedente.
        /// </summary>
        /// <param name="preInstruccionPropuestaAntecedenteDto">Objeto PreInstruccionPropuestaAntecedenteDto.</param>
        /// <returns></returns>
        PreInstruccionPropuestaAntecedenteDto Update(PreInstruccionPropuestaAntecedenteDto preInstruccionPropuestaAntecedenteDto);
    }
}