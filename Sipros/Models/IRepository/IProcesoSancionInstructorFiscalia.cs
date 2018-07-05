
namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionInstructorFiscalia.
    /// </summary>
    interface IProcesoSancionInstructorFiscalia
    {
        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionInstructorFiscalia.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int procesoSancionId, int usuarioId);
    }
}