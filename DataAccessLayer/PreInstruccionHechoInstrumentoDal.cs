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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionHechoInstrumento.
    /// </summary>
    public class PreInstruccionHechoInstrumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionHechoInstrumento.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionHechoInstrumento.Any(p => p.PreInstruccionHechoInstrumentoId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="preInstruccionHechoId">Identificador de la tabla PreInstruccionHecho.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <returns></returns>
        public Boolean Exists(int preInstruccionHechoId, int instrumentoSmaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.PreInstruccionHechoInstrumento.Any(p => p.PreInstruccionHechoId == preInstruccionHechoId && p.InstrumentoSmaId == instrumentoSmaId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionHechoInstrumento.</param>
        /// <returns></returns>
        public PreInstruccionHechoInstrumentoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionHechoInstrumento.SingleOrDefault(p => p.PreInstruccionHechoInstrumentoId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="preInstruccionHechoInstrumentoDto">Objeto PreInstruccionHechoInstrumentoDto.</param>
        /// <returns></returns>
        public PreInstruccionHechoInstrumentoDto Add(PreInstruccionHechoInstrumentoDto preInstruccionHechoInstrumentoDto)
        {
            try
            {
                var preInstruccionHechoInstrumento = preInstruccionHechoInstrumentoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionHechoInstrumento.Add(preInstruccionHechoInstrumento);
                    ctx.SaveChanges();
                }
                return preInstruccionHechoInstrumento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="preInstruccionHechoInstrumentoDto">Objeto PreInstruccionHechoInstrumentoDto.</param>
        /// <returns></returns>
        public PreInstruccionHechoInstrumentoDto Update(PreInstruccionHechoInstrumentoDto preInstruccionHechoInstrumentoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionHechoInstrumentoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionHechoInstrumentoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="preInstruccionHechoId">Identificador de hecho.</param>
        /// <param name="instrumentoSmaId">Listado de instrumentos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int preInstruccionHechoId, IEnumerable<int> instrumentoSmaId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.PreInstruccionHechoInstrumento.Where(r => r.PreInstruccionHechoId == preInstruccionHechoId && !instrumentoSmaId.Contains(r.InstrumentoSmaId) && r.EstadoRegistroId).ToList();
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