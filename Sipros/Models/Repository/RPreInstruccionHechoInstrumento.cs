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
    /// Clase que implementa los métodos de la interface IPreInstruccionHechoInstrumento.
    /// </summary>
    public class RPreInstruccionHechoInstrumento : IPreInstruccionHechoInstrumento
    {
        #region Propiedades
        private PreInstruccionHechoInstrumentoDal preInstruccionHechoInstrumentoDal = new PreInstruccionHechoInstrumentoDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return preInstruccionHechoInstrumentoDal.Exists(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean Exists(int preInstruccionHechoId, int instrumentoSmaId)
        {
            try
            {
                return preInstruccionHechoInstrumentoDal.Exists(preInstruccionHechoId, instrumentoSmaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionHechoInstrumentoDto GetById(int id)
        {
            try
            {
                return preInstruccionHechoInstrumentoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionHechoInstrumentoDto Add(PreInstruccionHechoInstrumentoDto preInstruccionHechoInstrumentoDto)
        {
            try
            {
                return preInstruccionHechoInstrumentoDal.Add(preInstruccionHechoInstrumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionHechoInstrumentoDto Update(PreInstruccionHechoInstrumentoDto preInstruccionHechoInstrumentoDto)
        {
            try
            {
                return preInstruccionHechoInstrumentoDal.Update(preInstruccionHechoInstrumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int preInstruccionHechoId, IEnumerable<int> instrumentoSmaId, int usuarioId)
        {
            try
            {
                preInstruccionHechoInstrumentoDal.Delete(preInstruccionHechoId, instrumentoSmaId, usuarioId);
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