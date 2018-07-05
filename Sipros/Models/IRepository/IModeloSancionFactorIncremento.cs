using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionFactorIncremento.
    /// </summary>
    interface IModeloSancionFactorIncremento
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionFactorIncremento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        Boolean ExistsByModeloSancionComponenteAfectacionId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionFactorIncremento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        ModeloSancionFactorIncrementoDto GetByModeloSancionComponenteAfectacionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionFactorIncremento.
        /// </summary>
        /// <param name="modeloSancionFactorIncrementoDto">Objeto ModeloSancionFactorIncrementoDto.</param>
        /// <returns></returns>
        ModeloSancionFactorIncrementoDto Add(ModeloSancionFactorIncrementoDto modeloSancionFactorIncrementoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionFactorIncremento.
        /// </summary>
        /// <param name="modeloSancionFactorIncrementoDto">Objeto ModeloSancionFactorIncrementoDto.</param>
        /// <returns></returns>
        ModeloSancionFactorIncrementoDto Update(ModeloSancionFactorIncrementoDto modeloSancionFactorIncrementoDto);
    }
}