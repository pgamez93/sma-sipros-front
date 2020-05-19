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
    /// Clase que contiene las funciones de acceso a la tabla PropuestaDerivacion.
    /// </summary>
    public class PropuestaDerivacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PropuestaDerivacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        public PropuestaDerivacionDto GetByPropuestaId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PropuestaDerivacion.SingleOrDefault(p => p.PropuestaId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PropuestaDerivacion.
        /// </summary>
        /// <param name="propuestaDerivacionDto">Objeto PropuestaDerivacionDto.</param>
        /// <returns></returns>
        public PropuestaDerivacionDto Add(PropuestaDerivacionDto propuestaDerivacionDto)
        {
            try
            {
                var propuestaDerivacion = propuestaDerivacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PropuestaDerivacion.Add(propuestaDerivacion);
                    ctx.SaveChanges();
                }
                return propuestaDerivacion.ToDTO();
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