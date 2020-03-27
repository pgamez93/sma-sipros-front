using System;
using System.Collections.Generic;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionAntecedente.
    /// </summary>
    interface IPreInstruccionAntecedente
    {
        /// <summary>
        /// Función que valida si un antecedente de cierto tipo se encuentra asociado a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionAntecedenteTipoId">Identificador de la tabla PreInstruccionAntecedenteTipo.</param>
        /// <param name="antecedenteId">Identificador de la tabla de origen.</param>
        /// <returns></returns>
        Boolean Exists(byte preInstruccionAntecedenteTipoId, int antecedenteId);

        /// <summary>
        /// Función que retorna un listado de identificadores de pre-instrucción asociados a un listado de procesos de fiscalización.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Listado de procesos de fiscalización.</param>
        /// <returns></returns>
        IEnumerable<Int32> GetPreInstruccionIdByProcesoFiscalizacionId(int[] procesoFiscalizacionId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="preInstruccionId"></param>
        /// <param name="preInstruccionAntecedenteTipoId"></param>
        /// <returns></returns>
        IEnumerable<Int32> ObtenerListadoAntecedenteId(int preInstruccionId, byte preInstruccionAntecedenteTipoId);
    }
}