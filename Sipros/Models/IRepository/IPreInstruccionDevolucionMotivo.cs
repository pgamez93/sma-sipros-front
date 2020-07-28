using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionDevolucionMotivo.
    /// </summary>
    interface IPreInstruccionDevolucionMotivo
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionDevolucionMotivo.
        /// </summary>
        /// <param name="preInstruccionDevolucionMotivoDto">Objeto PreInstruccionDevolucionMotivoDto.</param>
        /// <returns></returns>
        PreInstruccionDevolucionMotivoDto Add(PreInstruccionDevolucionMotivoDto preInstruccionDevolucionMotivoDto);
    }
}