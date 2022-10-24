using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using LibreriaBaseSma.Base;
using System.Diagnostics;

namespace Sipros.Models.Repository
{

    public class RPreInstruccionNotificacionTipo : IPreInstruccionNotificacionTipo
    {
        #region Propiedades
        private PreInstruccionNotificacionTipoDal objDal = new PreInstruccionNotificacionTipoDal();
        #endregion

        #region Métodos

        public PreInstruccionNotificacionTipoDto GetById(int id)
        {
            try
            {
                return objDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<PreInstruccionNotificacionTipoDto> GetAll()
        {
            try
            {
                return objDal.GetAll();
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