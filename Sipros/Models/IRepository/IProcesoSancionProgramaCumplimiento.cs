using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionProgramaCumplimiento.
    /// </summary>
    interface IProcesoSancionProgramaCumplimiento
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        Boolean ExistsByProcesoSancionId(int id);

        ///// <summary>
        ///// Función que retorna un registro de la tabla ProcesoSancionProgramaCumplimiento.
        ///// </summary>
        ///// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        ///// <returns></returns>
        ProcesoSancionProgramaCumplimientoDto GetByProcesoSancionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionProgramaCumplimientoDto">Objeto ProcesoSancionProgramaCumplimientoDto.</param>
        /// <returns></returns>
        ProcesoSancionProgramaCumplimientoDto Add(ProcesoSancionProgramaCumplimientoDto procesoSancionProgramaCumplimientoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionProgramaCumplimientoDto">Objeto ProcesoSancionProgramaCumplimientoDto.</param>
        /// <returns></returns>
        ProcesoSancionProgramaCumplimientoDto Update(ProcesoSancionProgramaCumplimientoDto procesoSancionProgramaCumplimientoDto);
    }
}