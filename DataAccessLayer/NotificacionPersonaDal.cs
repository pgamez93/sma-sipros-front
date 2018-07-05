using System;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla NotificacionPersona.
    /// </summary>
    public class NotificacionPersonaDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla NotificacionPersona.
        /// </summary>
        /// <param name="id">Identificador de la tabla NotificacionPersona.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.NotificacionPersona.Any(f => f.NotificacionPersonaId == id);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla NotificacionPersona.
        /// </summary>
        /// <param name="id">Identificador de la tabla NotificacionPersona.</param>
        /// <returns></returns>
        public NotificacionPersonaDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return NotificacionPersonaAssembler.ToDTO(ctx.NotificacionPersona.SingleOrDefault(p => p.NotificacionPersonaId == id));
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla NotificacionPersona.
        /// </summary>
        /// <param name="notificacionPersonaDto">Objeto NotificacionPersonaDto.</param>
        /// <returns></returns>
        public NotificacionPersonaDto Add(NotificacionPersonaDto notificacionPersonaDto)
        {
            try
            {
                var notificacionPersona = NotificacionPersonaAssembler.ToEntity(notificacionPersonaDto);
                using (var ctx = new SiprosEntities())
                {
                    ctx.NotificacionPersona.Add(notificacionPersona);
                    ctx.SaveChanges();
                }
                return NotificacionPersonaAssembler.ToDTO(notificacionPersona);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla NotificacionPersona.
        /// </summary>
        /// <param name="notificacionPersonaDto">Objeto NotificacionPersonaDto.</param>
        /// <returns></returns>
        public NotificacionPersonaDto Update(NotificacionPersonaDto notificacionPersonaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(NotificacionPersonaAssembler.ToEntity(notificacionPersonaDto)).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return notificacionPersonaDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de las notificaciones pendientes del usuario.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        public IList<SPS_NotificacionUsuario_ResultDto> ListarNotificacionPendiente(int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_NotificacionUsuario(usuarioId).ToList().ToDTOs();
                }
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