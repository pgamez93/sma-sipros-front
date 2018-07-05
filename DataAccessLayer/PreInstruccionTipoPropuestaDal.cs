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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionTipoPropuesta.
    /// </summary>
    public class PreInstruccionTipoPropuestaDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionTipoPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionTipoPropuesta.</param>
        /// <returns></returns>
        public PreInstruccionTipoPropuestaDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return PreInstruccionTipoPropuestaAssembler.ToDTO(ctx.PreInstruccionTipoPropuesta.SingleOrDefault(p => p.PreInstruccionTipoPropuestaId == id));
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los tipos de propuestas de una pre-instrucción.
        /// </summary>
        /// <returns></returns>
        public IList<PreInstruccionTipoPropuestaDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return PreInstruccionTipoPropuestaAssembler.ToDTOs(ctx.PreInstruccionTipoPropuesta.Where(e => e.EstadoRegistroId).OrderBy(e => e.GlosaTipoPropuesta).ToList());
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