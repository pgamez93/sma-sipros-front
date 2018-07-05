using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionVersion.
    /// </summary>
    public class RProcesoSancionVersion : IProcesoSancionVersion
    {
        #region Propiedades
        private ProcesoSancionVersionDal procesoSancionVersionDal = new ProcesoSancionVersionDal();
        #endregion

        #region Métodos
        public ProcesoSancionVersionDto GetByProcesoSancionId(int id)
        {
            try
            {
                return procesoSancionVersionDal.GetByProcesoSancionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionVersionDto Add(ProcesoSancionVersionDto procesoSancionVersionDto)
        {
            try
            {
                return procesoSancionVersionDal.Add(procesoSancionVersionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionVersionDto Update(ProcesoSancionVersionDto procesoSancionVersionDto)
        {
            try
            {
                return procesoSancionVersionDal.Update(procesoSancionVersionDto);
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