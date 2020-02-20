using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionHechoMulta.
    /// </summary>
    interface IProcesoSancionHechoMulta
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHechoMulta.
        /// </summary>
        /// <param name="procesoSancionHechoMultaDto">Objeto ProcesoSancionHechoMultaDto.</param>
        /// <returns></returns>
        ProcesoSancionHechoMultaDto Add(ProcesoSancionHechoMultaDto procesoSancionHechoMultaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionHechoMulta.
        /// </summary>
        /// <param name="procesoSancionHechoMultaDto">Objeto ProcesoSancionHechoMultaDto.</param>
        /// <returns></returns>
        ProcesoSancionHechoMultaDto Update(ProcesoSancionHechoMultaDto procesoSancionHechoMultaDto);
    }
}