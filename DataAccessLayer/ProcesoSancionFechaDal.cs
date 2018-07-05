using System;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionFecha.
    /// </summary>
    public class ProcesoSancionFechaDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro activo en la tabla ProcesoSancionFecha.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador de la tabla ProcesoSancionTipoFecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionFecha.Any(f => f.ProcesoSancionId == procesoSancionId && f.ProcesoSancionTipoFechaId == procesoSancionTipoFechaId && f.ProcesoSancionVersionId == procesoSancionVersionId && f.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una fecha correspondiente a un proceso sancionatorio y tipología determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador de la tabla ProcesoSancionTipoFecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        public ProcesoSancionFechaDto Get(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.ProcesoSancionFecha.SingleOrDefault(
                            f =>
                                f.ProcesoSancionId == procesoSancionId &&
                                f.ProcesoSancionTipoFechaId == procesoSancionTipoFechaId &&
                                f.ProcesoSancionVersionId == procesoSancionVersionId && f.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionFecha.
        /// </summary>
        /// <param name="procesoSancionFechaDto">Objeto ProcesoSancionFechaDto.</param>
        /// <returns></returns>
        public ProcesoSancionFechaDto Add(ProcesoSancionFechaDto procesoSancionFechaDto)
        {
            try
            {
                var procesoSancionFecha = procesoSancionFechaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionFecha.Add(procesoSancionFecha);
                    ctx.SaveChanges();
                }
                return procesoSancionFecha.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionFecha.
        /// </summary>
        /// <param name="procesoSancionFechaDto">Objeto ProcesoSancionFechaDto.</param>
        /// <returns></returns>
        public ProcesoSancionFechaDto Update(ProcesoSancionFechaDto procesoSancionFechaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionFechaDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionFechaDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que desactiva un registro asociada a un proceso sancionatorio y tipología de fecha determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador de la tabla ProcesoSancionTipoFecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId, int usuarioId)
        {
            try
            {
                if (Exists(procesoSancionId, procesoSancionTipoFechaId, procesoSancionVersionId)) // Si existe el registro.
                {
                    var procesoSancionFechaDto = Get(procesoSancionId, procesoSancionTipoFechaId, procesoSancionVersionId); // Se obtiene un registro de la tabla ProcesoSancionFecha.
                    procesoSancionFechaDto.EstadoRegistroId = false; // Se inhabilita el registro.
                    procesoSancionFechaDto.FechaRegistro = DateTime.Now; // Se registra la fecha y hora actual del sistema.
                    procesoSancionFechaDto.UsuarioId = usuarioId; // Se actualiza el identificador del usuario que realizó la acción.
                    Update(procesoSancionFechaDto); // Se actualiza un registro de la tabla ProcesoSancionFecha.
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
                    var listado = ctx.ProcesoSancionFecha.Where(f => f.ProcesoSancionId == procesoSancionId && f.EstadoRegistroId).ToList().ToDTOs();
                    if (listado.Count > 0) // Existen registros.
                    {
                        foreach (var procesoSancionFecha in listado) // Se recorre el listado.
                        {
                            procesoSancionFecha.EstadoRegistroId = false; // Se inhabilita el registro.
                            procesoSancionFecha.FechaRegistro = DateTime.Now; // Se registra la fecha y hora actual del sistema.
                            procesoSancionFecha.UsuarioId = usuarioId; // Se actualiza el identificador del usuario que realizó la acción.
                            Update(procesoSancionFecha); // Se actualiza un registro de la tabla ProcesoSancionFecha.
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

        /// <summary>
        /// Función que retorna una fecha correspondiente a un proceso sancionatorio y tipología determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador de la tabla ProcesoSancionTipoFecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        public DateTime? ObtenerFecha(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId)
        {
            try
            {
                if (Exists(procesoSancionId, procesoSancionTipoFechaId, procesoSancionVersionId))
                {
                    using (var ctx = new SiprosEntities())
                    {
                        return
                            ctx.ProcesoSancionFecha.Where(
                                f =>
                                    f.ProcesoSancionId == procesoSancionId &&
                                    f.ProcesoSancionTipoFechaId == procesoSancionTipoFechaId &&
                                    f.ProcesoSancionVersionId == procesoSancionVersionId && f.EstadoRegistroId)
                                .OrderByDescending(p => p.Fecha)
                                .Select(p => p.Fecha)
                                .FirstOrDefault();
                    }
                }
                else
                    return null;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        
        /// <summary>
        /// Función que retorna la fecha de la última formulación de cargos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public DateTime ObtenerFechaFormulacionCargos(int procesoSancionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionFecha.Where(f => f.ProcesoSancionId == procesoSancionId && f.ProcesoSancionTipoFechaId == 1).OrderByDescending(f => f.Fecha).Select(p => p.Fecha).SingleOrDefault();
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