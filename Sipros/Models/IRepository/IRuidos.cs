using System.Threading.Tasks;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones pertenecientes al rest de RUIDOS.
    /// </summary>
    public interface IRuidos
    {
        /// <summary>
        /// Función que retorna los resultados de los reportes de ruido asociado a un listado de procesos de fiscalización
        /// </summary>
        /// <param name="listProcesosFiscalizacionId">Listado de identificadores de procesos de fiscalización</param>
        /// <returns></returns>
        Task<List<InformeResultadoRuido>> GetInformeResultadoRuidoPorProcesoFiscalizacion(List<int> listProcesosFiscalizacionId);

        /// <summary>
        /// Función que obtiene un informe de ruidos mediante su identificador
        /// </summary>
        /// <param name="id">Identificador del informe de ruido</param>
        /// <returns></returns>
        Task<InformeRuido> GetInformeRuidoByIdAsync(int id);

        /// <summary>
        /// Función que obtiene un listado de informes de ruido
        /// </summary>
        /// <param name="ids">Colección de identificadores de informes de ruido</param>
        /// <returns></returns>
        Task<List<InformeRuido>> GetInformeRuidoByIdAsync(IEnumerable<int> ids);
    }
}