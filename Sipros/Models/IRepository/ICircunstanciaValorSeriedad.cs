using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla CircunstanciaValorSeriedad.
    /// </summary>
    interface ICircunstanciaValorSeriedad
    {
        /// <summary>
        /// Función que retorna una lista de las circunstancias que configuran el valor de seriedad.
        /// </summary>
        /// <returns></returns>
        IList<CircunstanciaValorSeriedadDto> FetchAll();
    }
}