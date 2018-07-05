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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionHechoInstrumento.
    /// </summary>
    public class ModeloSancionHechoInstrumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHechoInstrumento.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionHechoInstrumento.Any(m => m.ModeloSancionHechoInstrumentoId == id && m.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <returns></returns>
        public Boolean Exists(int modeloSancionHechoId, int instrumentoSmaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionHechoInstrumento.Any(p => p.ModeloSancionHechoId == modeloSancionHechoId && p.InstrumentoSmaId == instrumentoSmaId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHechoInstrumento.</param>
        /// <returns></returns>
        public ModeloSancionHechoInstrumentoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionHechoInstrumento.SingleOrDefault(p => p.ModeloSancionHechoInstrumentoId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="modeloSancionHechoInstrumentoDto">Objeto ModeloSancionHechoInstrumentoDto.</param>
        /// <returns></returns>
        public ModeloSancionHechoInstrumentoDto Add(ModeloSancionHechoInstrumentoDto modeloSancionHechoInstrumentoDto)
        {
            try
            {
                var modeloSancionHechoInstrumento = modeloSancionHechoInstrumentoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionHechoInstrumento.Add(modeloSancionHechoInstrumento);
                    ctx.SaveChanges();
                }
                return modeloSancionHechoInstrumento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="modeloSancionHechoInstrumentoDto">Objeto ModeloSancionHechoInstrumentoDto.</param>
        /// <returns></returns>
        public ModeloSancionHechoInstrumentoDto Update(ModeloSancionHechoInstrumentoDto modeloSancionHechoInstrumentoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionHechoInstrumentoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionHechoInstrumentoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ModeloSancionHechoInstrumento.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="instrumentoSmaId">Listado de instrumentos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int modeloSancionHechoId, IEnumerable<int> instrumentoSmaId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.ModeloSancionHechoInstrumento.Where(r => r.ModeloSancionHechoId == modeloSancionHechoId && !instrumentoSmaId.Contains(r.InstrumentoSmaId) && r.EstadoRegistroId).ToList();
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
        /// Función que retorna un listado de instrumentos asociados a un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        public IList<ModeloSancionHechoInstrumentoDto> FetchAll(int modeloSancionHechoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionHechoInstrumento.Where(m => m.ModeloSancionHechoId == modeloSancionHechoId && m.EstadoRegistroId).ToList().ToDTOs();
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