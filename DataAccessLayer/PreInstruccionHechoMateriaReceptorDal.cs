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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionHechoMateriaReceptor.
    /// </summary>
    public class PreInstruccionHechoMateriaReceptorDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionHechoMateriaReceptor.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionHechoMateriaReceptor.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionHechoMateriaReceptor.Any(p => p.PreInstruccionHechoMateriaReceptorId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionHechoMateriaReceptor.
        /// </summary>
        /// <param name="preInstruccionHechoId">Identificador de la tabla PreInstruccionHecho.</param>
        /// <param name="cuerpoReceptorId">Identificador del cuerpo receptor.</param>
        /// <returns></returns>
        public Boolean Exists(int preInstruccionHechoId, byte cuerpoReceptorId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.PreInstruccionHechoMateriaReceptor.Any(p => p.PreInstruccionHechoId == preInstruccionHechoId && p.MateriaAmbientalReceptorId == cuerpoReceptorId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionHechoMateriaReceptor.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionHechoMateriaReceptor.</param>
        /// <returns></returns>
        public PreInstruccionHechoMateriaReceptorDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionHechoMateriaReceptor.SingleOrDefault(p => p.PreInstruccionHechoMateriaReceptorId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionHechoMateriaReceptor.
        /// </summary>
        /// <param name="preInstruccionHechoMateriaReceptorDto">Objeto PreInstruccionHechoMateriaReceptorDto.</param>
        /// <returns></returns>
        public PreInstruccionHechoMateriaReceptorDto Add(PreInstruccionHechoMateriaReceptorDto preInstruccionHechoMateriaReceptorDto)
        {
            try
            {
                var preInstruccionHechoMateriaReceptor = preInstruccionHechoMateriaReceptorDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionHechoMateriaReceptor.Add(preInstruccionHechoMateriaReceptor);
                    ctx.SaveChanges();
                }
                return preInstruccionHechoMateriaReceptor.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionHechoMateriaReceptor.
        /// </summary>
        /// <param name="preInstruccionHechoMateriaReceptorDto">Objeto PreInstruccionHechoMateriaReceptorDto.</param>
        /// <returns></returns>
        public PreInstruccionHechoMateriaReceptorDto Update(PreInstruccionHechoMateriaReceptorDto preInstruccionHechoMateriaReceptorDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionHechoMateriaReceptorDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionHechoMateriaReceptorDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla PreInstruccionHechoMateriaReceptor.
        /// </summary>
        /// <param name="preInstruccionHechoId">Identificador de hecho.</param>
        /// <param name="cuerpoReceptorId">Listado de cuerpos receptores que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int preInstruccionHechoId, IEnumerable<byte> cuerpoReceptorId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.PreInstruccionHechoMateriaReceptor.Where(r => r.PreInstruccionHechoId == preInstruccionHechoId && !cuerpoReceptorId.Contains(r.MateriaAmbientalReceptorId) && r.EstadoRegistroId).ToList();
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