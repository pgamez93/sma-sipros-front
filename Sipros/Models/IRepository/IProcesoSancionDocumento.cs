using System;
using DataTransferObject.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionDocumento.
    /// </summary>
    interface IProcesoSancionDocumento
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionDocumento.</param>
        /// <returns></returns>
        Task<Boolean> Exists(int id);

        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador de la tabla ProcesoSancionTipoDocumento.</param>
        /// <returns></returns>
        Boolean Exists(int procesoSancionId, int procesoSancionVersionId, byte procesoSancionTipoDocumentoId);

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionDocumento.</param>
        /// <returns></returns>
        Task<ProcesoSancionDocumentoDto> GetById(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador de la tabla ProcesoSancionTipoDocumento.</param>
        /// <returns></returns>
        ProcesoSancionDocumentoDto Get(int procesoSancionId, int procesoSancionVersionId, byte procesoSancionTipoDocumentoId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionDocumentoDto">Objeto ProcesoSancionDocumentoDto.</param>
        /// <returns></returns>
        ProcesoSancionDocumentoDto Add(ProcesoSancionDocumentoDto procesoSancionDocumentoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionDocumentoDto">Objeto ProcesoSancionDocumentoDto.</param>
        /// <returns></returns>
        ProcesoSancionDocumentoDto Update(ProcesoSancionDocumentoDto procesoSancionDocumentoDto);

        /// <summary>
        /// Función que retorna un listado de registros activos de la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        IList<ProcesoSancionDocumentoDto> FetchAll(int id);

        /// <summary>
        /// Función que permite obtener el orden del próximo documento de una procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        Int32 ObtenerProximoOrden(int id);

        /// <summary>
        /// Función que retorna el último último memo generado por DSC.
        /// </summary>
        Int16 ObtenerProximoNumeroMemoDsc();

        /// <summary>
        /// Función que retorna un registro de un documento que se encuentra publicado en snifa.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionDocumento.</param>
        /// <returns></returns>
        Task<ProcesoSancionDocumentoDto> ObtenerDocumentoPublico(int id);

        /// <summary>
        /// Función que retorna el último documento de un proceso sancionatorio, descartando una tipología de documento determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador de la tabla ProcesoSancionTipoDocumento.</param>
        /// <returns></returns>
        ProcesoSancionDocumentoDto ObtenerUltimoDocumentoConExclusión(int procesoSancionId, byte procesoSancionTipoDocumentoId);

        /// <summary>
        /// Método que se encarga de quitar la marca de programa de cumplimiento a un documento asociado a un proceso determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void DesactivarDocumentoProgramaCumplimiento(int procesoSancionId, int usuarioId);
    }
}