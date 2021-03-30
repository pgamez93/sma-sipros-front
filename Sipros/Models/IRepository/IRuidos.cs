using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones pertenecientes al rest de RUIDOS.
    /// </summary>
    interface IRuidos
    {
        Task<List<DataTransferObject.Model.InformeResultadoRuido>> GetInformeResultadoRuidoPorProcesoFiscalizacion(List<int> listProcesosFiscalizacionId);
    }
}