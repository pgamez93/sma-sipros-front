using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;
using System.Data.Entity;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionNotificacion.
    /// </summary>
    public class PreInstruccionNotificacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionNotificacion.
        /// </summary>
        /// <param name="preInstruccionNotificacionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public Boolean Exists(int preInstruccionNotificacionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionNotificacion.Any(p =>  p.PreInstruccionNotificacionId == preInstruccionNotificacionId && p.EstadoRegistro);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionNotificacion.
        /// </summary>
        /// <param name="preInstruccionFechaId">Identificador de la tabla PreInstruccionFecha.</param>
        /// <param name="preInstruccionEstadoId">Identificador de la tabla PreInstruccionEstado.</param>
        /// <returns></returns>
        public PreInstruccionNotificacionDto Get(int preInstruccionFechaId, int preInstruccionEstadoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionNotificacion.SingleOrDefault(p => p.PreInstruccionFechaId == preInstruccionFechaId && p.PreInstruccionEstadoId == preInstruccionEstadoId && p.EstadoRegistro).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionNotificacion.
        /// </summary>
        /// <param name="preInstruccionNotificacionDto">Objeto PreInstruccionNotificacionDto.</param>
        /// <returns></returns>
        public PreInstruccionNotificacionDto Add(PreInstruccionNotificacionDto preInstruccionNotificacionDto)
        {
            try
            {
                var preInstruccionNotificacion = preInstruccionNotificacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionNotificacion.Add(preInstruccionNotificacion);
                    ctx.SaveChanges();
                }
                return preInstruccionNotificacion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionNotificacion.
        /// </summary>
        /// <param name="preInstruccionNotificacionDto">Objeto PreInstruccionNotificacionDto.</param>
        /// <returns></returns>
        public PreInstruccionNotificacionDto Update(PreInstruccionNotificacionDto preInstruccionNotificacionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionNotificacionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionNotificacionDto;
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