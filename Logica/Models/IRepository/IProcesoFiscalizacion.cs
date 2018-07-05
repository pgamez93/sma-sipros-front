using DataTransferObject.Model;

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
    }
}