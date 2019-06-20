using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionProgramaCumplimientoAccionMeta.
    /// </summary>
    interface IModeloSancionProgramaCumplimientoAccionMeta
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionProgramaCumplimientoAccionMeta.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoAccionMetaDto">Objeto ModeloSancionProgramaCumplimientoAccionMetaDto.</param>
        /// <returns></returns>
        ModeloSancionProgramaCumplimientoAccionMetaDto Add(ModeloSancionProgramaCumplimientoAccionMetaDto modeloSancionProgramaCumplimientoAccionMetaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionProgramaCumplimientoAccionMeta.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoAccionMetaDto">Objeto ModeloSancionProgramaCumplimientoAccionMetaDto.</param>
        /// <returns></returns>
        ModeloSancionProgramaCumplimientoAccionMetaDto Update(ModeloSancionProgramaCumplimientoAccionMetaDto modeloSancionProgramaCumplimientoAccionMetaDto);
    }
}