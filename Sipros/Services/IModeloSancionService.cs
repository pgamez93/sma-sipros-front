using System.Threading.Tasks;
using DataTransferObject.Model;

namespace Sipros.Services
{
    /// <summary>
    /// Interfaz que contiene las funciones de los modelos sancionatorios.
    /// </summary>
    public interface IModeloSancionService
    {
        /// <summary>
        /// Función que retorna los modelos sancionatorios terminos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sanción.</param>
        /// <returns></returns>
        Task<ModelosSancionatorios> ModelosSancionatoriosTerminados(int procesoSancionId);
    }
}
