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
    /// Clase que contiene las funciones de acceso a la tabla PlanificacionProducto y PlanificacionProductoTipo.
    /// </summary>
    public class PlanificacionProductoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna todos los registros activos de la tabla PlanificacionProductoTipo.
        /// </summary>
        /// <returns></returns>
        public IList<PlanificacionProductoTipoDto> FetchAllPlanificaionProductoTipo()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PlanificacionProductoTipo.Where(e => e.EstadoRegistro).ToList().ToDTOs();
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