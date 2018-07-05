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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionTipo.
    /// </summary>
    public class ProcesoSancionTipoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionTipo.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionTipo.</param>
        /// <returns></returns>
        public ProcesoSancionTipoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionTipo.SingleOrDefault(p => p.ProcesoSancionTipoId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de la tipología de un proceso sancionatorio.
        /// </summary>
        /// <returns></returns>
        public IList<ProcesoSancionTipoDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionTipo.Where(e => e.EstadoRegistroId).OrderBy(e => e.GlosaTipo).ToList().ToDTOs();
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