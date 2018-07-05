using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionHechoInstrumento.
    /// </summary>
    interface IModeloSancionHechoInstrumento
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHechoInstrumento.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <returns></returns>
        Boolean Exists(int modeloSancionHechoId, int instrumentoSmaId);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHechoInstrumento.</param>
        /// <returns></returns>
        ModeloSancionHechoInstrumentoDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="modeloSancionHechoInstrumentoDto">Objeto ModeloSancionHechoInstrumentoDto.</param>
        /// <returns></returns>
        ModeloSancionHechoInstrumentoDto Add(ModeloSancionHechoInstrumentoDto modeloSancionHechoInstrumentoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="modeloSancionHechoInstrumentoDto">Objeto ModeloSancionHechoInstrumentoDto.</param>
        /// <returns></returns>
        ModeloSancionHechoInstrumentoDto Update(ModeloSancionHechoInstrumentoDto modeloSancionHechoInstrumentoDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="instrumentoSmaId">Listado de instrumentos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int modeloSancionHechoId, IEnumerable<int> instrumentoSmaId, int usuarioId);

        /// <summary>
        /// Función que retorna un listado de instrumentos asociados a un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        IList<ModeloSancionHechoInstrumentoDto> FetchAll(int modeloSancionHechoId);
    }
}