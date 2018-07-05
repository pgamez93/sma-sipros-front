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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionBeneficioEconomicoDetalle.
    /// </summary>
    public class ModeloSancionBeneficioEconomicoDetalleDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionBeneficioEconomicoDetalle.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoId">Identificador de la tabla ModeloSancionBeneficioEconomico.</param>
        /// <param name="beneficioEconomicoTipoId">Identificador de la tabla BeneficioEconomicoTipo.</param>
        /// <returns></returns>
        public Boolean Exists(int modeloSancionBeneficioEconomicoId, byte beneficioEconomicoTipoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionBeneficioEconomicoDetalle.Any(p => p.ModeloSancionBeneficioEconomicoId == modeloSancionBeneficioEconomicoId && p.BeneficioEconomicoTipoId == beneficioEconomicoTipoId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoId">Identificador de la tabla ModeloSancionBeneficioEconomico.</param>
        /// <param name="beneficioEconomicoTipoId">Identificador de la tabla BeneficioEconomicoTipo.</param>
        /// <returns></returns>
        public ModeloSancionBeneficioEconomicoDetalleDto Get(int modeloSancionBeneficioEconomicoId, byte beneficioEconomicoTipoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionBeneficioEconomicoDetalle.SingleOrDefault(p => p.ModeloSancionBeneficioEconomicoId == modeloSancionBeneficioEconomicoId && p.BeneficioEconomicoTipoId == beneficioEconomicoTipoId && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionBeneficioEconomicoDetalle.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoDetalleDto">Objeto ModeloSancionBeneficioEconomicoDetalleDto.</param>
        /// <returns></returns>
        public ModeloSancionBeneficioEconomicoDetalleDto Add(ModeloSancionBeneficioEconomicoDetalleDto modeloSancionBeneficioEconomicoDetalleDto)
        {
            try
            {
                var modeloSancionBeneficioEconomicoDetalle = modeloSancionBeneficioEconomicoDetalleDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionBeneficioEconomicoDetalle.Add(modeloSancionBeneficioEconomicoDetalle);
                    ctx.SaveChanges();
                }
                return modeloSancionBeneficioEconomicoDetalle.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoDetalleDto">Objeto ModeloSancionBeneficioEconomicoDetalleDto.</param>
        /// <returns></returns>
        public ModeloSancionBeneficioEconomicoDetalleDto Update(ModeloSancionBeneficioEconomicoDetalleDto modeloSancionBeneficioEconomicoDetalleDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionBeneficioEconomicoDetalleDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionBeneficioEconomicoDetalleDto;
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