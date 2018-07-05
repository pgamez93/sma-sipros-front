using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionHechoMateriaReceptor.
    /// </summary>
    interface IPreInstruccionHechoMateriaReceptor
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionHechoMateriaReceptor.
        /// </summary>
        /// <param name="preInstruccionHechoId">Identificador de la tabla PreInstruccionHecho.</param>
        /// <param name="cuerpoReceptorId">Identificador del cuerpo receptor.</param>
        /// <returns></returns>
        Boolean Exists(int preInstruccionHechoId, byte cuerpoReceptorId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionHechoMateriaReceptor.
        /// </summary>
        /// <param name="preInstruccionHechoMateriaReceptorDto">Objeto PreInstruccionHechoMateriaReceptorDto.</param>
        /// <returns></returns>
        PreInstruccionHechoMateriaReceptorDto Add(PreInstruccionHechoMateriaReceptorDto preInstruccionHechoMateriaReceptorDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla PreInstruccionHechoMateriaReceptor.
        /// </summary>
        /// <param name="preInstruccionHechoId">Identificador de la tabla PreInstruccionHecho.</param>
        /// <param name="cuerpoReceptorId">Listado de cuerpos receptores que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int preInstruccionHechoId, IEnumerable<byte> cuerpoReceptorId, int usuarioId);
    }
}