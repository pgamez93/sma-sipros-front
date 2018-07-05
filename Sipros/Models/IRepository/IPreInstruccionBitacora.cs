using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionBitacora.
    /// </summary>
    interface IPreInstruccionBitacora
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionBitacora.
        /// </summary>
        /// <param name="preInstruccionBitacoraDto">Objeto PreInstruccionBitacoraDto.</param>
        /// <returns></returns>
        PreInstruccionBitacoraDto Add(PreInstruccionBitacoraDto preInstruccionBitacoraDto);
    }
}