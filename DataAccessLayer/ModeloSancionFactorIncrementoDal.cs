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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionFactorIncremento.
    /// </summary>
    public class ModeloSancionFactorIncrementoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionFactorIncremento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        public Boolean ExistsByModeloSancionComponenteAfectacionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionFactorIncremento.Any(p => p.ModeloSancionComponenteAfectacionId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionFactorIncremento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <returns></returns>
        public ModeloSancionFactorIncrementoDto GetByModeloSancionComponenteAfectacionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionFactorIncremento.SingleOrDefault(p => p.ModeloSancionComponenteAfectacionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionFactorIncremento.
        /// </summary>
        /// <param name="modeloSancionFactorIncrementoDto">Objeto ModeloSancionFactorIncrementoDto.</param>
        /// <returns></returns>
        public ModeloSancionFactorIncrementoDto Add(ModeloSancionFactorIncrementoDto modeloSancionFactorIncrementoDto)
        {
            try
            {
                var modeloSancionFactorIncremento = modeloSancionFactorIncrementoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionFactorIncremento.Add(modeloSancionFactorIncremento);
                    ctx.SaveChanges();
                }
                return modeloSancionFactorIncremento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionFactorIncremento.
        /// </summary>
        /// <param name="modeloSancionFactorIncrementoDto">Objeto ModeloSancionFactorIncrementoDto.</param>
        /// <returns></returns>
        public ModeloSancionFactorIncrementoDto Update(ModeloSancionFactorIncrementoDto modeloSancionFactorIncrementoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionFactorIncrementoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionFactorIncrementoDto;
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