using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionPropuesta.
    /// </summary>
    public class RPreInstruccionPropuesta : IPreInstruccionPropuesta
    {
        #region Propiedades
        private PreInstruccionPropuestaDal preInstruccionPropuestaDal = new PreInstruccionPropuestaDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.Exists(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionPropuestaDto GetById(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionPropuestaDto Add(PreInstruccionPropuestaDto preInstruccionPropuestaDto)
        {
            try
            {
                return preInstruccionPropuestaDal.Add(preInstruccionPropuestaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionPropuestaDto Update(PreInstruccionPropuestaDto preInstruccionPropuestaDto)
        {
            try
            {
                return preInstruccionPropuestaDal.Update(preInstruccionPropuestaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<Propuesta> FetchAllByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.FetchAllByPreInstruccionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionPropuestaDto ObtenerUltimaPropuestaGenerada(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerUltimaPropuestaGenerada(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionPropuestaDto ObtenerUltimaPropuestaAprobada(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerUltimaPropuestaAprobada(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean ExistePropuestaSinRespuesta(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.ExistePropuestaSinRespuesta(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public IList<PreInstruccionPropuestaDto> ObtenerPropuestasSinRespuesta(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasSinRespuesta(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<VWS_ListadoPropuestaDto> ObtenerPropuestasPendientes()
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasPendientes();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<SPS_ListadoPropuestaAgrupacionPreInstruccion_ResultDto> ObtenerPropuestasAgrupacionPendientes()
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasAgrupacionPendientes();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<VWS_ListadoPropuestaDto> ObtenerPropuestasRespondidas(int año)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasRespondidas(año);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<SPS_ListadoPropuestaAgrupacionPreInstruccion_ResultDto> ObtenerPropuestasAgrupacionRespondidas(int año)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasAgrupacionRespondidas(año);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Int32> ObtenerPreInstruccionPropuestaId(int usuarioId, IEnumerable<int> listadoPropuestaId)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPreInstruccionPropuestaId(usuarioId, listadoPropuestaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IEnumerable<Int32> ObtenerPreInstruccionId(int usuarioId, IEnumerable<int> listadoPropuestaId)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPreInstruccionId(usuarioId, listadoPropuestaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public Propuesta Resumen(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.Resumen(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }
        #endregion
    }
}