using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla RelProcesoSancionPreInstruccion.
    /// </summary>
    interface IRelProcesoSancionPreInstruccion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla RelProcesoSancionPreInstruccion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        Boolean Exists(int procesoSancionId, int preInstruccionId);

        /// <summary>
        /// Función que retorna un identificador de pre-instrucción asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        Int32 GetPreInstruccionId(int procesoSancionId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla RelProcesoSancionPreInstruccion.
        /// </summary>
        /// <param name="relProcesoSancionPreInstruccionDto">Objeto RelProcesoSancionPreInstruccionDto.</param>
        /// <returns></returns>
        RelProcesoSancionPreInstruccionDto Add(RelProcesoSancionPreInstruccionDto relProcesoSancionPreInstruccionDto);
    }
}