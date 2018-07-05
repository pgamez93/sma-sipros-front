using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IModeloSancionFactorIncremento.
    /// </summary>
    public class RModeloSancionFactorIncremento : IModeloSancionFactorIncremento
    {
        #region Propiedades
        private ModeloSancionFactorIncrementoDal modeloSancionFactorIncrementoDal = new ModeloSancionFactorIncrementoDal();
        #endregion

        #region Métodos
        public Boolean ExistsByModeloSancionComponenteAfectacionId(int id)
        {
            try
            {
                return modeloSancionFactorIncrementoDal.ExistsByModeloSancionComponenteAfectacionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionFactorIncrementoDto GetByModeloSancionComponenteAfectacionId(int id)
        {
            try
            {
                return modeloSancionFactorIncrementoDal.GetByModeloSancionComponenteAfectacionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionFactorIncrementoDto Add(ModeloSancionFactorIncrementoDto modeloSancionFactorIncrementoDto)
        {
            try
            {
                return modeloSancionFactorIncrementoDal.Add(modeloSancionFactorIncrementoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionFactorIncrementoDto Update(ModeloSancionFactorIncrementoDto modeloSancionFactorIncrementoDto)
        {
            try
            {
                return modeloSancionFactorIncrementoDal.Update(modeloSancionFactorIncrementoDto);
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