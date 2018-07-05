using System;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionComponenteAfectacion.
    /// </summary>
    public class ModeloSancionComponenteAfectacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionComponenteAfectacion.Any(p => p.ModeloSancionComponenteAfectacionId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        public Boolean ExistsByModeloSancionHechoId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionComponenteAfectacion.Any(p => p.ModeloSancionHechoId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        public ModeloSancionComponenteAfectacionDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionComponenteAfectacion.SingleOrDefault(p => p.ModeloSancionComponenteAfectacionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        public ModeloSancionComponenteAfectacionDto GetByModeloSancionHechoId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionComponenteAfectacion.SingleOrDefault(p => p.ModeloSancionHechoId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionDto">Objeto ModeloSancionComponenteAfectacionDto.</param>
        /// <returns></returns>
        public ModeloSancionComponenteAfectacionDto Add(ModeloSancionComponenteAfectacionDto modeloSancionComponenteAfectacionDto)
        {
            try
            {
                var modeloSancionComponenteAfectacion = modeloSancionComponenteAfectacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionComponenteAfectacion.Add(modeloSancionComponenteAfectacion);
                    ctx.SaveChanges();
                }
                return modeloSancionComponenteAfectacion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionDto">Objeto ModeloSancionComponenteAfectacionDto.</param>
        /// <returns></returns>
        public ModeloSancionComponenteAfectacionDto Update(ModeloSancionComponenteAfectacionDto modeloSancionComponenteAfectacionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionComponenteAfectacionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionComponenteAfectacionDto;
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