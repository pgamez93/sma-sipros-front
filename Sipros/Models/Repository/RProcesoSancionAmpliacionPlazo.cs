using DataAccessLayer;
using DataTransferObject.Dto;
using LibreriaBaseSma.Base;
using Sipros.Models.IRepository;
using System;
using System.Diagnostics;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionAmpliacionPlazo.
    /// </summary>
    public class RProcesoSancionAmpliacionPlazo : IProcesoSancionAmpliacionPlazo
    {
        #region Propiedades
        private ProcesoSancionAmpliacionPlazoDal procesoSancionAmpliacionPlazoDal = new ProcesoSancionAmpliacionPlazoDal();
        #endregion

        #region Métodos
        public Boolean Exists(int procesoSancionId, int procesoSancionAmpliacionPlazoTipoId)
        {
            try
            {
                return procesoSancionAmpliacionPlazoDal.Exists(procesoSancionId, procesoSancionAmpliacionPlazoTipoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionAmpliacionPlazoDto Get(int procesoSancionId, int procesoSancionAmpliacionPlazoTipoId)
        {
            try
            {
                return procesoSancionAmpliacionPlazoDal.Get(procesoSancionId, procesoSancionAmpliacionPlazoTipoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionAmpliacionPlazoDto Add(ProcesoSancionAmpliacionPlazoDto procesoSancionAmpliacionPlazoDto)
        {
            try
            {
                return procesoSancionAmpliacionPlazoDal.Add(procesoSancionAmpliacionPlazoDto);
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