using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionComponenteAfectacionCircunstancia.
    /// </summary>
    interface IModeloSancionComponenteAfectacionCircunstancia
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionComponenteAfectacionCircunstancia.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionId">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <param name="circunstanciaValorSeriedadId">Identificador de la circunstancia del valor de seriedad.</param>
        /// <returns></returns>
        Boolean Exists(int modeloSancionComponenteAfectacionId, byte circunstanciaValorSeriedadId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionComponenteAfectacionCircunstancia.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionCircunstanciaDto">Objeto ModeloSancionComponenteAfectacionCircunstanciaDto.</param>
        /// <returns></returns>
        ModeloSancionComponenteAfectacionCircunstanciaDto Add(ModeloSancionComponenteAfectacionCircunstanciaDto modeloSancionComponenteAfectacionCircunstanciaDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionId">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <param name="circunstanciaValorSeriedadId">Listado de cuerpos receptores que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int modeloSancionComponenteAfectacionId, IEnumerable<byte> circunstanciaValorSeriedadId, int usuarioId);
    }
}