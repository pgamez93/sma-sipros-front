using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionDevolucion.
    /// </summary>
    public class PreInstruccionDevolucionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDevolucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <returns></returns>
        public PreInstruccionDevolucionDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionDevolucion.SingleOrDefault(p => p.PreInstruccionDevolucionId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDevolucion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAccion.</param>
        /// <returns></returns>
        public PreInstruccionDevolucionDto GetByPreInstruccionAccionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionDevolucion.SingleOrDefault(p => p.PreInstruccionAccionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionDevolucion.
        /// </summary>
        /// <param name="preInstruccionDevolucionDto">Objeto PreInstruccionDevolucionDto.</param>
        /// <returns></returns>
        public PreInstruccionDevolucionDto Add(PreInstruccionDevolucionDto preInstruccionDevolucionDto)
        {
            try
            {
                var preInstruccionDevolucion = preInstruccionDevolucionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionDevolucion.Add(preInstruccionDevolucion);
                    ctx.SaveChanges();
                }
                return preInstruccionDevolucion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de las devoluciones definitivas de informe de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionTipoAccionId">Identificador del tipo de acción.</param>
        /// <returns></returns>
        public IList<DevolucionDefinitiva> FetchAll(int preInstruccionId, byte preInstruccionTipoAccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pia in ctx.PreInstruccionAccion
                        join rpp in ctx.RelPropuestaPreInstruccion on pia.RelPropuestaPreInstruccionId equals
                            rpp.RelPropuestaPreInstruccionId
                        join doc in ctx.PreInstruccionDocumento on pia.PreInstruccionAccionId equals
                            doc.PreInstruccionAccionId
                        join pid in ctx.PreInstruccionDevolucion on pia.PreInstruccionAccionId equals
                            pid.PreInstruccionAccionId
                        where
                            rpp.PreInstruccionId == preInstruccionId && rpp.EstadoRegistroId &&
                            pia.PreInstruccionTipoAccionId == preInstruccionTipoAccionId
                            && pia.EstadoRegistroId && pid.EstadoRegistroId
                        select new DevolucionDefinitiva
                        {
                            Id = pia.PreInstruccionAccionId,
                            Fecha = (DateTime) pia.Fecha,
                            Subtipo = (from rel in ctx.RelPropuestaPreInstruccionTipo
                                join pisp in ctx.PreInstruccionSubTipoPropuesta on rel.PreInstruccionSubTipoPropuestaId
                                    equals
                                    pisp.PreInstruccionSubTipoPropuestaId
                                where rel.PreInstruccionPropuestaId == rpp.PreInstruccionPropuestaId
                                select pisp.GlosaSubTipoPropuesta).ToList(),
                            Detalle = pia.Detalle,
                            DocumentoId = doc.PreInstruccionDocumentoId
                        }).ToList();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el identificador de una pre-instrucción a través del identificador de la tabla PreInstruccionDevolucion.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <returns></returns>
        public Int32 GetPreInstruccionIdByPreInstruccionDevolucionId(int preInstruccionDevolucionId)
        {
            try
            {
                int preInstruccionId = 0;
                using (var ctx = new SiprosEntities())
                {
                    var preInstruccionAccion = (from d in ctx.PreInstruccionDevolucion
                                                join a in ctx.PreInstruccionAccion on d.PreInstruccionAccionId equals a.PreInstruccionAccionId
                                                where
                                                    d.PreInstruccionDevolucionId == preInstruccionDevolucionId && d.EstadoRegistroId &&
                                                    a.EstadoRegistroId
                                                select a).SingleOrDefault();

                    if (preInstruccionAccion.RelPropuestaPreInstruccionId != null)
                    {
                        preInstruccionId = (from b in ctx.RelPropuestaPreInstruccion
                                            where
                                                b.RelPropuestaPreInstruccionId == preInstruccionAccion.RelPropuestaPreInstruccionId
                                                && b.EstadoRegistroId
                                            select b.PreInstruccionId).SingleOrDefault();
                    }
                    else if (preInstruccionAccion.PropuestaAntecedenteId != null)
                    {
                        preInstruccionId = (from b in ctx.PropuestaAntecedente
                                            where
                                                b.PropuestaAntecedenteId == preInstruccionAccion.PropuestaAntecedenteId
                                                && b.EstadoRegistroId && b.Origen
                                            select b.AntecedenteId).SingleOrDefault();
                    }
                    //return (from d in ctx.PreInstruccionDevolucion
                    //    join a in ctx.PreInstruccionAccion on d.PreInstruccionAccionId equals a.PreInstruccionAccionId
                    //    join rel in ctx.RelPropuestaPreInstruccion on a.RelPropuestaPreInstruccionId equals
                    //        rel.RelPropuestaPreInstruccionId
                    //    where
                    //        d.PreInstruccionDevolucionId == preInstruccionDevolucionId && d.EstadoRegistroId &&
                    //        a.EstadoRegistroId && rel.EstadoRegistroId
                    //    select rel.PreInstruccionId).SingleOrDefault();
                }
                return preInstruccionId;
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