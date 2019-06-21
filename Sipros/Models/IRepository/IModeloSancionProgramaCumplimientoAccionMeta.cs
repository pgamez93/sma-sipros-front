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
        /// Función que valida si existe un registro en la tabla ModeloSancionProgramaCumplimientoAccionMeta.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoId">Identificador de la tabla ModeloSancionProgramaCumplimiento.</param>
        /// <param name="accionMetaId">Identificador de la acción del programa de cumplimiento.</param>
        /// <returns></returns>
        Boolean Exists(int modeloSancionProgramaCumplimientoId, int accionMetaId);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionProgramaCumplimientoAccionMeta.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoId">Identificador de la tabla ModeloSancionProgramaCumplimiento.</param>
        /// <param name="accionMetaId">Identificador de la acción del programa de cumplimiento.</param>
        /// <returns></returns>
        ModeloSancionProgramaCumplimientoAccionMetaDto Get(int modeloSancionProgramaCumplimientoId, int accionMetaId);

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