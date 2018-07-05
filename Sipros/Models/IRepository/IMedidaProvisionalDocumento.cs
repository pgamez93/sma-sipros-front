using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla MedidaProvisionalDocumento.
    /// </summary>
    interface IMedidaProvisionalDocumento
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla MedidaProvisionalDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisionalDocumento.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla MedidaProvisionalDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisionalDocumento.</param>
        /// <returns></returns>
        MedidaProvisionalDocumentoDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla MedidaProvisionalDocumento.
        /// </summary>
        /// <param name="medidaProvisionalDocumentoDto">Objeto MedidaProvisionalDocumentoDto.</param>
        /// <returns></returns>
        MedidaProvisionalDocumentoDto Add(MedidaProvisionalDocumentoDto medidaProvisionalDocumentoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla MedidaProvisionalDocumento.
        /// </summary>
        /// <param name="medidaProvisionalDocumentoDto">Objeto MedidaProvisionalDocumentoDto.</param>
        /// <returns></returns>
        MedidaProvisionalDocumentoDto Update(MedidaProvisionalDocumentoDto medidaProvisionalDocumentoDto);

        /// <summary>
        /// Función que permite obtener el orden del próximo documento de una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        Int32 ObtenerProximoNumeroOrden(int id);
    }
}