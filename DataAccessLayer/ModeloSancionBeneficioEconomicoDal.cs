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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionBeneficioEconomico.
    /// </summary>
    public class ModeloSancionBeneficioEconomicoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionBeneficioEconomico.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        public Boolean ExistsByModeloSancionHechoId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionBeneficioEconomico.Any(p => p.ModeloSancionHechoId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionBeneficioEconomico.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        public ModeloSancionBeneficioEconomicoDto GetByModeloSancionHechoId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionBeneficioEconomico.SingleOrDefault(p => p.ModeloSancionHechoId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionBeneficioEconomico.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoDto">Objeto ModeloSancionBeneficioEconomicoDto.</param>
        /// <returns></returns>
        public ModeloSancionBeneficioEconomicoDto Add(ModeloSancionBeneficioEconomicoDto modeloSancionBeneficioEconomicoDto)
        {
            try
            {
                var modeloSancionBeneficioEconomico = modeloSancionBeneficioEconomicoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionBeneficioEconomico.Add(modeloSancionBeneficioEconomico);
                    ctx.SaveChanges();
                }
                return modeloSancionBeneficioEconomico.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionBeneficioEconomico.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoDto">Objeto ModeloSancionBeneficioEconomicoDto.</param>
        /// <returns></returns>
        public ModeloSancionBeneficioEconomicoDto Update(ModeloSancionBeneficioEconomicoDto modeloSancionBeneficioEconomicoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionBeneficioEconomicoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionBeneficioEconomicoDto;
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