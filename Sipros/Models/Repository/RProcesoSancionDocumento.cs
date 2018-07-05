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
    /// Clase que implementa los métodos de la interface IProcesoSancionDocumento.
    /// </summary>
    public class RProcesoSancionDocumento : IProcesoSancionDocumento
    {
        #region Propiedades
        private ProcesoSancionDocumentoDal procesoSancionDocumentoDal = new ProcesoSancionDocumentoDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return procesoSancionDocumentoDal.Exists(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean Exists(int procesoSancionId, int procesoSancionVersionId, byte procesoSancionTipoDocumentoId)
        {
            try
            {
                return procesoSancionDocumentoDal.Exists(procesoSancionId, procesoSancionVersionId, procesoSancionTipoDocumentoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionDocumentoDto GetById(int id)
        {
            try
            {
                return procesoSancionDocumentoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionDocumentoDto Get(int procesoSancionId, int procesoSancionVersionId, byte procesoSancionTipoDocumentoId)
        {
            try
            {
                return procesoSancionDocumentoDal.Get(procesoSancionId, procesoSancionVersionId, procesoSancionTipoDocumentoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionDocumentoDto Add(ProcesoSancionDocumentoDto procesoSancionDocumentoDto)
        {
            try
            {
                return procesoSancionDocumentoDal.Add(procesoSancionDocumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionDocumentoDto Update(ProcesoSancionDocumentoDto procesoSancionDocumentoDto)
        {
            try
            {
                return procesoSancionDocumentoDal.Update(procesoSancionDocumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ProcesoSancionDocumentoDto> FetchAll(int id)
        {
            try
            {
                return procesoSancionDocumentoDal.FetchAll(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Int32 ObtenerProximoOrden(int id)
        {
            try
            {
                return procesoSancionDocumentoDal.ObtenerProximoOrden(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Int16 ObtenerProximoNumeroMemoDsc()
        {
            try
            {
                return procesoSancionDocumentoDal.ObtenerProximoNumeroMemoDsc();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionDocumentoDto ObtenerDocumentoPublico(int id)
        {
            try
            {
                return procesoSancionDocumentoDal.ObtenerDocumentoPublico(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        
        public ProcesoSancionDocumentoDto ObtenerUltimoDocumentoConExclusión(int procesoSancionId, byte procesoSancionTipoDocumentoId)
        {
            try
            {
                return procesoSancionDocumentoDal.ObtenerUltimoDocumentoConExclusión(procesoSancionId, procesoSancionTipoDocumentoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void DesactivarDocumentoProgramaCumplimiento(int procesoSancionId, int usuarioId)
        {
            try
            {
                procesoSancionDocumentoDal.DesactivarDocumentoProgramaCumplimiento(procesoSancionId, usuarioId);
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