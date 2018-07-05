using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionUnidadFiscalizable.
    /// </summary>
    interface IProcesoSancionUnidadFiscalizable
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionUnidadFiscalizable.
        /// </summary>
        /// <param name="procesoSancionUnidadFiscalizableDto">Objeto ProcesoSancionUnidadFiscalizableDto.</param>
        /// <returns></returns>
        ProcesoSancionUnidadFiscalizableDto Add(ProcesoSancionUnidadFiscalizableDto procesoSancionUnidadFiscalizableDto);
    }
}