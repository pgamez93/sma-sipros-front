using System.Threading.Tasks;
using Sipros.Models.ApiRest.Sif;

namespace Sipros.Services
{
    public interface IRequerimientoIngresoService
    {
        /// <summary>
        /// Función que retorna un objeto requerimiento de ingreso mediante identificador.
        /// </summary>
        /// <param name="id">Identificador del requerimiento de ingreso</param>
        /// <returns></returns>
        Task<RequerimientoIngreso> GetRequerimientoIngresoByIdAsync(int id);
    }
}