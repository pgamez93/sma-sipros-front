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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionFactorDisminucion.
    /// </summary>
    public class ModeloSancionFactorDisminucionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionFactorDisminucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        public Boolean ExistsByModeloSancionComponenteAfectacionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionFactorDisminucion.Any(p => p.ModeloSancionComponenteAfectacionId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionFactorDisminucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        public ModeloSancionFactorDisminucionDto GetByModeloSancionComponenteAfectacionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionFactorDisminucion.SingleOrDefault(p => p.ModeloSancionComponenteAfectacionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionFactorDisminucion.
        /// </summary>
        /// <param name="modeloSancionFactorDisminucionDto">Objeto ModeloSancionFactorDisminucionDto.</param>
        /// <returns></returns>
        public ModeloSancionFactorDisminucionDto Add(ModeloSancionFactorDisminucionDto modeloSancionFactorDisminucionDto)
        {
            try
            {
                var modeloSancionFactorDisminucion = modeloSancionFactorDisminucionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionFactorDisminucion.Add(modeloSancionFactorDisminucion);
                    ctx.SaveChanges();
                }
                return modeloSancionFactorDisminucion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionFactorDisminucion.
        /// </summary>
        /// <param name="modeloSancionFactorDisminucionDto">Objeto ModeloSancionFactorDisminucionDto.</param>
        /// <returns></returns>
        public ModeloSancionFactorDisminucionDto Update(ModeloSancionFactorDisminucionDto modeloSancionFactorDisminucionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionFactorDisminucionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionFactorDisminucionDto;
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