using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla AntecedenteMedidaProvisional.
    /// </summary>
    interface IAntecedenteMedidaProvisional
    {
        /// <summary>
        /// Método que desactiva un registro asociada a una medida provisional determinada.
        /// </summary>
        /// <param name="medidaProvisionalId">Identificador de la medida provisional.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int medidaProvisionalId, int usuarioId);

        /// <summary>
        /// Función que se encarga de retorna una o más medidas provisionales coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <returns></returns>
        IList<SPS_AntecedenteMedidaProvisional_ResultDto> ListarMedidaProvisionalDisponible(string textoBuscador);

        /// <summary>
        /// Función que se encarga de retorna una o más medidas provisionales asociadas a una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="id">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        IList<SPS_AntecedenteMedidaProvisionalByUnidadFiscalizableId_ResultDto> ListarMedidaProvisionalByUnidadFiscalizableId(int id);
    }
}