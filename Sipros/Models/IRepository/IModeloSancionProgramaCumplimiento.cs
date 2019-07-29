using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionProgramaCumplimiento.
    /// </summary>
    interface IModeloSancionProgramaCumplimiento
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        Boolean ExistsByModeloSancionHechoId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        ModeloSancionProgramaCumplimientoDto GetByModeloSancionHechoId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoDto">Objeto ModeloSancionProgramaCumplimientoDto.</param>
        /// <returns></returns>
        ModeloSancionProgramaCumplimientoDto Add(ModeloSancionProgramaCumplimientoDto modeloSancionProgramaCumplimientoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoDto">Objeto ModeloSancionProgramaCumplimientoDto.</param>
        /// <returns></returns>
        ModeloSancionProgramaCumplimientoDto Update(ModeloSancionProgramaCumplimientoDto modeloSancionProgramaCumplimientoDto);

        /// <summary>
        /// Método que permite eliminar un registro de la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        void Delete(int modeloSancionHechoId);
    }
}