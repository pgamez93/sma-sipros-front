using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionVersion.
    /// </summary>
    interface IProcesoSancionVersion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionVersion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        ProcesoSancionVersionDto GetByProcesoSancionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionVersion.
        /// </summary>
        /// <param name="procesoSancionVersionDto">Objeto ProcesoSancionVersionDto.</param>
        /// <returns></returns>
        ProcesoSancionVersionDto Add(ProcesoSancionVersionDto procesoSancionVersionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionVersionDto.
        /// </summary>
        /// <param name="procesoSancionVersionDto">Objeto ProcesoSancionVersionDto.</param>
        /// <returns></returns>
        ProcesoSancionVersionDto Update(ProcesoSancionVersionDto procesoSancionVersionDto);
    }
}