using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla RequerimientoInformacionDestinatario.
    /// </summary>
    interface IRequerimientoInformacionDestinatario
    {
        /// <summary>
        /// Función que retorna un registro de la tabla RequerimientoInformacionDestinatario.
        /// </summary>
        /// <param name="id">Identificador de la tabla RequerimientoInformacionDestinatario.</param>
        /// <returns></returns>
        RequerimientoInformacionDestinatarioDto GetById(int id);

        /// <summary>
        /// Función que retorna una lista de los destinatarios de un requerimiento de información.
        /// </summary>
        /// <returns></returns>
        IList<RequerimientoInformacionDestinatarioDto> FetchAll();
    }
}