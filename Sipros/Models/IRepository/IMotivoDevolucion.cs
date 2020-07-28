using DataTransferObject.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PropuestaMotivo.
    /// </summary>
    interface IMotivoDevolucion
    {
        Task<List<MotivoDevolucion>> GetMotivoDevolucionBySistemaId(int sistemaId, int destinoSistemaId, int tipoPublicacionId);
    }
}