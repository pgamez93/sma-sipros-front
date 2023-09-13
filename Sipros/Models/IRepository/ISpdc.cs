using System.Threading.Tasks;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso al webservice del sistema de programa de cumplimiento.
    /// </summary>
    interface ISpdc
    {
        /// <summary>
        /// Función que retorna un listado de las acciones asociados a un proceso sanción.
        /// </summary>
        /// <param name="id">Identificador del procedimiento sancionatorio.</param>
        /// <returns></returns>
        Task<List<AccionMeta>> GetAccionMetaByProcesoSancionId(int id);

        /// <summary>
        /// Obtiene el programa de cumplimiento del proceso sancionatorio
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <returns></returns>
        Task<long?> GetProgramaCumplimiento(int procesoSancionId);

        /// <summary>
        /// Actualiza el estado del programa de cumplimiento
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="estadoId">Estado del programa de cumplimiento</param>
        /// <returns></returns>
        Task<bool> CambiarEstadoProgramaCumplimiento(int procesoSancionId, byte estadoId);

        /// <summary>
        /// Obtiene el reporte final del Programna de cumplimiento
        /// </summary>
        /// <param name="programaCumplimientoId">Identificador del programa de cumplimiento</param>
        /// <returns></returns>
        Task<dynamic> ObtenerReporteFinalProgramaCumplimiento(long programaCumplimientoId);
    }
}