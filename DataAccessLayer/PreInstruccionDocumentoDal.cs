using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using System.Data.Entity;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionDocumento.
    /// </summary>
    public class PreInstruccionDocumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionDocumento.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionDocumento.Any(p => p.PreInstruccionDocumentoId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionDocumento.</param>
        /// <returns></returns>
        public PreInstruccionDocumentoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionDocumento.SingleOrDefault(p => p.PreInstruccionDocumentoId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccion.</param>
        /// <param name="preInstruccionTipoDocumentoId">Identificador de la tabla PreInstruccionTipoDocumento.</param>
        /// <returns></returns>
        public PreInstruccionDocumentoDto Get(int preInstruccionId, byte preInstruccionTipoDocumentoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionDocumento.FirstOrDefault(p => p.PreInstruccionId == preInstruccionId && p.PreInstruccionTipoDocumentoId == preInstruccionTipoDocumentoId && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionDocumentoDto">Objeto PreInstruccionDocumentoDto.</param>
        /// <returns></returns>
        public PreInstruccionDocumentoDto Add(PreInstruccionDocumentoDto preInstruccionDocumentoDto)
        {
            try
            {
                var preInstruccionDocumento = preInstruccionDocumentoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionDocumento.Add(preInstruccionDocumento);
                    ctx.SaveChanges();
                }
                return preInstruccionDocumento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionDocumentoDto">Objeto PreInstruccionDocumentoDto.</param>
        /// <returns></returns>
        public PreInstruccionDocumentoDto Update(PreInstruccionDocumentoDto preInstruccionDocumentoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionDocumentoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionDocumentoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de registros activos de la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionDocumento.</param>
        /// <returns></returns>
        public IList<PreInstruccionDocumentoDto> FetchAll(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.PreInstruccionDocumento.Where(e => e.PreInstruccionId == id && e.EstadoRegistroId)
                            .OrderBy(e => e.Orden)
                            .ToList()
                            .ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite obtener el orden del próximo documento de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public Int32 ObtenerProximoOrden(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    int cantidad = ctx.PreInstruccionDocumento.Count(p => p.PreInstruccionId == id && p.EstadoRegistroId);
                    return (cantidad == 0) ? 1 : cantidad + 1;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el último número de un tipo de documento determinado.
        /// </summary>
        /// <param name="añoActual">Año del documento.</param>
        /// <param name="tipoDocumentoId">Identificador del tipo de documento.</param>
        /// <returns></returns>
        public Int32 ObtenerProximoNumeroDocumento(int añoActual, byte tipoDocumentoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    int? ultimoMemo = ctx.PreInstruccionDocumento.Where(p => p.PreInstruccionTipoDocumentoId == tipoDocumentoId && p.FechaDocumento.Year == añoActual && p.Numero != null && p.EstadoRegistroId).OrderByDescending(p => p.Numero).Select(p => p.Numero).FirstOrDefault();
                    return ((ultimoMemo == null) ? (short)1 : Convert.ToInt16(ultimoMemo + 1));
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de un documento que se encuentra publicado en snifa.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public PreInstruccionDocumentoDto ObtenerDocumentoPublico(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionDocumento.SingleOrDefault(d => d.PreInstruccionDocumentoId == id && d.ProcesoPublico && !d.Reservado && d.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el último documento de una pre-instrucción determinada
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public PreInstruccionDocumentoDto ObtenerUltimoDocumento(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionDocumento
                        .Where(p => p.PreInstruccionId == id && p.EstadoRegistroId)
                        .OrderByDescending(p => p.PreInstruccionDocumentoId)
                        .FirstOrDefault().ToDTO();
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