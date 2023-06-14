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
    /// Clase que contiene las funciones de acceso a la tabla PropuestaDetalle.
    /// </summary>
    public class PropuestaDetalleDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PropuestaDetalle.
        /// </summary>
        /// <param name="id">Identificador de la tabla PropuestaDetalle.</param>
        /// <returns></returns>
        public PropuestaDetalleDto GetByPropuestaDetalleId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PropuestaDetalle.SingleOrDefault(p => p.PropuestaDetalleId == id && p.EstadoRegistro).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que obtiene un registro de la tabla PropuestaDetalle mediante identificador de propuesta.
        /// </summary>
        /// <param name="id">Identificador de la propuesta</param>
        /// <returns></returns>
        public PropuestaDetalleDto GetByPropuestaDetalleByPropuestaId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PropuestaDetalle.SingleOrDefault(p => p.PropuestaId == id && p.EstadoRegistro).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PropuestaDetalle.
        /// </summary>
        /// <param name="propuestaDetalleDto">Objeto PropuestaDetalleDto.</param>
        /// <returns></returns>
        public PropuestaDetalleDto Add(PropuestaDetalleDto propuestaDetalleDto)
        {
            try
            {
                var propuestaDetalle = propuestaDetalleDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PropuestaDetalle.Add(propuestaDetalle);
                    ctx.SaveChanges();
                }
                return propuestaDetalle.ToDTO();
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