using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionHistorialPublico.
    /// </summary>
    interface IProcesoSancionHistorialPublico
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHistorialPublico.
        /// </summary>
        /// <param name="procesoSancionHistorialPublicoDto">Objeto ProcesoSancionHistorialPublicoDto.</param>
        void Add(ProcesoSancionHistorialPublicoDto procesoSancionHistorialPublicoDto);
    }
}