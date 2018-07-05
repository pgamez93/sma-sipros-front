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
    /// Clase que implementa los métodos de la interface INotificacionPersona.
    /// </summary>
    public class RNotificacionPersona : INotificacionPersona
    {
        #region Propiedades
        private NotificacionPersonaDal notificacionPersonaDal = new NotificacionPersonaDal();
        #endregion

        #region Métodos
        public NotificacionPersonaDto GetById(int id)
        {
            try
            {
                return notificacionPersonaDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public NotificacionPersonaDto Add(NotificacionPersonaDto notificacionPersonaDto)
        {
            try
            {
                return notificacionPersonaDal.Add(notificacionPersonaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public NotificacionPersonaDto Update(NotificacionPersonaDto notificacionPersonaDto)
        {
            try
            {
                return notificacionPersonaDal.Update(notificacionPersonaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<SPS_NotificacionUsuario_ResultDto> ListarNotificacionPendiente(int usuarioId)
        {
            try
            {
                return notificacionPersonaDal.ListarNotificacionPendiente(usuarioId);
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