using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionHechoMateriaReceptor.
    /// </summary>
    interface IProcesoSancionHechoMateriaReceptor
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <param name="cuerpoReceptorId">Identificador del cuerpo receptor.</param>
        /// <returns></returns>
        Boolean Exists(int procesoSancionHechoId, byte cuerpoReceptorId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="procesoSancionHechoMateriaReceptorDto">Objeto ProcesoSancionHechoMateriaReceptorDto.</param>
        /// <returns></returns>
        ProcesoSancionHechoMateriaReceptorDto Add(ProcesoSancionHechoMateriaReceptorDto procesoSancionHechoMateriaReceptorDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <param name="cuerpoReceptorId">Listado de cuerpos receptores que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int procesoSancionHechoId, IEnumerable<byte> cuerpoReceptorId, int usuarioId);

        /// <summary>
        /// Función que retorna un listado de los cuerpos receptos asociados a un hecho determinado.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <returns></returns>
        IList<ProcesoSancionHechoMateriaReceptorDto> FetchAll(int procesoSancionHechoId);
    }
}