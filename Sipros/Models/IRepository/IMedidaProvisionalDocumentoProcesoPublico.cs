using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla MedidaProvisionalDocumentoProcesoPublico.
    /// </summary>
    interface IMedidaProvisionalDocumentoProcesoPublico
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla MedidaProvisionalDocumentoProcesoPublicoDto.
        /// </summary>
        /// <param name="medidaProvisionalDocumentoProcesoPublicoDto">Objeto MedidaProvisionalDocumentoProcesoPublicoDto.</param>
        /// <returns></returns>
        MedidaProvisionalDocumentoProcesoPublicoDto Add(MedidaProvisionalDocumentoProcesoPublicoDto medidaProvisionalDocumentoProcesoPublicoDto);
    }
}