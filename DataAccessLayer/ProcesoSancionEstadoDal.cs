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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionEstado.
    /// </summary>
    public class ProcesoSancionEstadoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionEstado.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionEstado.</param>
        /// <returns></returns>
        public ProcesoSancionEstadoDto GetById(byte id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionEstado.SingleOrDefault(p => p.ProcesoSancionEstadoId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los estados de un proceso sancionatorio.
        /// </summary>
        /// <returns></returns>
        public IList<ProcesoSancionEstadoDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionEstado.Where(p => p.Tipo.Equals("DSC") && p.EstadoRegistroId).OrderBy(p => p.GlosaEstado).ToList().ToDTOs();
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