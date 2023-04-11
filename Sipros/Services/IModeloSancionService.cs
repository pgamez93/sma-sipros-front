using DataTransferObject.Dto;
using System.Threading.Tasks;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Services
{
    /// <summary>
    /// Interfaz que contiene las funciones de los modelos sancionatorios.
    /// </summary>
    public interface IModeloSancionService
    {
        /// <summary>
        /// Función que retorna una lista de las categorías del beneficio económico.
        /// </summary>
        /// <returns></returns>
        Task<List<BeneficioEconomicoCategoriaDto>> BeneficioEconomicoCategoriaFetchAll();

        /// <summary>
        /// Función que retorna un listado de las categorías de afectación.
        /// </summary>
        /// <returns></returns>
        Task<List<CategoriaAfectacionDto>> CategoriaAfectacionFetchAll();

        /// <summary>
        /// Función que retorna una lista de las circunstancias que configuran el valor de seriedad.
        /// </summary>
        /// <returns></returns>
        Task<List<CircunstanciaValorSeriedadDto>> CircunstanciaValorSeriedadFetchAll();

        /// <summary>
        /// Función que retorna el resumen de un modelo sancionatorio determinado
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="id">Identificador del modelo sancionatorio</param>
        /// <returns></returns>
        Task<ModeloSancion> GetResumenModeloSancionByIdAsync(int procesoSancionId, int id);

        /// <summary>
        /// Función que retorna el resumen completo de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        Task<ModeloSancion> GetResumenModeloSancion(int procesoSancionId, int procesoSancionVersionId);

        /// <summary>
        /// Función que retorna una lista de los tipos de incumplimiento de programa de cumplimiento del modelo sancionatorio.
        /// </summary>
        /// <returns></returns>
        Task<List<ModeloSancionTipoIncumplimientoPdcDto>> ModeloSancionTipoIncumplimientoPdcFetchAll();

        /// <summary>
        /// Función que retorna los modelos sancionatorios terminos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sanción.</param>
        /// <returns></returns>
        Task<ModelosSancionatorios> ModelosSancionatoriosTerminados(int procesoSancionId);
    }
}
