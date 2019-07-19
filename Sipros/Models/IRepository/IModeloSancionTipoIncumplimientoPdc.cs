using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionTipoIncumplimientoPdc.
    /// </summary>
    interface IModeloSancionTipoIncumplimientoPdc
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionTipoIncumplimientoPdc.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionTipoIncumplimientoPdc.</param>
        /// <returns></returns>
        ModeloSancionTipoIncumplimientoPdcDto GetById(byte id);

        /// <summary>
        /// Función que retorna una lista de los tipos de incumplimiento de programa de cumplimiento del modelo sancionatorio.
        /// </summary>
        /// <returns></returns>
        IList<ModeloSancionTipoIncumplimientoPdcDto> FetchAll();
    }
}