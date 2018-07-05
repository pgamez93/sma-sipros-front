using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IModeloSancionComponenteAfectacion.
    /// </summary>
    public class RModeloSancionComponenteAfectacion : IModeloSancionComponenteAfectacion
    {
        #region Propiedades
        private ModeloSancionComponenteAfectacionDal modeloSancionComponenteAfectacionDal = new ModeloSancionComponenteAfectacionDal();
        #endregion

        #region Métodos
        public Boolean ExistsByModeloSancionHechoId(int id)
        {
            try
            {
                return modeloSancionComponenteAfectacionDal.ExistsByModeloSancionHechoId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionComponenteAfectacionDto GetByModeloSancionHechoId(int id)
        {
            try
            {
                return modeloSancionComponenteAfectacionDal.GetByModeloSancionHechoId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionComponenteAfectacionDto Add(ModeloSancionComponenteAfectacionDto modeloSancionComponenteAfectacionDto)
        {
            try
            {
                return modeloSancionComponenteAfectacionDal.Add(modeloSancionComponenteAfectacionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionComponenteAfectacionDto Update(ModeloSancionComponenteAfectacionDto modeloSancionComponenteAfectacionDto)
        {
            try
            {
                return modeloSancionComponenteAfectacionDal.Update(modeloSancionComponenteAfectacionDto);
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