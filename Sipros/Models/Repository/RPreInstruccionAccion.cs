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
    /// Clase que implementa los métodos de la interface IPreInstruccionAccion.
    /// </summary>
    public class RPreInstruccionAccion : IPreInstruccionAccion
    {
        #region Propiedades
        private PreInstruccionAccionDal preInstruccionAccionDal = new PreInstruccionAccionDal();
        #endregion

        #region Métodos
        public PreInstruccionAccionDto GetById(int id)
        {
            try
            {
                return preInstruccionAccionDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionAccionDto Get(int preInstruccionId, byte preInstruccionTipoAccionId)
        {
            try
            {
                return preInstruccionAccionDal.Get(preInstruccionId, preInstruccionTipoAccionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionAccionDto Add(PreInstruccionAccionDto preInstruccionAccionDto)
        {
            try
            {
                return preInstruccionAccionDal.Add(preInstruccionAccionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<PreInstruccionAccionDto> FetchAllArchivoProvisional(int preInstruccionId)
        {
            try
            {
                return preInstruccionAccionDal.FetchAllArchivoProvisional(preInstruccionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<PreInstruccionAccion> FetchAllCorreccionTemprana(int preInstruccionId)
        {
            try
            {
                return preInstruccionAccionDal.FetchAllCorreccionTemprana(preInstruccionId);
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