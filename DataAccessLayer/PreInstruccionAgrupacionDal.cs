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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionAgrupacion.
    /// </summary>
    public class PreInstruccionAgrupacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAgrupacion.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionAgrupacion.Any(f => f.PreInstruccionAgrupacionId == id);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public Boolean ExistsByPreInstruccionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from rel in ctx.RelPreInstruccionAgrupacion
                            join p in ctx.PreInstruccion on rel.PreInstruccionId equals p.PreInstruccionId
                            join pa in ctx.PreInstruccionAgrupacion on rel.PreInstruccionAgrupacionId equals
                                pa.PreInstruccionAgrupacionId
                            where
                                p.EstadoRegistroId && rel.EstadoRegistroId && pa.EstadoRegistroId &&
                                p.PreInstruccionId == id
                            select pa).Any();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAgrupacion.</param>
        /// <returns></returns>
        public PreInstruccionAgrupacionDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionAgrupacion.SingleOrDefault(r => r.PreInstruccionAgrupacionId == id && r.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public PreInstruccionAgrupacionDto GetByPreInstruccionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from rel in ctx.RelPreInstruccionAgrupacion
                            join pa in ctx.PreInstruccionAgrupacion on rel.PreInstruccionAgrupacionId equals
                                pa.PreInstruccionAgrupacionId
                            where rel.EstadoRegistroId && pa.EstadoRegistroId && rel.PreInstruccionId == id
                            select pa).SingleOrDefault().ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="preInstruccionAgrupacionDto">Objeto PreInstruccionAgrupacionDto.</param>
        /// <returns></returns>
        public PreInstruccionAgrupacionDto Add(PreInstruccionAgrupacionDto preInstruccionAgrupacionDto)
        {
            try
            {
                var preInstruccionAgrupacion = preInstruccionAgrupacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionAgrupacion.Add(preInstruccionAgrupacion);
                    ctx.SaveChanges();
                }
                return preInstruccionAgrupacion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="preInstruccionAgrupacionDto">Objeto PreInstruccionAgrupacionDto.</param>
        /// <returns></returns>
        public PreInstruccionAgrupacionDto Update(PreInstruccionAgrupacionDto preInstruccionAgrupacionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionAgrupacionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionAgrupacionDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de pre-instrucciones asociadas a una agrupación determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAgrupacion.</param>
        /// <returns></returns>
        public IList<PreInstruccionDto> FetchAllById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from rel in ctx.RelPreInstruccionAgrupacion
                            join p in ctx.PreInstruccion on rel.PreInstruccionId equals p.PreInstruccionId
                            join pa in ctx.PreInstruccionAgrupacion on rel.PreInstruccionAgrupacionId equals
                                pa.PreInstruccionAgrupacionId
                            where
                                p.EstadoRegistroId && rel.EstadoRegistroId && pa.EstadoRegistroId &&
                                rel.PreInstruccionAgrupacionId == id
                            select p).ToList().ToDTOs();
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