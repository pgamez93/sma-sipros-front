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
    /// Clase que contiene las funciones de acceso a la tabla Notificacion.
    /// </summary>
    public class NotificacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla Notificacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla Notificacion.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.Notificacion.Any(f => f.NotificacionId == id);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla Notificacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla Notificacion.</param>
        /// <returns></returns>
        public NotificacionDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.Notificacion.SingleOrDefault(p => p.NotificacionId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla Notificacion.
        /// </summary>
        /// <param name="notificacionDto">Objeto NotificacionDto.</param>
        /// <returns></returns>
        public NotificacionDto Add(NotificacionDto notificacionDto)
        {
            try
            {
                var notificacion = notificacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.Notificacion.Add(notificacion);
                    ctx.SaveChanges();
                }
                return notificacion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla Notificacion.
        /// </summary>
        /// <param name="notificacionDto">Objeto NotificacionDto.</param>
        /// <returns></returns>
        public NotificacionDto Update(NotificacionDto notificacionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(notificacionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return notificacionDto;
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