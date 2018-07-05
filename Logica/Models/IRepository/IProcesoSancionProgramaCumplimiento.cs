using DataTransferObject.Dto;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionProgramaCumplimiento.
    /// </summary>
    interface IProcesoSancionProgramaCumplimiento
    {
        ///// <summary>
        ///// Función que retorna un registro de la tabla ProcesoSancionProgramaCumplimiento.
        ///// </summary>
        ///// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        ///// <returns></returns>
        ProcesoSancionProgramaCumplimientoDto GetByProcesoSancionId(int id);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionProgramaCumplimientoDto">Objeto ProcesoSancionProgramaCumplimientoDto.</param>
        /// <returns></returns>
        ProcesoSancionProgramaCumplimientoDto Update(ProcesoSancionProgramaCumplimientoDto procesoSancionProgramaCumplimientoDto);

        /// <summary>
        /// Función que permite obtener un proceso de fiscalización de tipo programa de cumplimiento.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        SPS_ProgramaCumplimientoByProcesoFiscalizacionId_ResultDto GetProgramaCumplimientoByProcesoFiscalizacionId(int procesoFiscalizacionId);
    }
}