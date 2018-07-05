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
    /// Clase que implementa los métodos de la interface IModeloSancionHechoInstrumento.
    /// </summary>
    public class RModeloSancionHechoInstrumento : IModeloSancionHechoInstrumento
    {
        #region Propiedades
        private ModeloSancionHechoInstrumentoDal modeloSancionHechoInstrumentoDal = new ModeloSancionHechoInstrumentoDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return modeloSancionHechoInstrumentoDal.Exists(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean Exists(int modeloSancionHechoId, int instrumentoSmaId)
        {
            try
            {
                return modeloSancionHechoInstrumentoDal.Exists(modeloSancionHechoId, instrumentoSmaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionHechoInstrumentoDto GetById(int id)
        {
            try
            {
                return modeloSancionHechoInstrumentoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionHechoInstrumentoDto Add(ModeloSancionHechoInstrumentoDto modeloSancionHechoInstrumentoDto)
        {
            try
            {
                return modeloSancionHechoInstrumentoDal.Add(modeloSancionHechoInstrumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionHechoInstrumentoDto Update(ModeloSancionHechoInstrumentoDto modeloSancionHechoInstrumentoDto)
        {
            try
            {
                return modeloSancionHechoInstrumentoDal.Update(modeloSancionHechoInstrumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int modeloSancionHechoId, IEnumerable<int> instrumentoSmaId, int usuarioId)
        {
            try
            {
                modeloSancionHechoInstrumentoDal.Delete(modeloSancionHechoId, instrumentoSmaId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ModeloSancionHechoInstrumentoDto> FetchAll(int modeloSancionHechoId)
        {
            try
            {
                return modeloSancionHechoInstrumentoDal.FetchAll(modeloSancionHechoId);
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