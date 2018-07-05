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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionAccion.
    /// </summary>
    public class PreInstruccionAccionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionAccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAccion.</param>
        /// <returns></returns>
        public PreInstruccionAccionDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionAccion.SingleOrDefault(p => p.PreInstruccionAccionId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionAccion.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla aaaa.</param>
        /// <param name="preInstruccionTipoAccionId">Identificador de la tabla aaaa.</param>
        /// <returns></returns>
        public PreInstruccionAccionDto Get(int preInstruccionId, byte preInstruccionTipoAccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pa in ctx.PreInstruccionAccion
                        join rel in ctx.RelPropuestaPreInstruccion on pa.RelPropuestaPreInstruccionId equals
                            rel.RelPropuestaPreInstruccionId
                        where
                            rel.PreInstruccionId == preInstruccionId && rel.EstadoRegistroId &&
                            pa.PreInstruccionTipoAccionId == preInstruccionTipoAccionId && pa.EstadoRegistroId
                        orderby pa.PreInstruccionAccionId descending
                        select pa).FirstOrDefault().ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionAccion.
        /// </summary>
        /// <param name="preInstruccionAccionDto">Objeto PreInstruccionAccionDto.</param>
        /// <returns></returns>
        public PreInstruccionAccionDto Add(PreInstruccionAccionDto preInstruccionAccionDto)
        {
            try
            {
                var preInstruccionAccion = preInstruccionAccionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionAccion.Add(preInstruccionAccion);
                    ctx.SaveChanges();
                }
                return preInstruccionAccion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de los archivos provisionales de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public IList<PreInstruccionAccionDto> FetchAllArchivoProvisional(int preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pa in ctx.PreInstruccionAccion
                            join rel in ctx.RelPropuestaPreInstruccion on pa.RelPropuestaPreInstruccionId equals
                                rel.RelPropuestaPreInstruccionId
                            where
                                rel.PreInstruccionId == preInstruccionId && rel.EstadoRegistroId &&
                                pa.PreInstruccionTipoAccionId == 1 && pa.EstadoRegistroId
                            select pa).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de las asistencias de corrección temprana de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public IList<DataTransferObject.Model.PreInstruccionAccion> FetchAllCorreccionTemprana(int preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pia in ctx.PreInstruccionAccion
                        join doc in ctx.PreInstruccionDocumento on pia.PreInstruccionAccionId equals
                            doc.PreInstruccionAccionId
                        join rel in ctx.RelPropuestaPreInstruccion on pia.RelPropuestaPreInstruccionId equals
                            rel.RelPropuestaPreInstruccionId
                        where
                            rel.PreInstruccionId == preInstruccionId && rel.EstadoRegistroId &&
                            pia.PreInstruccionTipoAccionId == 5 && pia.EstadoRegistroId && doc.EstadoRegistroId
                        select new DataTransferObject.Model.PreInstruccionAccion
                        {
                            DocumentoId = doc.PreInstruccionDocumentoId,
                            Fecha = (pia.Fecha != null) ? (DateTime) pia.Fecha : pia.FechaRegistro,
                            Detalle = pia.Detalle
                        }).ToList();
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