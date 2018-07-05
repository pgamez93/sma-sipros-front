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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionHechoMateriaReceptor.
    /// </summary>
    public class ModeloSancionHechoMateriaReceptorDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHechoMateriaReceptor.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionHechoMateriaReceptor.Any(p => p.ModeloSancionHechoMateriaReceptorId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="cuerpoReceptorId">Identificador del cuerpo receptor.</param>
        /// <returns></returns>
        public Boolean Exists(int modeloSancionHechoId, byte cuerpoReceptorId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionHechoMateriaReceptor.Any(p => p.ModeloSancionHechoId == modeloSancionHechoId && p.MateriaAmbientalReceptorId == cuerpoReceptorId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHechoMateriaReceptor.</param>
        /// <returns></returns>
        public ModeloSancionHechoMateriaReceptorDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionHechoMateriaReceptor.SingleOrDefault(p => p.ModeloSancionHechoMateriaReceptorId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="modeloSancionHechoMateriaReceptorDto">Objeto ModeloSancionHechoMateriaReceptorDto.</param>
        /// <returns></returns>
        public ModeloSancionHechoMateriaReceptorDto Add(ModeloSancionHechoMateriaReceptorDto modeloSancionHechoMateriaReceptorDto)
        {
            try
            {
                var modeloSancionHechoMateriaReceptor = modeloSancionHechoMateriaReceptorDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionHechoMateriaReceptor.Add(modeloSancionHechoMateriaReceptor);
                    ctx.SaveChanges();
                }
                return modeloSancionHechoMateriaReceptor.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="modeloSancionHechoMateriaReceptorDto">Objeto ModeloSancionHechoMateriaReceptorDto.</param>
        /// <returns></returns>
        public ModeloSancionHechoMateriaReceptorDto Update(ModeloSancionHechoMateriaReceptorDto modeloSancionHechoMateriaReceptorDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionHechoMateriaReceptorDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionHechoMateriaReceptorDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ModeloSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="cuerpoReceptorId">Listado de cuerpos receptores que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int modeloSancionHechoId, IEnumerable<byte> cuerpoReceptorId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.ModeloSancionHechoMateriaReceptor.Where(r => r.ModeloSancionHechoId == modeloSancionHechoId && !cuerpoReceptorId.Contains(r.MateriaAmbientalReceptorId) && r.EstadoRegistroId).ToList();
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
        /// Función que retorna un listado de materia receptoras asociados a un hecho de modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        public IList<ModeloSancionHechoMateriaReceptorDto> FetchAll(int modeloSancionHechoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionHechoMateriaReceptor.Where(m => m.ModeloSancionHechoId == modeloSancionHechoId && m.EstadoRegistroId).ToList().ToDTOs();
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