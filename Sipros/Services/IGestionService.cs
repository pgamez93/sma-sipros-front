using System.Threading.Tasks;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Services
{
    public interface IGestionService
    {
        /// <summary>
        /// Función que retorna un listado de pre-instrucciones y/o procesos sancionatorios asociados a casos de ruido
        /// </summary>
        /// <returns></returns>
        Task<List<PreInstruccionRuidoAsignado>> ObtenerProcesosRuidoAsignados();
    }
}