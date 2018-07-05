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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionHecho.
    /// </summary>
    public class ProcesoSancionHechoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionHecho.Any(p => p.ProcesoSancionHechoId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <returns></returns>
        public ProcesoSancionHechoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionHecho.SingleOrDefault(p => p.ProcesoSancionHechoId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="procesoSancionHechoDto">Objeto ProcesoSancionHechoDto.</param>
        /// <returns></returns>
        public ProcesoSancionHechoDto Add(ProcesoSancionHechoDto procesoSancionHechoDto)
        {
            try
            {
                var procesoSancionHecho = procesoSancionHechoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionHecho.Add(procesoSancionHecho);
                    ctx.SaveChanges();
                }
                return procesoSancionHecho.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="procesoSancionHechoDto">Objeto ProcesoSancionHechoDto.</param>
        /// <returns></returns>
        public ProcesoSancionHechoDto Update(ProcesoSancionHechoDto procesoSancionHechoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionHechoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionHechoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna los hechos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public IList<ProcesoSancionHechoDto> FetchAll(int procesoSancionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionHecho.Where(r => r.ProcesoSancionId == procesoSancionId && r.EstadoRegistroId).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int procesoSancionId, int usuarioId)
        {
            try
            {
                var listado = FetchAll(procesoSancionId); // Se obtiene un listado de registros activos.
                if (listado.Any()) // Existen registros.
                {
                    foreach (var item in listado) // Se recorre el listado.
                    {
                        item.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        item.EstadoRegistroId = false; // Se desactiva el registro.
                        item.UsuarioId = usuarioId; // Se asocia el identificador del usuario.
                        Update(item); // Se actualiza un registro de la tabla ProcesoSancionHecho.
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
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionHechoId">Listado de hechos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int procesoSancionId, IEnumerable<int> procesoSancionHechoId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.ProcesoSancionHecho.Where(r => r.ProcesoSancionId == procesoSancionId && !procesoSancionHechoId.Contains(r.ProcesoSancionHechoId) && r.EstadoRegistroId).ToList();
                    if (listado.Count > 0) // Existen registros.
                    {
                        foreach (var item in listado) // Se recorre el listado.
                        {
                            item.FechaRegistro = DateTime.Now;
                            item.EstadoRegistroId = false;
                            item.UsuarioId = usuarioId;
                            ctx.Entry(item).State = EntityState.Modified;
                            ctx.SaveChanges();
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