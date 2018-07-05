using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionAntecedente.
    /// </summary>
    interface IProcesoSancionAntecedente
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionAntecedente.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoAntecedenteId">Identificador de la tabla ProcesoSancionTipoAntecedente.</param>
        /// <param name="antecedenteId">Identificador del antecedente.</param>
        /// <returns></returns>
        Boolean Exists(int procesoSancionId, byte procesoSancionTipoAntecedenteId, int antecedenteId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionAntecedente.
        /// </summary>
        /// <param name="procesoSancionAntecedenteDto">Objeto ProcesoSancionAntecedenteDto.</param>
        /// <returns></returns>
        ProcesoSancionAntecedenteDto Add(ProcesoSancionAntecedenteDto procesoSancionAntecedenteDto);

        /// <summary>
        /// Función que retorna los identificadores de un tipo de antecedente parametrizado asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoAntecedenteId">Identificador de la tabla ProcesoSancionTipoAntecedente.</param>
        /// <returns></returns>
        IEnumerable<Int32> ObtenerListadoAntecedenteId(int procesoSancionId, byte procesoSancionTipoAntecedenteId);
    }
}