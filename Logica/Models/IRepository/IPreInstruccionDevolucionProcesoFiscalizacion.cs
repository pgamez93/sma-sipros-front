using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
    /// </summary>
    interface IPreInstruccionDevolucionProcesoFiscalizacion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        PreInstruccionDevolucionProcesoFiscalizacionDto Get(int preInstruccionDevolucionId, int procesoFiscalizacionId);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionProcesoFiscalizacionDto">Objeto PreInstruccionDevolucionProcesoFiscalizacionDto.</param>
        /// <returns></returns>
        PreInstruccionDevolucionProcesoFiscalizacionDto Update(PreInstruccionDevolucionProcesoFiscalizacionDto preInstruccionDevolucionProcesoFiscalizacionDto);

        /// <summary>
        /// Función que retorna un listado de registros de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <returns></returns>
        IList<PreInstruccionDevolucionProcesoFiscalizacionDto> FetchAll(int preInstruccionDevolucionId);
    }
}