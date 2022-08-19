using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;


namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionNotificacion.
    /// </summary>
    public class RPreInstruccionNotificacion : IPreInstruccionNotificacion
    {
        #region Propiedades
        private PreInstruccionNotificacionDal preInstruccionNotificacionDal = new PreInstruccionNotificacionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int preInstruccionNotificacionId)
        {
            try
            {
                return preInstruccionNotificacionDal.Exists(preInstruccionNotificacionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionNotificacionDto Add(PreInstruccionNotificacionDto preInstruccionNotificacionDto)
        {
            try
            {
                return preInstruccionNotificacionDal.Add(preInstruccionNotificacionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionNotificacionDto Update(PreInstruccionNotificacionDto preInstruccionNotificacionDto)
        {
            try
            {
                return preInstruccionNotificacionDal.Update(preInstruccionNotificacionDto);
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