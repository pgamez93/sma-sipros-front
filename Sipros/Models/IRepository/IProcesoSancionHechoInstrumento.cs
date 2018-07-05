using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionHechoInstrumento.
    /// </summary>
    interface IProcesoSancionHechoInstrumento
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHechoInstrumento.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <returns></returns>
        Boolean Exists(int procesoSancionHechoId, int instrumentoSmaId);

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHechoInstrumento.</param>
        /// <returns></returns>
        ProcesoSancionHechoInstrumentoDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="procesoSancionHechoInstrumentoDto">Objeto ProcesoSancionHechoInstrumentoDto.</param>
        /// <returns></returns>
        ProcesoSancionHechoInstrumentoDto Add(ProcesoSancionHechoInstrumentoDto procesoSancionHechoInstrumentoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="procesoSancionHechoInstrumentoDto">Objeto ProcesoSancionHechoInstrumentoDto.</param>
        /// <returns></returns>
        ProcesoSancionHechoInstrumentoDto Update(ProcesoSancionHechoInstrumentoDto procesoSancionHechoInstrumentoDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de hecho.</param>
        /// <param name="instrumentoSmaId">Listado de instrumentos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int procesoSancionHechoId, IEnumerable<int> instrumentoSmaId, int usuarioId);

        /// <summary>
        /// Función que retorna un listado de instrumentos asociados a un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        IList<ProcesoSancionHechoInstrumentoDto> FetchAll(int procesoSancionId);

        /// <summary>
        /// Función que retorna un listado de instrumentos asociados a un hecho determinado.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <returns></returns>
        IList<ProcesoSancionHechoInstrumentoDto> FetchAllByProcesoSancionHechoId(int procesoSancionHechoId);
    }
}