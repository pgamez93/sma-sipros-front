using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccion.
    /// </summary>
    interface IModeloSancionComponenteAfectacion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        Boolean ExistsByModeloSancionHechoId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        ModeloSancionComponenteAfectacionDto GetByModeloSancionHechoId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionDto">Objeto ModeloSancionComponenteAfectacionDto.</param>
        /// <returns></returns>
        ModeloSancionComponenteAfectacionDto Add(ModeloSancionComponenteAfectacionDto modeloSancionComponenteAfectacionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionDto">Objeto ModeloSancionComponenteAfectacionDto.</param>
        /// <returns></returns>
        ModeloSancionComponenteAfectacionDto Update(ModeloSancionComponenteAfectacionDto modeloSancionComponenteAfectacionDto);
    }
}