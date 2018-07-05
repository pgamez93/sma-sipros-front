using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla HistorialDescargaDocumento.
    /// </summary>
    interface IHistorialDescargaDocumento
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla HistorialDescargaDocumento.
        /// </summary>
        /// <param name="historialDescargaDocumentoDto">Objeto HistorialDescargaDocumentoDto.</param>
        /// <param name="destinoId">Identificador de la tabla de destino.</param>
        /// <returns></returns>
        void Add(HistorialDescargaDocumentoDto historialDescargaDocumentoDto, byte destinoId);
    }
}