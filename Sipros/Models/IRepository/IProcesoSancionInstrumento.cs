using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionInstrumento.
    /// </summary>
    interface IProcesoSancionInstrumento
    {
        /// <summary>
        /// Método que se encarga de grabar un registro en la tabla ProcesoSancionInstrumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Save(int procesoSancionId, int instrumentoSmaId, int usuarioId);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionInstrumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="instrumentoSmaId">Listado de instrumentos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int procesoSancionId, IEnumerable<int> instrumentoSmaId, int usuarioId);
    }
}