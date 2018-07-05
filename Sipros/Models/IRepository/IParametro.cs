using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla Parametro.
    /// </summary>
    interface IParametro
    {
        /// <summary>
        /// Función que retorna un registro de la tabla Parametro
        /// </summary>
        /// <param name="nombreParametro">Nombre del parametro.</param>
        /// <returns></returns>
        ParametroDto Get(string nombreParametro);
    }
}