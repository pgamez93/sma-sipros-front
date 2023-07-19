using System;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancion.
    /// </summary>
    interface IProcesoSancion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un resumen liviano de un procedimiento sancionatorio determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        DatoProcesoSancion Resumen(int id);

        /// <summary>
        /// Función que retorna un listado de procesos sancionatorios asociados a un listado de unidades fiscalizables para desplegarlos en el buscador de SAFA.
        /// </summary>
        /// <param name="unidadFiscalizableId">Listado de unidades fiscalizables.</param>
        /// <returns></returns>
        IList<DatoProcesoSancion> ListarProcesoSancionBuscadorSafa(IEnumerable<int> unidadFiscalizableId);

        /// <summary>
        /// Función que retorna un listado de procesos sancionatorios para desplegarlos en el buscador de SAFA.
        /// </summary>
        /// <param name="procesoSancionId">Listado de procesos sancionatorios.</param>
        /// <returns></returns>
        IList<DatoProcesoSancion> ListarProcesoSancionBuscadorSafaByProcesoSancionId(IEnumerable<int> procesoSancionId);

        /// <summary>
        /// Función que retorna un objeto ProcesosSancion, adecuado para ser utilizado por el sistema PdC.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        ProcesoSancionPdC GetProcesoSancionByIdForPdC(int procesoSancionId);

        /// <summary>
        /// Función que obtiene los registros de la tabla ProcesoSancion, asociados a la persona. Si el id de la persona es nulo, no se filtra por ese dato.
        /// </summary>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <returns></returns>
        IList<DataTransferObject.Dto.SPS_ProcesoSancionPdCByPersonaId_ResultDto> ProcesoSancionPdCByPersonaId(int? personaId = null);

        /// <summary>
        /// Función que obtiene procesos sancionatorios mediante una unidad fiscalizable y exclusión de estados.
        /// </summary>
        /// <param name="unidadFiscalizableId">Identificador de la unidad fiscalizable</param>
        /// <param name="lstEstadosExcluidos">Colección de identificadores de estados a excluir</param>
        /// <returns></returns>
        IList<DatoProcesoSancion> GetProcesoSancionByUnidadFiscalizable(int unidadFiscalizableId, List<byte> lstEstadosExcluidos);
    }
}