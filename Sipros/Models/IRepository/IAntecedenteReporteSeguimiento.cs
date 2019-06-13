using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla AntecedenteReporteSeguimiento.
    /// </summary>
    interface IAntecedenteReporteSeguimiento
    {
        /// <summary>
        /// Método que desactiva un registro asociada a una medida provisional determinada.
        /// </summary>
        /// <param name="reporteSeguimientoId">Identificador de la medida provisional.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int reporteSeguimientoId, int usuarioId);

        /// <summary>
        /// Función que se encarga de retorna una o más reporte de Seguimiento coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <returns></returns>
        IList<SPS_AntecedenteReporteSeguimiento_ResultDto> ListarReporteSeguimientoDisponible(string textoBuscador);

        ///// <summary>
        ///// Función que se encarga de retorna una o más reporte de Seguimiento asociadas a una unidad fiscalizable determinada.
        ///// </summary>
        ///// <param name="id">Identificador de una unidad fiscalizable.</param>
        ///// <returns></returns>
        //IList<SPS_AntecedenteReporteSeguimientoByUnidadFiscalizableId_ResultDto> ListarReporteSeguimientoByUnidadFiscalizableId(int id);
    }
}