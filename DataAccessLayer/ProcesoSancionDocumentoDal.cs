using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using System.Data.Entity;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionDocumento.
    /// </summary>
    public class ProcesoSancionDocumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionDocumento.</param>
        /// <returns></returns>
        public async Task<Boolean> Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return await ctx.ProcesoSancionDocumento.AnyAsync(d => d.ProcesoSancionDocumentoId == id && d.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador de la tabla ProcesoSancionTipoDocumento.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionId, int procesoSancionVersionId, byte procesoSancionTipoDocumentoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionDocumento.Any(d => d.ProcesoSancionId == procesoSancionId && d.ProcesoSancionVersionId == procesoSancionVersionId && d.ProcesoSancionTipoDocumentoId == procesoSancionTipoDocumentoId && d.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionDocumento.</param>
        /// <returns></returns>
        public async Task<ProcesoSancionDocumentoDto> GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var procesoSancionDocumento = await ctx.ProcesoSancionDocumento.SingleOrDefaultAsync(d => d.ProcesoSancionDocumentoId == id && d.EstadoRegistroId);
                    return procesoSancionDocumento.ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador de la tabla ProcesoSancionTipoDocumento.</param>
        /// <returns></returns>
        public ProcesoSancionDocumentoDto Get(int procesoSancionId, int procesoSancionVersionId, byte procesoSancionTipoDocumentoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionDocumento.SingleOrDefault(d => d.ProcesoSancionId == procesoSancionId && d.ProcesoSancionVersionId == procesoSancionVersionId && d.ProcesoSancionTipoDocumentoId == procesoSancionTipoDocumentoId && d.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionDocumentoDto">Objeto ProcesoSancionDocumentoDto.</param>
        /// <returns></returns>
        public ProcesoSancionDocumentoDto Add(ProcesoSancionDocumentoDto procesoSancionDocumentoDto)
        {
            try
            {
                var procesoSancionDocumento = procesoSancionDocumentoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionDocumento.Add(procesoSancionDocumento);
                    ctx.SaveChanges();
                }
                return procesoSancionDocumento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionDocumentoDto">Objeto ProcesoSancionDocumentoDto.</param>
        /// <returns></returns>
        public ProcesoSancionDocumentoDto Update(ProcesoSancionDocumentoDto procesoSancionDocumentoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionDocumentoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionDocumentoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        
        /// <summary>
        /// Función que retorna un listado de registros activos de la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public IList<ProcesoSancionDocumentoDto> FetchAll(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionDocumento.Where(d => d.ProcesoSancionId == id && d.EstadoRegistroId).OrderBy(d => d.Orden).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite obtener el orden del próximo documento de una procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public Int32 ObtenerProximoOrden(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    int cantidad = ctx.ProcesoSancionDocumento.Count(p => p.ProcesoSancionId == id && p.EstadoRegistroId);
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
        /// Función que retorna el último último memo generado por DSC.
        /// </summary>
        public Int16 ObtenerProximoNumeroMemoDsc()
        {
            try
            {
                int añoActual = DateTime.Today.Year; // Se obtiene el año actual.
                using (var ctx = new SiprosEntities())
                {
                    short? ultimoMemo = ctx.ProcesoSancionDocumento.Where(p => p.ProcesoSancionTipoDocumentoId == 44 && p.FechaDocumento.Year == añoActual && p.Numero != null && p.EstadoRegistroId).OrderByDescending(p => p.Numero).Select(p => p.Numero).FirstOrDefault();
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
        /// <param name="id">Identificador de la tabla ProcesoSancionDocumento.</param>
        /// <returns></returns>
        public async Task<ProcesoSancionDocumentoDto> ObtenerDocumentoPublico(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var procesoSancionDocumento = await ctx.ProcesoSancionDocumento.SingleOrDefaultAsync(d => d.ProcesoSancionDocumentoId == id && d.ProcesoPublico && !d.Reservado && d.EstadoRegistroId);
                    return procesoSancionDocumento.ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el último documento de un proceso sancionatorio, descartando una tipología de documento determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador de la tabla ProcesoSancionTipoDocumento.</param>
        /// <returns></returns>
        public ProcesoSancionDocumentoDto ObtenerUltimoDocumentoConExclusión(int procesoSancionId, byte procesoSancionTipoDocumentoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.ProcesoSancionDocumento.OrderByDescending(d => d.ProcesoSancionDocumentoId)
                            .ThenBy(r => r.FechaDocumento)
                            .FirstOrDefault(
                                d =>
                                    d.ProcesoSancionId == procesoSancionId &&
                                    d.ProcesoSancionTipoDocumentoId != procesoSancionTipoDocumentoId &&
                                    d.EstadoRegistroId)
                            .ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de quitar la marca de programa de cumplimiento a un documento asociado a un proceso determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void DesactivarDocumentoProgramaCumplimiento(int procesoSancionId, int usuarioId)
        {
            try
            {
                ProcesoSancionDocumentoDto procesoSancionDocumento;
                using (var ctx = new SiprosEntities())
                {
                    procesoSancionDocumento = ctx.ProcesoSancionDocumento.FirstOrDefault(d => d.ProcesoSancionId == procesoSancionId && d.ProgramaCumplimiento && d.EstadoRegistroId).ToDTO();
                }
                if (procesoSancionDocumento != null) // Existe el registro.
                {
                    procesoSancionDocumento.ProgramaCumplimiento = false; // Se desactiva el documento como programa de cumplimiento.
                    procesoSancionDocumento.UsuarioId = usuarioId; // Se asocia el identificador del usuario que realizó la acción.
                    Update(procesoSancionDocumento); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}