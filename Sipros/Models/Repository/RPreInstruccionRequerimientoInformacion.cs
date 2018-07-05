using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using Sipros.Models.Enum;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionRequerimientoInformacion.
    /// </summary>
    public class RPreInstruccionRequerimientoInformacion : IPreInstruccionRequerimientoInformacion
    {
        #region Propiedades
        private PreInstruccionRequerimientoInformacionDal preInstruccionRequerimientoInformacionDal = new PreInstruccionRequerimientoInformacionDal();
        #endregion

        #region Métodos
        public PreInstruccionRequerimientoInformacionDto GetById(int id)
        {
            try
            {
                return preInstruccionRequerimientoInformacionDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionRequerimientoInformacionDto Add(PreInstruccionRequerimientoInformacionDto preInstruccionRequerimientoInformacionDto)
        {
            try
            {
                return preInstruccionRequerimientoInformacionDal.Add(preInstruccionRequerimientoInformacionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<RequerimientoInformacion> FetchAll(int preInstruccionId)
        {
            try
            {
                return preInstruccionRequerimientoInformacionDal.FetchAll(preInstruccionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public Byte? ObtenerUltimoRequerimientoDestinatarioId(int preInstruccionId)
        {
            try
            {
                return preInstruccionRequerimientoInformacionDal.ObtenerUltimoRequerimientoDestinatarioId(preInstruccionId, (byte)EnumRequerimientoInformacionTipo.Solicitud);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}