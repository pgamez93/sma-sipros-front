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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionRequerimientoInformacion.
    /// </summary>
    public class PreInstruccionRequerimientoInformacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionRequerimientoInformacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionRequerimientoInformacion.</param>
        /// <returns></returns>
        public PreInstruccionRequerimientoInformacionDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionRequerimientoInformacion.SingleOrDefault(p => p.PreInstruccionRequerimientoInformacionId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionRequerimientoInformacion.
        /// </summary>
        /// <param name="preInstruccionRequerimientoInformacionDto">Objeto PreInstruccionRequerimientoInformacionDto.</param>
        /// <returns></returns>
        public PreInstruccionRequerimientoInformacionDto Add(PreInstruccionRequerimientoInformacionDto preInstruccionRequerimientoInformacionDto)
        {
            try
            {
                var preInstruccionRequerimientoInformacion = preInstruccionRequerimientoInformacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionRequerimientoInformacion.Add(preInstruccionRequerimientoInformacion);
                    ctx.SaveChanges();
                }
                return preInstruccionRequerimientoInformacion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de los requerimientos de información de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public IList<RequerimientoInformacion> FetchAll(int preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pia in ctx.PreInstruccionAccion
                        join rel in ctx.RelPropuestaPreInstruccion on pia.RelPropuestaPreInstruccionId equals
                            rel.RelPropuestaPreInstruccionId
                        join doc in ctx.PreInstruccionDocumento on pia.PreInstruccionAccionId equals
                            doc.PreInstruccionAccionId
                        join piri in ctx.PreInstruccionRequerimientoInformacion on pia.PreInstruccionAccionId equals
                            piri.PreInstruccionAccionId
                        join rit in ctx.RequerimientoInformacionTipo on piri.RequerimientoInformacionTipoId equals
                            rit.RequerimientoInformacionTipoId
                        join rid in ctx.RequerimientoInformacionDestinatario on
                            piri.RequerimientoInformacionDestinatarioId equals
                            rid.RequerimientoInformacionDestinatarioId
                            into n
                        from o in n.DefaultIfEmpty()
                        where
                            rel.PreInstruccionId == preInstruccionId && rel.EstadoRegistroId &&
                            pia.PreInstruccionTipoAccionId == 2 &&
                            pia.EstadoRegistroId && piri.EstadoRegistroId
                        select new RequerimientoInformacion
                        {
                            Id = pia.PreInstruccionAccionId,
                            Fecha = (DateTime) pia.Fecha,
                            Tipo = rit.GlosaTipo,
                            Destinatario =
                                (o.RequerimientoInformacionDestinatarioId != null) ? o.GlosaDestinatario : "No Aplica",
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
        /// Función que retorna el último identificador de un destinatario de un requerimiento de información de solicitud asociada a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="requerimientoInformacionTipoId">Identificador del tipo de requerimiento de información.</param>
        /// <returns></returns>
        public Byte? ObtenerUltimoRequerimientoDestinatarioId(int preInstruccionId, byte requerimientoInformacionTipoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from ri in ctx.PreInstruccionRequerimientoInformacion
                        join pa in ctx.PreInstruccionAccion on ri.PreInstruccionAccionId equals pa.PreInstruccionAccionId
                        join rel in ctx.RelPropuestaPreInstruccion on pa.RelPropuestaPreInstruccionId equals rel.RelPropuestaPreInstruccionId
                        where
                            rel.PreInstruccionId == preInstruccionId && rel.EstadoRegistroId && ri.RequerimientoInformacionTipoId == requerimientoInformacionTipoId
                            && ri.EstadoRegistroId && pa.EstadoRegistroId
                        orderby ri.PreInstruccionRequerimientoInformacionId descending
                        select ri.RequerimientoInformacionDestinatarioId).FirstOrDefault();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}