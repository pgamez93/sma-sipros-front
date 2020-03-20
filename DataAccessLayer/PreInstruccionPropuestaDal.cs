using System;
using System.Linq;
using LibreriaBaseSma;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionPropuesta.
    /// </summary>
    public class PreInstruccionPropuestaDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionPropuesta.Any(p => p.PreInstruccionPropuestaId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionPropuesta.SingleOrDefault(p => p.PreInstruccionPropuestaId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Objeto PreInstruccionPropuestaDto.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaDto Add(PreInstruccionPropuestaDto preInstruccionPropuestaDto)
        {
            try
            {
                var preInstruccionPropuesta = preInstruccionPropuestaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionPropuesta.Add(preInstruccionPropuesta);
                    ctx.SaveChanges();
                }
                return preInstruccionPropuesta.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Objeto PreInstruccionPropuestaDto.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaDto Update(PreInstruccionPropuestaDto preInstruccionPropuestaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(PreInstruccionPropuestaAssembler.ToEntity(preInstruccionPropuestaDto)).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionPropuestaDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de propuestas asociadas a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public IList<Propuesta> FetchAllByPreInstruccionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    List<Propuesta> propuestas = new List<Propuesta>();

                    var consulta = (from pp in ctx.PreInstruccionPropuesta
                        join rel in ctx.RelPropuestaPreInstruccion on pp.PreInstruccionPropuestaId equals rel.PreInstruccionPropuestaId
                        //join ppt in ctx.RelPropuestaPreInstruccionTipo on pp.PreInstruccionPropuestaId equals ppt.PreInstruccionPropuestaId
                        //join ptp in ctx.PreInstruccionTipoPropuesta on ppt.PreInstruccionTipoPropuestaId equals ptp.PreInstruccionTipoPropuestaId
                        //join pisp in ctx.PreInstruccionSubTipoPropuesta on ppt.PreInstruccionSubTipoPropuestaId equals pisp.PreInstruccionSubTipoPropuestaId
                        //    into n from o in n.DefaultIfEmpty()
                        where pp.EstadoRegistroId 
                              && rel.EstadoRegistroId 
                              //&& ppt.EstadoRegistroId 
                              //&& ptp.EstadoRegistroId 
                              && rel.PreInstruccionId == id
                        select new Propuesta
                        {
                            PropuestaId = pp.PreInstruccionPropuestaId,
                            Fecha = pp.FechaRegistro,
                            //TipoPropuestaId = ptp.PreInstruccionTipoPropuestaId,
                            //TipoPropuesta = ptp.GlosaTipoPropuesta,
                            //SubtipoPropuesta = (o.PreInstruccionSubTipoPropuestaId != 0) ? o.GlosaSubTipoPropuesta : "No Aplica",
                            ResponsableId = pp.ResponsableUsuarioId,
                            Detalle = pp.Detalle,
                            FechaResolucion = pp.FechaResolucion,
                            ResolutorId = pp.ResolucionUsuarioId,
                            DetalleResolucion = pp.DetalleResolucion,
                            Resolucion = pp.Resolucion
                        }).ToList();

                    foreach (var propuesta in consulta)
                    {
                        var tipos = (from ppt in ctx.RelPropuestaPreInstruccionTipo
                            join ptp in ctx.PreInstruccionTipoPropuesta on ppt.PreInstruccionTipoPropuestaId equals ptp.PreInstruccionTipoPropuestaId
                            join pisp in ctx.PreInstruccionSubTipoPropuesta on ppt.PreInstruccionSubTipoPropuestaId equals pisp.PreInstruccionSubTipoPropuestaId
                                into n from o in n.DefaultIfEmpty()
                            where ppt.PreInstruccionPropuestaId == propuesta.PropuestaId
                            select new
                            {
                                TipoPropuestaId = ptp.PreInstruccionTipoPropuestaId,
                                //SubTipoPropuestaId = o.PreInstruccionSubTipoPropuestaId,
                                GlosaTipoPropuesta = ptp.GlosaTipoPropuesta,
                                GlosaSubTipoPropuesta = (o.PreInstruccionSubTipoPropuestaId != 0) ? o.GlosaSubTipoPropuesta : "No Aplica"
                            }).ToList();

                        propuesta.TipoPropuestaId = tipos.Select(t => Convert.ToInt32(t.TipoPropuestaId)).Distinct().FirstOrDefault();
                        propuesta.TipoPropuesta = tipos.Select(t => t.GlosaTipoPropuesta).Distinct().FirstOrDefault();
                        propuesta.SubtipoPropuesta = tipos.Select(t => t.GlosaSubTipoPropuesta).ToList();

                        propuestas.Add(propuesta);
                    }

                    return propuestas;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstrucción.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaDto ObtenerUltimaPropuestaGenerada(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pp in ctx.PreInstruccionPropuesta
                        join rel in ctx.RelPropuestaPreInstruccion on pp.PreInstruccionPropuestaId equals
                            rel.PreInstruccionPropuestaId
                        where
                            rel.PreInstruccionId == id && rel.EstadoRegistroId && pp.Resolucion == null &&
                            pp.EstadoRegistroId
                        orderby pp.PreInstruccionPropuestaId descending
                        select pp).FirstOrDefault().ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstrucción.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaDto ObtenerUltimaPropuestaAprobada(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pp in ctx.PreInstruccionPropuesta
                        join rel in ctx.RelPropuestaPreInstruccion on pp.PreInstruccionPropuestaId equals
                            rel.PreInstruccionPropuestaId
                        where
                            rel.PreInstruccionId == id && rel.EstadoRegistroId && pp.Resolucion == true &&
                            pp.EstadoRegistroId
                        orderby pp.PreInstruccionPropuestaId descending
                        select pp).FirstOrDefault().ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe una propuesta asociada a una pre-instrucción sin respuesta de jefatura.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public Boolean ExistePropuestaSinRespuesta(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pp in ctx.PreInstruccionPropuesta
                        join rel in ctx.RelPropuestaPreInstruccion on pp.PreInstruccionPropuestaId equals
                            rel.PreInstruccionPropuestaId
                        where
                            rel.PreInstruccionId == id && rel.EstadoRegistroId && pp.Resolucion == null &&
                            pp.EstadoRegistroId
                        select pp).Any();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de propuestas sin respuestas asociadas a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public IList<PreInstruccionPropuestaDto> ObtenerPropuestasSinRespuesta(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (PreInstruccionPropuestaAssembler.ToDTOs(from pp in ctx.PreInstruccionPropuesta
                        join rel in ctx.RelPropuestaPreInstruccion on pp.PreInstruccionPropuestaId equals
                            rel.PreInstruccionPropuestaId
                        where
                            rel.PreInstruccionId == id && rel.EstadoRegistroId && pp.Resolucion == null &&
                            pp.EstadoRegistroId
                        select pp).ToList());
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de propuestas de pre-instrucción pendientes.
        /// </summary>
        /// <returns></returns>
        public IList<VWS_ListadoPropuestaDto> ObtenerPropuestasPendientes()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.VWS_ListadoPropuesta.Where(p => p.Resolucion == null).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de propuestas pendientes de un tipo de propuesta determinado.
        /// </summary>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <returns></returns>
        public IList<SPS_ListadoPropuestaPreInstruccion_ResultDto> ObtenerPropuestasPendientes(byte tipoPropuestaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_ListadoPropuestaPreInstruccion(tipoPropuestaId, true).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de propuestas agrupación de pre-instrucción pendientes.
        /// TODO: Eliminar ya que se reemplaza con el procedimiento almacenado SPS_ListadoPropuestaPreInstruccion.
        /// </summary>
        /// <returns></returns>
        public IList<SPS_ListadoPropuestaAgrupacionPreInstruccion_ResultDto> ObtenerPropuestasAgrupacionPendientes()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_ListadoPropuestaAgrupacionPreInstruccion(true).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de propuestas de pre-instrucción pendientes.
        /// </summary>
        /// <param name="año">Año de las propuestas respondidas.</param>
        /// <returns></returns>
        public IList<VWS_ListadoPropuestaDto> ObtenerPropuestasRespondidas(int año)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.VWS_ListadoPropuesta.Where(p => p.Año == año && p.Resolucion != null).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de propuestas respondidas de un tipo de propuestas determinado.
        /// </summary>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <param name="año">Año de las propuestas respondidas.</param>
        /// <returns></returns>
        public IList<SPS_ListadoPropuestaPreInstruccion_ResultDto> ObtenerPropuestasRespondidas(byte tipoPropuestaId, int año)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_ListadoPropuestaPreInstruccion(tipoPropuestaId, false).Where(p => p.Año == año).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de propuestas de agrupación pre-instrucción respondidas.
        /// TODO: Eliminar ya que se reemplaza con el procedimiento almacenado SPS_ListadoPropuestaPreInstruccion.
        /// </summary>
        /// <param name="año">Año de las propuestas respondidas.</param>
        /// <returns></returns>
        public IList<SPS_ListadoPropuestaAgrupacionPreInstruccion_ResultDto> ObtenerPropuestasAgrupacionRespondidas(int año)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_ListadoPropuestaAgrupacionPreInstruccion(false).Where(p => p.Año == año).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de identificadores de propuestas de pre-instrucción asociadas a un usuario.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <param name="listadoPropuestaId">Listado que contiene identificadores de propuestas.</param>
        /// <returns></returns>
        public IEnumerable<Int32> ObtenerPreInstruccionPropuestaId(int usuarioId, IEnumerable<int> listadoPropuestaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pp in ctx.PreInstruccionPropuesta
                        where pp.ResponsableUsuarioId == usuarioId && pp.EstadoRegistroId
                              && listadoPropuestaId.Contains(pp.PreInstruccionPropuestaId)
                        select pp.PreInstruccionPropuestaId).ToList();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de identificadores de pre-instrucción asociadas a un usuario.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <param name="listadoPropuestaId">Listado que contiene identificadores de propuestas.</param>
        /// <returns></returns>
        public IEnumerable<Int32> ObtenerPreInstruccionId(int usuarioId, IEnumerable<int> listadoPropuestaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pp in ctx.PreInstruccionPropuesta
                        join rpp in ctx.RelPropuestaPreInstruccion on pp.PreInstruccionPropuestaId equals
                            rpp.PreInstruccionPropuestaId
                        where pp.ResponsableUsuarioId == usuarioId && pp.EstadoRegistroId
                              && listadoPropuestaId.Contains(pp.PreInstruccionPropuestaId) && rpp.EstadoRegistroId
                        select rpp.PreInstruccionId).Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un resumen de una propuesta determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        public Propuesta Resumen(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    Propuesta propuesta = new Propuesta();

                    var consulta = (from pp in ctx.PreInstruccionPropuesta
                        join rel in ctx.RelPropuestaPreInstruccion on pp.PreInstruccionPropuestaId equals rel.PreInstruccionPropuestaId
                        //join ppt in ctx.RelPropuestaPreInstruccionTipo on pp.PreInstruccionPropuestaId equals ppt.PreInstruccionPropuestaId
                        //join ptp in ctx.PreInstruccionTipoPropuesta on ppt.PreInstruccionTipoPropuestaId equals ptp.PreInstruccionTipoPropuestaId
                        //join pisp in ctx.PreInstruccionSubTipoPropuesta on ppt.PreInstruccionSubTipoPropuestaId equals pisp.PreInstruccionSubTipoPropuestaId
                        //    into n from o in n.DefaultIfEmpty()
                        where pp.EstadoRegistroId
                              && rel.EstadoRegistroId
                              //&& ppt.EstadoRegistroId
                              //&& ptp.EstadoRegistroId
                              && rel.PreInstruccionPropuestaId == id
                        select new Propuesta
                        {
                            PropuestaId = pp.PreInstruccionPropuestaId,
                            Fecha = pp.FechaRegistro,
                            //TipoPropuestaId = ptp.PreInstruccionTipoPropuestaId,
                            //TipoPropuesta = ptp.GlosaTipoPropuesta,
                            //SubtipoPropuesta = (o.PreInstruccionSubTipoPropuestaId != 0) ? o.GlosaSubTipoPropuesta : "No Aplica",
                            ResponsableId = pp.ResponsableUsuarioId,
                            Detalle = pp.Detalle,
                            FechaResolucion = pp.FechaResolucion,
                            ResolutorId = pp.ResolucionUsuarioId,
                            DetalleResolucion = pp.DetalleResolucion,
                            Resolucion = pp.Resolucion
                        }).FirstOrDefault();

                    var tipos = (from ppt in ctx.RelPropuestaPreInstruccionTipo
                        join ptp in ctx.PreInstruccionTipoPropuesta on ppt.PreInstruccionTipoPropuestaId equals ptp.PreInstruccionTipoPropuestaId
                        join pisp in ctx.PreInstruccionSubTipoPropuesta on ppt.PreInstruccionSubTipoPropuestaId equals pisp.PreInstruccionSubTipoPropuestaId
                            into n
                        from o in n.DefaultIfEmpty()
                        where ppt.PreInstruccionPropuestaId == consulta.PropuestaId
                        select new
                        {
                            TipoPropuestaId = ptp.PreInstruccionTipoPropuestaId,
                            //SubTipoPropuestaId = o.PreInstruccionSubTipoPropuestaId,
                            GlosaTipoPropuesta = ptp.GlosaTipoPropuesta,
                            GlosaSubTipoPropuesta = (o.PreInstruccionSubTipoPropuestaId != 0) ? o.GlosaSubTipoPropuesta : "No Aplica"
                        }).ToList();

                    propuesta.TipoPropuestaId = tipos.Select(t => Convert.ToInt32(t.TipoPropuestaId)).Distinct().FirstOrDefault();
                    propuesta.TipoPropuesta = tipos.Select(t => t.GlosaTipoPropuesta).Distinct().FirstOrDefault();
                    propuesta.SubtipoPropuesta = tipos.Select(t => t.GlosaSubTipoPropuesta).ToList();

                    return propuesta;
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