using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a los antecedentes derivados a DSC.
    /// </summary>
    interface IAntecedente
    {
        /// <summary>
        /// Función que se encarga de retorna uno o más antecedentes (denuncias, medidas provisionales, procesos de fiscalización, reportes de seguimiento) asociadas a una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="id">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        IList<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto> GetAntecedenteByUnidadFiscalizableId(int id);

        /// <summary>
        /// Función que retorna el objeto Antecedente con información de un reporte de seguimiento ambiental.
        /// </summary>
        /// <param name="id">Identificador del reporte de seguimiento.</param>
        /// <returns></returns>
        Antecedente GetReporteSeguimientoById(int id);
    }
}