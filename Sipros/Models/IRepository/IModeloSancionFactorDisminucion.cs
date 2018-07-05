using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionFactorDisminucion.
    /// </summary>
    interface IModeloSancionFactorDisminucion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionFactorDisminucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        Boolean ExistsByModeloSancionComponenteAfectacionId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionFactorDisminucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        ModeloSancionFactorDisminucionDto GetByModeloSancionComponenteAfectacionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionFactorDisminucion.
        /// </summary>
        /// <param name="modeloSancionFactorDisminucionDto">Objeto ModeloSancionFactorDisminucionDto.</param>
        /// <returns></returns>
        ModeloSancionFactorDisminucionDto Add(ModeloSancionFactorDisminucionDto modeloSancionFactorDisminucionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionFactorDisminucion.
        /// </summary>
        /// <param name="modeloSancionFactorDisminucionDto">Objeto ModeloSancionFactorDisminucionDto.</param>
        /// <returns></returns>
        ModeloSancionFactorDisminucionDto Update(ModeloSancionFactorDisminucionDto modeloSancionFactorDisminucionDto);
    }
}