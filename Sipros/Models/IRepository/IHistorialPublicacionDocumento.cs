using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla HistorialPublicacionDocumento.
    /// </summary>
    interface IHistorialPublicacionDocumento
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla HistorialPublicacionDocumento.
        /// </summary>
        /// <param name="historialPublicacionDocumentoDto">Objeto HistorialPublicacionDocumentoDto.</param>
        /// <returns></returns>
        HistorialPublicacionDocumentoDto Add(HistorialPublicacionDocumentoDto historialPublicacionDocumentoDto);
    }
}