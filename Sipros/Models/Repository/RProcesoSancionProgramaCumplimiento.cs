using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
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
        public Boolean ExistsByProcesoSancionId(int id)
        {
            try
            {
                return procesoSancionProgramaCumplimientoDal.ExistsByProcesoSancionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionProgramaCumplimientoDto GetByProcesoSancionId(int id)
        {
            try
            {
                return procesoSancionProgramaCumplimientoDal.GetByProcesoSancionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionProgramaCumplimientoDto Add(ProcesoSancionProgramaCumplimientoDto procesoSancionProgramaCumplimientoDto)
        {
            try
            {
                return procesoSancionProgramaCumplimientoDal.Add(procesoSancionProgramaCumplimientoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionProgramaCumplimientoDto Update(ProcesoSancionProgramaCumplimientoDto procesoSancionProgramaCumplimientoDto)
        {
            try
            {
                return procesoSancionProgramaCumplimientoDal.Update(procesoSancionProgramaCumplimientoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        #endregion
    }
}