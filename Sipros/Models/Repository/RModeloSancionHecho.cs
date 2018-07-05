using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IModeloSancionHecho.
    /// </summary>
    public class RModeloSancionHecho : IModeloSancionHecho
    {
        #region Propiedades
        private ModeloSancionHechoDal modeloSancionHechoDal = new ModeloSancionHechoDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return modeloSancionHechoDal.Exists(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionHechoDto GetById(int id)
        {
            try
            {
                return modeloSancionHechoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionHechoDto Add(ModeloSancionHechoDto modeloSancionHechoDto)
        {
            try
            {
                return modeloSancionHechoDal.Add(modeloSancionHechoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionHechoDto Update(ModeloSancionHechoDto modeloSancionHechoDto)
        {
            try
            {
                return modeloSancionHechoDal.Update(modeloSancionHechoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int modeloSancionId, IEnumerable<int> modeloSancionHechoId, int usuarioId)
        {
            try
            {
                modeloSancionHechoDal.Delete(modeloSancionId, modeloSancionHechoId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ModeloSancionHechoDto> FetchAll(int modeloSancionId)
        {
            try
            {
                return modeloSancionHechoDal.FetchAll(modeloSancionId);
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