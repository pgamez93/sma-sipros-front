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
    /// Clase que contiene las funciones de acceso a la tabla RelPropuestaPreInstruccion.
    /// </summary>
    public class RelPropuestaPreInstruccionDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla RelPropuestaPreInstruccion.
        /// </summary>
        /// <param name="relPropuestaPreInstruccionDto">Objeto RelPropuestaPreInstruccionDto.</param>
        /// <returns></returns>
        public RelPropuestaPreInstruccionDto Add(RelPropuestaPreInstruccionDto relPropuestaPreInstruccionDto)
        {
            try
            {
                var relPropuestaPreInstruccion = relPropuestaPreInstruccionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.RelPropuestaPreInstruccion.Add(relPropuestaPreInstruccion);
                    ctx.SaveChanges();
                }
                return relPropuestaPreInstruccion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el identificador de una pre-instrucción asociada a una propuesta.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta de pre-instrucción.</param>
        /// <returns></returns>
        public Int32 ObtenerPreInstruccionId(int preInstruccionPropuestaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RelPropuestaPreInstruccion.Where(r => r.PreInstruccionPropuestaId == preInstruccionPropuestaId && r.EstadoRegistroId).Select(r => r.PreInstruccionId).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de identificadores de pre-instrucción asociada a una propuesta.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta de pre-instrucción.</param>
        /// <returns></returns>
        public IList<Int32> ObtenerListadoPreInstruccionId(int preInstruccionPropuestaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RelPropuestaPreInstruccion.Where(r => r.PreInstruccionPropuestaId == preInstruccionPropuestaId && r.EstadoRegistroId).Select(r => r.PreInstruccionId).ToList();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla RelPropuestaPreInstruccion.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public RelPropuestaPreInstruccionDto ObtenerRelacionUltimaPropuestaAprobada(int preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from rel in ctx.RelPropuestaPreInstruccion
                            join pp in ctx.PreInstruccionPropuesta on rel.PreInstruccionPropuestaId equals
                                pp.PreInstruccionPropuestaId
                            where
                                rel.PreInstruccionId == preInstruccionId && rel.EstadoRegistroId && pp.Resolucion == true &&
                                pp.EstadoRegistroId
                            orderby pp.PreInstruccionPropuestaId descending
                            select rel).FirstOrDefault().ToDTO();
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