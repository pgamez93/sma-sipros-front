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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionHechoMateriaReceptor.
    /// </summary>
    public class ProcesoSancionHechoMateriaReceptorDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHechoMateriaReceptor.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionHechoMateriaReceptor.Any(p => p.ProcesoSancionHechoMateriaReceptorId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <param name="cuerpoReceptorId">Identificador del cuerpo receptor.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionHechoId, byte cuerpoReceptorId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.ProcesoSancionHechoMateriaReceptor.Any(p => p.ProcesoSancionHechoId == procesoSancionHechoId && p.MateriaAmbientalReceptorId == cuerpoReceptorId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHechoMateriaReceptor.</param>
        /// <returns></returns>
        public ProcesoSancionHechoMateriaReceptorDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionHechoMateriaReceptor.SingleOrDefault(p => p.ProcesoSancionHechoMateriaReceptorId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="procesoSancionHechoMateriaReceptorDto">Objeto ProcesoSancionHechoMateriaReceptorDto.</param>
        /// <returns></returns>
        public ProcesoSancionHechoMateriaReceptorDto Add(ProcesoSancionHechoMateriaReceptorDto procesoSancionHechoMateriaReceptorDto)
        {
            try
            {
                var procesoSancionHechoMateriaReceptor = procesoSancionHechoMateriaReceptorDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionHechoMateriaReceptor.Add(procesoSancionHechoMateriaReceptor);
                    ctx.SaveChanges();
                }
                return procesoSancionHechoMateriaReceptor.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="procesoSancionHechoMateriaReceptorDto">Objeto ProcesoSancionHechoMateriaReceptorDto.</param>
        /// <returns></returns>
        public ProcesoSancionHechoMateriaReceptorDto Update(ProcesoSancionHechoMateriaReceptorDto procesoSancionHechoMateriaReceptorDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionHechoMateriaReceptorDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionHechoMateriaReceptorDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <param name="cuerpoReceptorId">Listado de cuerpos receptores que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int procesoSancionHechoId, IEnumerable<byte> cuerpoReceptorId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.ProcesoSancionHechoMateriaReceptor.Where(r => r.ProcesoSancionHechoId == procesoSancionHechoId && !cuerpoReceptorId.Contains(r.MateriaAmbientalReceptorId) && r.EstadoRegistroId).ToList();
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
        /// Función que retorna un listado de los cuerpos receptos asociados a un hecho determinado.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <returns></returns>
        public IList<ProcesoSancionHechoMateriaReceptorDto> FetchAll(int procesoSancionHechoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionHechoMateriaReceptor.Where(p => p.ProcesoSancionHechoId == procesoSancionHechoId && p.EstadoRegistroId).ToList().ToDTOs();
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