using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionCuestionario.
    /// </summary>
    interface IProcesoSancionCuestionario
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionCuestionario.
        /// </summary>
        /// <param name="procesoSancionCuestionarioDto">Objeto ProcesoSancionCuestionarioDto.</param>
        /// <returns></returns>
        ProcesoSancionCuestionarioDto Add(ProcesoSancionCuestionarioDto procesoSancionCuestionarioDto);
    }
}