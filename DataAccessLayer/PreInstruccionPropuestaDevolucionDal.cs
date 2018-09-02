using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionPropuestaDevolucion.
    /// </summary>
    public class PreInstruccionPropuestaDevolucionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuestaDevolucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaDevolucionDto GetByPreInstruccionPropuestaId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionPropuestaDevolucion.SingleOrDefault(p => p.PreInstruccionPropuestaId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionPropuestaDevolucion.
        /// </summary>
        /// <param name="preInstruccionPropuestaDevolucionDto">Objeto PreInstruccionPropuestaDevolucionDto.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaDevolucionDto Add(PreInstruccionPropuestaDevolucionDto preInstruccionPropuestaDevolucionDto)
        {
            try
            {
                var preInstruccionPropuestaDevolucion = preInstruccionPropuestaDevolucionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionPropuestaDevolucion.Add(preInstruccionPropuestaDevolucion);
                    ctx.SaveChanges();
                }
                return preInstruccionPropuestaDevolucion.ToDTO();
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