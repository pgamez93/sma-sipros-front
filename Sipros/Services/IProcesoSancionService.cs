using System.Threading.Tasks;
using DataTransferObject.Dto;

namespace Sipros.Services
{
    /// <summary>
    /// Interfaz que contiene las funciones de los procedimientos sancionatorios.
    /// </summary>
    public interface IProcesoSancionService
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionVersion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        Task<ProcesoSancionVersionDto> GetProcesoSancionVersionByProcesoSancionId(int id);

        /// <summary>
        /// Función que genera un documento memorándum fiscal instructor y lo agrega al proceso de sanción
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso de sanción</param>
        /// <param name="usuarioId">Identificador del usuario</param>
        /// <returns></returns>
        Task<ProcesoSancionDocumentoDto> PostDocumentoMemorandumFiscalInstructorAsync(int procesoSancionId, int usuarioId);
    }
}