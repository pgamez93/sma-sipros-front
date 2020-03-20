using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla RelPropuestaPreInstruccionTipo.
    /// </summary>
    interface IRelPropuestaPreInstruccionTipo
    {
        /// <summary>
        /// Función que retorna un registro de la tabla RelPropuestaPreInstruccionTipo.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        IList<RelPropuestaPreInstruccionTipoDto> GetByPropuestaId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla RelPropuestaPreInstruccionTipo.
        /// </summary>
        /// <param name="relPropuestaPreInstruccionTipoDto">Objeto RelPropuestaPreInstruccionTipoDto.</param>
        /// <returns></returns>
        RelPropuestaPreInstruccionTipoDto Add(RelPropuestaPreInstruccionTipoDto relPropuestaPreInstruccionTipoDto);
    }
}