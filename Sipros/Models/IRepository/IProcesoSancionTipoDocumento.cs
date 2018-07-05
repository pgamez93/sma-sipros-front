using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionTipoDocumento.
    /// </summary>
    interface IProcesoSancionTipoDocumento
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionTipoDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionTipoDocumento.</param>
        /// <returns></returns>
        ProcesoSancionTipoDocumentoDto GetById(int id);

        /// <summary>
        /// Función que retorna una lista de los tipos de documentos de un proceso sancionatorio.
        /// </summary>
        /// <returns></returns>
        IList<ProcesoSancionTipoDocumentoDto> FetchAll();

        /// <summary>
        /// Función que retorna una lista filtrada de tipos de documentos de un proceso sancionatorio.
        /// </summary>
        /// <param name="tipoDocumentoId">Listado que contiene los identificadores de los tipos de documento.</param>
        /// <returns></returns>
        IList<ProcesoSancionTipoDocumentoDto> FetchAll(IEnumerable<Byte> tipoDocumentoId);
    }
}