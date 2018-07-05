using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProgramaCumplimientoHistorialPublico.
    /// </summary>
    interface IProgramaCumplimientoHistorialPublico
    {
        /// <summary>
        /// Método que permite agregar un registro en la tabla ProgramaCumplimientoHistorialPublico.
        /// </summary>
        /// <param name="programaCumplimientoHistorialPublicoDto">Objeto ProgramaCumplimientoHistorialPublicoDto.</param>
        void Add(ProgramaCumplimientoHistorialPublicoDto programaCumplimientoHistorialPublicoDto);
    }
}