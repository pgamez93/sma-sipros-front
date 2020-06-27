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
    /// Clase que contiene las funciones de acceso a la tabla PropuestaMotivo.
    /// </summary>
    public class PropuestaMotivoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PropuestaMotivo.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        public PropuestaMotivoDto GetByPropuestaId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PropuestaMotivo.SingleOrDefault(p => p.PropuestaId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PropuestaMotivo.
        /// </summary>
        /// <param name="propuestaMotivoDto">Objeto PropuestaMotivoDto.</param>
        /// <returns></returns>
        public PropuestaMotivoDto Add(PropuestaMotivoDto propuestaMotivoDto)
        {
            try
            {
                var propuestaMotivo = propuestaMotivoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PropuestaMotivo.Add(propuestaMotivo);
                    ctx.SaveChanges();
                }
                return propuestaMotivo.ToDTO();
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