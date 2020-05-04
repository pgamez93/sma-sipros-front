using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionAntecedente.
    /// </summary>
    public interface IPreInstruccionAntecedente
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionAntecedente.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccionAntecedente.</param>
        /// <param name="preInstruccionAntecedenteTipoId">Identificador de la tabla PreInstruccionAntecedenteTipo.</param>
        /// <param name="antecedenteId">Identificador de la tabla de origen.</param>
        /// <returns></returns>
        Boolean Exists(int preInstruccionId, byte preInstruccionAntecedenteTipoId, int antecedenteId);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionAntecedente.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccionAntecedente.</param>
        /// <param name="preInstruccionAntecedenteTipoId">Identificador de la tabla PreInstruccionAntecedenteTipo.</param>
        /// <param name="antecedenteId">Identificador de la tabla de origen.</param>
        /// <returns></returns>
        PreInstruccionAntecedenteDto Get(int preInstruccionId, byte preInstruccionAntecedenteTipoId, int antecedenteId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionAntecedente.
        /// </summary>
        /// <param name="preInstruccionAntecedenteDto">Objeto PreInstruccionAntecedenteDto.</param>
        /// <returns></returns>
        PreInstruccionAntecedenteDto Add(PreInstruccionAntecedenteDto preInstruccionAntecedenteDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionAntecedente.
        /// </summary>
        /// <param name="preInstruccionAntecedenteDto">Objeto PreInstruccionAntecedenteDto.</param>
        /// <returns></returns>
        PreInstruccionAntecedenteDto Update(PreInstruccionAntecedenteDto preInstruccionAntecedenteDto);

        /// <summary>
        /// Función que retorna un listado de identificadores de pre-instrucción asociados a un listado de procesos de fiscalización.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Listado de procesos de fiscalización.</param>
        /// <returns></returns>
        IEnumerable<Int32> GetPreInstruccionIdByProcesoFiscalizacionId(int[] procesoFiscalizacionId);

        /// <summary>
        /// Función que retorna los identificadores de un tipo de antecedente parametrizado asociado a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionAntecedenteTipoId">Identificador de la tabla PreInstruccionAntecedenteTipo.</param>
        /// <returns></returns>
        IEnumerable<Int32> ObtenerListadoAntecedenteId(int preInstruccionId, byte preInstruccionAntecedenteTipoId);
    }
}