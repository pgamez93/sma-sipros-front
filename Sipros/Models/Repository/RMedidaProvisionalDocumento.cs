using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IMedidaProvisionalDocumento.
    /// </summary>
    public class RMedidaProvisionalDocumento : IMedidaProvisionalDocumento
    {
        #region Propiedades
        private MedidaProvisionalDocumentoDal medidaProvisionalDocumentoDal = new MedidaProvisionalDocumentoDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return medidaProvisionalDocumentoDal.Exists(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public MedidaProvisionalDocumentoDto GetById(int id)
        {
            try
            {
                return medidaProvisionalDocumentoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public MedidaProvisionalDocumentoDto Add(MedidaProvisionalDocumentoDto medidaProvisionalDocumentoDto)
        {
            try
            {
                return medidaProvisionalDocumentoDal.Add(medidaProvisionalDocumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public MedidaProvisionalDocumentoDto Update(MedidaProvisionalDocumentoDto medidaProvisionalDocumentoDto)
        {
            try
            {
                return medidaProvisionalDocumentoDal.Update(medidaProvisionalDocumentoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Int32 ObtenerProximoNumeroOrden(int id)
        {
            try
            {
                return medidaProvisionalDocumentoDal.ObtenerProximoNumeroOrden(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return Int32.MinValue;
            }
        }
        #endregion
    }
}