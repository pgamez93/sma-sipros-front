using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla MedidaProvisionalDocumentoTipo.
    /// </summary>
    interface IMedidaProvisionalDocumentoTipo
    {
        /// <summary>
        /// Función que retorna una lista filtrada de tipos de documentos de una medida provisional.
        /// </summary>
        /// <param name="tipoDocumentoId">Listado que contiene los identificadores de los tipos de documento.</param>
        /// <returns></returns>
        IList<MedidaProvisionalDocumentoTipoDto> FetchAll(IEnumerable<byte> tipoDocumentoId);
    }
}