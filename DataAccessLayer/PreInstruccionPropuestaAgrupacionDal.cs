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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionPropuestaAgrupacion.
    /// </summary>
    public class PreInstruccionPropuestaAgrupacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuestaAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaAgrupacionDto GetByPreInstruccionPropuestaId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionPropuestaAgrupacion.SingleOrDefault(p => p.PreInstruccionPropuestaId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionPropuestaAgrupacion.
        /// </summary>
        /// <param name="preInstruccionPropuestaAgrupacionDto">Objeto PreInstruccionPropuestaAgrupacionDto.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaAgrupacionDto Add(PreInstruccionPropuestaAgrupacionDto preInstruccionPropuestaAgrupacionDto)
        {
            try
            {
                var preInstruccionPropuestaAgrupacion = preInstruccionPropuestaAgrupacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionPropuestaAgrupacion.Add(preInstruccionPropuestaAgrupacion);
                    ctx.SaveChanges();
                }
                return preInstruccionPropuestaAgrupacion.ToDTO();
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