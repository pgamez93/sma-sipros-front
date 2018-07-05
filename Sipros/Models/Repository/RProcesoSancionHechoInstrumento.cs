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
    /// Clase que implementa los métodos de la interface IProcesoSancionHechoInstrumento.
    /// </summary>
    public class RProcesoSancionHechoInstrumento : IProcesoSancionHechoInstrumento
    {
        #region Propiedades
        private ProcesoSancionHechoInstrumentoDal procesoSancionHechoInstrumentoDal = new ProcesoSancionHechoInstrumentoDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return procesoSancionHechoInstrumentoDal.Exists(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean Exists(int procesoSancionHechoId, int instrumentoSmaId)
        {
            try
            {
                return procesoSancionHechoInstrumentoDal.Exists(procesoSancionHechoId, instrumentoSmaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionHechoInstrumentoDto GetById(int id)
        {
            try
            {
                return procesoSancionHechoInstrumentoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionHechoInstrumentoDto Add(ProcesoSancionHechoInstrumentoDto procesoSancionHechoInstrumentoDto)
        {
            try
            {
                return procesoSancionHechoInstrumentoDal.Add(procesoSancionHechoInstrumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionHechoInstrumentoDto Update(ProcesoSancionHechoInstrumentoDto procesoSancionHechoInstrumentoDto)
        {
            try
            {
                return procesoSancionHechoInstrumentoDal.Update(procesoSancionHechoInstrumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int procesoSancionHechoId, IEnumerable<int> instrumentoSmaId, int usuarioId)
        {
            try
            {
                procesoSancionHechoInstrumentoDal.Delete(procesoSancionHechoId, instrumentoSmaId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ProcesoSancionHechoInstrumentoDto> FetchAll(int procesoSancionId)
        {
            try
            {
                return procesoSancionHechoInstrumentoDal.FetchAll(procesoSancionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ProcesoSancionHechoInstrumentoDto> FetchAllByProcesoSancionHechoId(int procesoSancionHechoId)
        {
            try
            {
                return procesoSancionHechoInstrumentoDal.FetchAllByProcesoSancionHechoId(procesoSancionHechoId);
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