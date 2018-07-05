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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionHechoInstrumento.
    /// </summary>
    public class ProcesoSancionHechoInstrumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHechoInstrumento.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionHechoInstrumento.Any(p => p.ProcesoSancionHechoInstrumentoId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionHechoId, int instrumentoSmaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.ProcesoSancionHechoInstrumento.Any(p => p.ProcesoSancionHechoId == procesoSancionHechoId && p.InstrumentoSmaId == instrumentoSmaId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHechoInstrumento.</param>
        /// <returns></returns>
        public ProcesoSancionHechoInstrumentoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionHechoInstrumento.SingleOrDefault(p => p.ProcesoSancionHechoInstrumentoId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="procesoSancionHechoInstrumentoDto">Objeto ProcesoSancionHechoInstrumentoDto.</param>
        /// <returns></returns>
        public ProcesoSancionHechoInstrumentoDto Add(ProcesoSancionHechoInstrumentoDto procesoSancionHechoInstrumentoDto)
        {
            try
            {
                var procesoSancionHechoInstrumento = procesoSancionHechoInstrumentoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionHechoInstrumento.Add(procesoSancionHechoInstrumento);
                    ctx.SaveChanges();
                }
                return procesoSancionHechoInstrumento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="procesoSancionHechoInstrumentoDto">Objeto ProcesoSancionHechoInstrumentoDto.</param>
        /// <returns></returns>
        public ProcesoSancionHechoInstrumentoDto Update(ProcesoSancionHechoInstrumentoDto procesoSancionHechoInstrumentoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionHechoInstrumentoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionHechoInstrumentoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHechoInstrumento.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de hecho.</param>
        /// <param name="instrumentoSmaId">Listado de instrumentos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int procesoSancionHechoId, IEnumerable<int> instrumentoSmaId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.ProcesoSancionHechoInstrumento.Where(r => r.ProcesoSancionHechoId == procesoSancionHechoId && !instrumentoSmaId.Contains(r.InstrumentoSmaId) && r.EstadoRegistroId).ToList();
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

        /// <summary>
        /// Función que retorna un listado de instrumentos asociados a un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public IList<ProcesoSancionHechoInstrumentoDto> FetchAll(int procesoSancionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from ps in ctx.ProcesoSancion
                        join psh in ctx.ProcesoSancionHecho on ps.ProcesoSancionId equals psh.ProcesoSancionId
                        join pshi in ctx.ProcesoSancionHechoInstrumento on psh.ProcesoSancionHechoId equals pshi.ProcesoSancionHechoId
                            where ps.EstadoRegistroId && psh.EstadoRegistroId && pshi.EstadoRegistroId && ps.ProcesoSancionId == procesoSancionId
                        select pshi).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de instrumentos asociados a un hecho determinado.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <returns></returns>
        public IList<ProcesoSancionHechoInstrumentoDto> FetchAllByProcesoSancionHechoId(int procesoSancionHechoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionHechoInstrumento.Where(p => p.ProcesoSancionHechoId == procesoSancionHechoId && p.EstadoRegistroId).ToList().ToDTOs();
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