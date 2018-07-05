using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionHechoMateriaReceptor.
    /// </summary>
    interface IModeloSancionHechoMateriaReceptor
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="cuerpoReceptorId">Identificador del cuerpo receptor.</param>
        /// <returns></returns>
        Boolean Exists(int modeloSancionHechoId, byte cuerpoReceptorId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="modeloSancionHechoMateriaReceptorDto">Objeto ModeloSancionHechoMateriaReceptorDto.</param>
        /// <returns></returns>
        ModeloSancionHechoMateriaReceptorDto Add(ModeloSancionHechoMateriaReceptorDto modeloSancionHechoMateriaReceptorDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ModeloSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="cuerpoReceptorId">Listado de cuerpos receptores que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int modeloSancionHechoId, IEnumerable<byte> cuerpoReceptorId, int usuarioId);

        /// <summary>
        /// Función que retorna un listado de materia receptoras asociados a un hecho de modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        IList<ModeloSancionHechoMateriaReceptorDto> FetchAll(int modeloSancionHechoId);
    }
}