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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionEstado.
    /// </summary>
    public class PreInstruccionEstadoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionEstado.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionEstado.</param>
        /// <returns></returns>
        public PreInstruccionEstadoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionEstado.SingleOrDefault(p => p.PreInstruccionEstadoId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los estados de una pre-instrucción.
        /// </summary>
        /// <returns></returns>
        public IList<PreInstruccionEstadoDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionEstado.Where(e => e.EstadoRegistroId).OrderBy(e => e.GlosaEstado).ToList().ToDTOs();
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