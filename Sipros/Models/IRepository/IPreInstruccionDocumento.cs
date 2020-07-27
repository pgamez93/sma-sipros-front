using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionDocumento.
    /// </summary>
    public interface IPreInstruccionDocumento
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionDocumento.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionDocumento.</param>
        /// <returns></returns>
        PreInstruccionDocumentoDto GetById(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccion.</param>
        /// <param name="preInstruccionTipoDocumentoId">Identificador de la tabla PreInstruccionTipoDocumento.</param>
        /// <returns></returns>
        PreInstruccionDocumentoDto Get(int preInstruccionId, byte preInstruccionTipoDocumentoId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionDocumentoDto">Objeto PreInstruccionDocumentoDto.</param>
        /// <returns></returns>
        PreInstruccionDocumentoDto Add(PreInstruccionDocumentoDto preInstruccionDocumentoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionDocumentoDto">Objeto PreInstruccionDocumentoDto.</param>
        /// <returns></returns>
        PreInstruccionDocumentoDto Update(PreInstruccionDocumentoDto preInstruccionDocumentoDto);

        /// <summary>
        /// Función que retorna un listado de registros activos de la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionDocumento.</param>
        /// <returns></returns>
        IList<PreInstruccionDocumentoDto> FetchAll(int id);

        /// <summary>
        /// Función que permite obtener el orden del próximo documento de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        Int32 ObtenerProximoOrden(int id);

        /// <summary>
        /// Función que retorna el último número de un tipo de documento determinado.
        /// </summary>
        /// <param name="añoActual">Año del documento.</param>
        /// <param name="tipoDocumentoId">Identificador del tipo de documento.</param>
        /// <returns></returns>
        Int32 ObtenerProximoNumeroDocumento(int añoActual, byte tipoDocumentoId);

        /// <summary>
        /// Función que retorna un registro de un documento que se encuentra publicado en snifa.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        PreInstruccionDocumentoDto ObtenerDocumentoPublico(int id);

        /// <summary>
        /// Función que retorna el último documento de una pre-instrucción determinada
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        PreInstruccionDocumentoDto ObtenerUltimoDocumento(int id);
    }
}