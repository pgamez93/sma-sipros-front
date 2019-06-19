using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionFecha.
    /// </summary>
    public class RProcesoSancionFecha : IProcesoSancionFecha
    {
        #region Propiedades
        private ProcesoSancionFechaDal procesoSancionFechaDal = new ProcesoSancionFechaDal();
        #endregion

        #region Métodos
        public Boolean Exists(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId)
        {
            try
            {
                return procesoSancionFechaDal.Exists(procesoSancionId, procesoSancionTipoFechaId, procesoSancionVersionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionFechaDto Get(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId)
        {
            try
            {
                return procesoSancionFechaDal.Get(procesoSancionId, procesoSancionTipoFechaId, procesoSancionVersionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionFechaDto Add(ProcesoSancionFechaDto procesoSancionFechaDto)
        {
            try
            {
                return procesoSancionFechaDal.Add(procesoSancionFechaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId, int usuarioId)
        {
            try
            {
                procesoSancionFechaDal.Delete(procesoSancionId, procesoSancionTipoFechaId, procesoSancionVersionId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int procesoSancionId, int usuarioId)
        {
            try
            {
                procesoSancionFechaDal.Delete(procesoSancionId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public DateTime? ObtenerFecha(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId)
        {
            try
            {
                return procesoSancionFechaDal.ObtenerFecha(procesoSancionId, procesoSancionTipoFechaId, procesoSancionVersionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public DateTime ObtenerFechaFormulacionCargos(int procesoSancionId)
        {
            try
            {
                return procesoSancionFechaDal.ObtenerFechaFormulacionCargos(procesoSancionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionFechaDto Update(ProcesoSancionFechaDto procesoSancionFechaDto)
        {
            try
            {
                return procesoSancionFechaDal.Update(procesoSancionFechaDto);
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