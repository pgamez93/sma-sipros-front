using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IModeloSancionFactorDisminucion.
    /// </summary>
    public class RModeloSancionFactorDisminucion : IModeloSancionFactorDisminucion
    {
        #region Propiedades
        private ModeloSancionFactorDisminucionDal modeloSancionFactorDisminucionDal = new ModeloSancionFactorDisminucionDal();
        #endregion

        #region Métodos
        public Boolean ExistsByModeloSancionComponenteAfectacionId(int id)
        {
            try
            {
                return modeloSancionFactorDisminucionDal.ExistsByModeloSancionComponenteAfectacionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionFactorDisminucionDto GetByModeloSancionComponenteAfectacionId(int id)
        {
            try
            {
                return modeloSancionFactorDisminucionDal.GetByModeloSancionComponenteAfectacionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionFactorDisminucionDto Add(ModeloSancionFactorDisminucionDto modeloSancionFactorDisminucionDto)
        {
            try
            {
                return modeloSancionFactorDisminucionDal.Add(modeloSancionFactorDisminucionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionFactorDisminucionDto Update(ModeloSancionFactorDisminucionDto modeloSancionFactorDisminucionDto)
        {
            try
            {
                return modeloSancionFactorDisminucionDal.Update(modeloSancionFactorDisminucionDto);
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