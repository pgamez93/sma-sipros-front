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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionSubTipoPropuesta.
    /// </summary>
    public class PreInstruccionSubTipoPropuestaDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionSubTipoPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionTipoPropuesta.</param>
        /// <returns></returns>
        public Boolean ExistByPreInstruccionTipoPropuestaId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionSubTipoPropuesta.Any(p => p.PreInstruccionTipoPropuestaId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionSubTipoPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionSubTipoPropuesta.</param>
        /// <returns></returns>
        public PreInstruccionSubTipoPropuestaDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionSubTipoPropuesta.SingleOrDefault(p => p.PreInstruccionSubTipoPropuestaId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los subtipos de propuestas de una propuesta determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionTipoPropuesta.</param>
        /// <returns></returns>
        public IList<PreInstruccionSubTipoPropuestaDto> FetchAll(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.PreInstruccionSubTipoPropuesta.Where(
                            e => e.PreInstruccionTipoPropuestaId == id && e.EstadoRegistroId)
                            .OrderBy(e => e.GlosaSubTipoPropuesta).ToList().ToDTOs();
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