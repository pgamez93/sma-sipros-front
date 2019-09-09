using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using System.Data.Entity;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionNotificacion.
    /// </summary>
    public class ProcesoSancionNotificacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionNotificacion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionEstadoId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionId, int procesoSancionEstadoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionNotificacion.Any(p => p.ProcesoSancionId == procesoSancionId && p.ProcesoSancionEstadoId == procesoSancionEstadoId && p.EstadoRegistro);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionNotificacion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionEstadoId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public ProcesoSancionNotificacionDto Get(int procesoSancionId, int procesoSancionEstadoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionNotificacion.SingleOrDefault(p => p.ProcesoSancionId == procesoSancionId && p.ProcesoSancionEstadoId == procesoSancionEstadoId && p.EstadoRegistro).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionNotificacion.
        /// </summary>
        /// <param name="procesoSancionNotificacionDto">Objeto ProcesoSancionNotificacionDto.</param>
        /// <returns></returns>
        public ProcesoSancionNotificacionDto Add(ProcesoSancionNotificacionDto procesoSancionNotificacionDto)
        {
            try
            {
                var procesoSancionNotificacion = procesoSancionNotificacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionNotificacion.Add(procesoSancionNotificacion);
                    ctx.SaveChanges();
                }
                return procesoSancionNotificacion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionNotificacion.
        /// </summary>
        /// <param name="procesoSancionNotificacionDto">Objeto ProcesoSancionNotificacionDto.</param>
        /// <returns></returns>
        public ProcesoSancionNotificacionDto Update(ProcesoSancionNotificacionDto procesoSancionNotificacionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionNotificacionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionNotificacionDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que desactiva todos los registros activos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int procesoSancionId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.ProcesoSancionNotificacion.Where(f => f.ProcesoSancionId == procesoSancionId && f.EstadoRegistro).ToList().ToDTOs();
                    if (listado.Any())
                    {
                        foreach (var procesoSancionFecha in listado)
                        {
                            procesoSancionFecha.EstadoRegistro = false;
                            procesoSancionFecha.UsuarioId = usuarioId;
                            Update(procesoSancionFecha);
                        }
                    }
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