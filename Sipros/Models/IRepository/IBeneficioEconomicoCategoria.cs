using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla BeneficioEconomicoCategoria.
    /// </summary>
    interface IBeneficioEconomicoCategoria
    {
        /// <summary>
        /// Función que retorna una lista de las categorías del beneficio económico.
        /// </summary>
        /// <returns></returns>
        IList<BeneficioEconomicoCategoriaDto> FetchAll();
    }
}