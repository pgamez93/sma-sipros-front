using LibreriaBaseSma.SisfaService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso al webservice del SISFA.
    /// </summary>
    interface ISisfa
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="antecedenteProcesoFiscalizacionId">Identificador del proceso de fiscalización en el saco de SIPROS.</param>
        /// <param name="estadogeneralId"></param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        RespuestaProceso ActualizarEstadoDerivacion(int procesoFiscalizacionId, int antecedenteProcesoFiscalizacionId, int estadogeneralId, int usuarioId);

        /// <summary>
        /// Función encargada de realizar una devolución de procesos de fiscalización.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="antecedenteProcesoFiscalizacionId">Identificador del proceso de fiscalización en el saco de SIPROS.</param>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="tipoDevolucionId">Identificador del tipo de devolución.</param>
        /// <param name="devolucionMotivoId">Identificador del motivo de la devolución.</param>
        /// <param name="descripcion">Descripción de la devolución.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <param name="documento">Objeto que contiene la información del documento de devolución.</param>
        /// <param name="fileBytes">Arreglo de bytes que contiene el archivo.</param>
        /// <returns></returns>
        RespuestaProceso DevolucionSancion(int procesoFiscalizacionId, int antecedenteProcesoFiscalizacionId, int preInstruccionDevolucionId, int tipoDevolucionId, int devolucionMotivoId, string descripcion, int usuarioId, Documento documento, byte[] fileBytes);

        /// <summary>
        /// Función que retorna los procesos de fiscalizacion derivados a sancion filtrados por el identificador instrumento sma
        /// </summary>
        /// <param name="instrumentoSmaId">Identificador del Instrumento Sma</param>
        /// <returns></returns>
        Task<List<DataTransferObject.Model.ProcesoFiscalizacionDerivado>> GetProcesoFiscalizacionDerivadoPorIntrumento(int instrumentoSmaId);

        /// <summary>
        /// Obtiene los encargados del proceso de fiscalización
        /// </summary>
        /// <param name="id">Identificador del proceso de fiscalización</param>
        /// <returns></returns>
        Task<DataTransferObject.Model.Participante> GetProcesoFiscalizacionParticipantes(int id);
    }
}