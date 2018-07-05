using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla BeneficioEconomicoCategoria.
    /// </summary>
    public class BeneficioEconomicoCategoriaDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla BeneficioEconomicoCategoria.
        /// </summary>
        /// <param name="id">Identificador de la tabla BeneficioEconomicoCategoria.</param>
        /// <returns></returns>
        public BeneficioEconomicoCategoriaDto GetById(byte id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.BeneficioEconomicoCategoria.SingleOrDefault(i => i.BeneficioEconomicoCategoriaId == id && i.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de las categorías del beneficio económico.
        /// </summary>
        /// <returns></returns>
        public IList<BeneficioEconomicoCategoriaDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.BeneficioEconomicoCategoria.Where(c => c.EstadoRegistroId).ToList().ToDTOs();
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