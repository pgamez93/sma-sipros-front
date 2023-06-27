using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a los antecedentes derivados a DSC.
    /// </summary>
    public interface IAntecedente
    {
        /// <summary>
        /// Función que retorna un registro de la tabla Denuncia.
        /// </summary>
        /// <param name="id">Identificador de la tabla Denuncia.</param>
        /// <returns></returns>
        Antecedente GetDenunciaById(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoFiscalizacion.</param>
        /// <returns></returns>
        Antecedente GetProcesoFiscalizacionById(int id);

        /// <summary>
        /// Función que retorna un listado de antecedente de procesos de fiscalización.
        /// </summary>
        /// <param name="listadoId">Listado de identificadores de procesos de fiscalización.</param>
        /// <returns></returns>
        IList<Antecedente> GetProcesoFiscalizacionById(IList<int> listadoId);

        /// <summary>
        /// Función que retorna un registro de la tabla MedidaProvisional.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        Antecedente GetMedidaProvisionalById(int id);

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