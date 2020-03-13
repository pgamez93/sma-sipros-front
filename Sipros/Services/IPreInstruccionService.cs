using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Services
{
    public interface IPreInstruccionService
    {
        /// <summary>
        /// Función que se encarga de actualizar el estado, fecha y flag de publicación en SNIFA de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionEstadoId">Identificador del estado de la pre-instrucción.</param>
        /// <param name="fechaUltimoEstado">Fecha del último estado.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <param name="procesoPublico">Indica si la pre-instrucción se publicará en SNIFA.</param>
        /// <returns></returns>
        Boolean ActualizarPreInstruccion(int preInstruccionId, byte preInstruccionEstadoId, DateTime fechaUltimoEstado, int usuarioId, bool procesoPublico = false);

        /// <summary>
        /// Función que se encarga de actualizar el estado, fecha y flag de publicación en SNIFA de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionDto">DTO de la entidad PreInstruccion.</param>
        /// <param name="preInstruccionEstadoId">Identificador del estado de la pre-instrucción.</param>
        /// <param name="fechaUltimoEstado">Fecha del último estado.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <param name="procesoPublico">Indica si la pre-instrucción se publicará en SNIFA.</param>
        /// <returns></returns>
        Boolean ActualizarPreInstruccion(PreInstruccionDto preInstruccionDto, byte preInstruccionEstadoId, DateTime fechaUltimoEstado, int usuarioId, bool procesoPublico = false);

        /// <summary>
        /// Función que se encarga de publicar documentos de pre-instrucción en SNIFA.
        /// </summary>
        /// <param name="preInstruccionDocumentoId">Listado de identificadores de documentos de pre-instrucción.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        Boolean PublicarDocumentosPreInstruccion(List<int> preInstruccionDocumentoId, int usuarioId);
    }
}