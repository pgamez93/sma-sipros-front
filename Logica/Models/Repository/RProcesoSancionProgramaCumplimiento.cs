using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    ///  Clase que implementa los métodos de la interface IProcesoSancionProgramaCumplimiento.
    /// </summary>
    public class RProcesoSancionProgramaCumplimiento : IProcesoSancionProgramaCumplimiento
    {
        #region Propiedades
        private ProcesoSancionProgramaCumplimientoDal procesoSancionProgramaCumplimientoDal = new ProcesoSancionProgramaCumplimientoDal();
        #endregion

        #region Métodos
        public ProcesoSancionProgramaCumplimientoDto GetByProcesoSancionId(int id)
        {
            try
            {
                return procesoSancionProgramaCumplimientoDal.GetByProcesoSancionId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionProgramaCumplimientoDto Update(ProcesoSancionProgramaCumplimientoDto procesoSancionProgramaCumplimientoDto)
        {
            try
            {
                return procesoSancionProgramaCumplimientoDal.Update(procesoSancionProgramaCumplimientoDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public SPS_ProgramaCumplimientoByProcesoFiscalizacionId_ResultDto GetProgramaCumplimientoByProcesoFiscalizacionId(int procesoFiscalizacionId)
        {
            try
            {
                return procesoSancionProgramaCumplimientoDal.GetProgramaCumplimientoByProcesoFiscalizacionId(procesoFiscalizacionId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}