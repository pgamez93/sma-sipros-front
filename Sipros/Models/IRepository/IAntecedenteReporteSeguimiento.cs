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
        /// Función que se encarga de retorna una o más reporte de seguimiento coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <returns></returns>
        IList<SPS_AntecedenteReporteSeguimiento_ResultDto> ListarReporteSeguimientoDisponible(string textoBuscador);
    }
}