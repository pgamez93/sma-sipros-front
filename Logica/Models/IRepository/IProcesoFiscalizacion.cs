using DataTransferObject.Dto.ExternalDto;
using DataTransferObject.Model;
using System.Threading.Tasks;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de Proceso de Fiscalización.
    /// </summary>
    interface IProcesoFiscalizacion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoFiscalizacion.</param>
        /// <returns></returns>
        Antecedente GetById(int id);

        /// <summary>
        /// Función que obtiene un proceso de fiscalización mediante identificador.
        /// </summary>
        /// <param name="id">Identificador del proceso de fiscalización</param>
        /// <returns></returns>
        Task<ProcesoFiscalizacionDto> GetProcesoFiscalizacionAsync(int id);
    }
}