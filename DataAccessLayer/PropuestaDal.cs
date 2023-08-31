using System;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;
using Propuesta = DataTransferObject.Model.Propuesta;

namespace DataAccessLayer
{
    public class PropuestaDal
    {
        #region Métodos
        public PropuestaDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.Propuesta.SingleOrDefault(p => p.PropuestaId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PropuestaDto Add(PropuestaDto propuestaDto)
        {
            try
            {
                var propuesta = propuestaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.Propuesta.Add(propuesta);
                    ctx.SaveChanges();
                }
                return propuesta.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PropuestaDto Update(PropuestaDto propuestaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(propuestaDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return propuestaDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<DataTransferObject.Model.Propuesta> ObtenerPropuestas(int propuestaId, int antecedenteTipoId = 0, int antecedenteId = 0)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var propuestas = new List<DataTransferObject.Model.Propuesta>();

                    var result = (from p in ctx.Propuesta
                                  join po in ctx.PropuestaOrigen on p.PropuestaOrigenId equals po.PropuestaOrigenId
                                  join pt in ctx.PropuestaTipo on p.PropuestaTipoId equals pt.PropuestaTipoId
                                  join pa in ctx.PropuestaAntecedente on p.PropuestaId equals pa.PropuestaId
                                  where p.EstadoRegistroId && pa.EstadoRegistroId
                                        && p.PropuestaTipo.PropuestaTipoId == 1 // derivacion
                                        && p.PropuestaId == (propuestaId == 0 ? p.PropuestaId : propuestaId)
                                        && pa.AntecedenteTipoId == (antecedenteTipoId == 0 ? pa.AntecedenteTipoId : antecedenteTipoId)
                                        && pa.AntecedenteId == (antecedenteId == 0 ? pa.AntecedenteId : antecedenteId)
                                  select new
                                  {
                                      propuesta = p,
                                      propuestaOrigen = po,
                                      propuestaTipo = pt,
                                  }).ToList().Distinct();

                    foreach (var item in result)
                    {
                        var propuesta = new Propuesta
                        {
                            PropuestaId = item.propuesta.PropuestaId,
                            PropuestaTipoId = item.propuesta.PropuestaTipoId,
                            PropuestaOrigenId = item.propuesta.PropuestaOrigenId,
                            FechaRegistro = item.propuesta.FechaRegistro,
                            PropuestaDetalle = item.propuesta.PropuestaDetalle,
                            ResponsableUsuarioId = item.propuesta.ResponsableUsuarioId,
                            FechaResolucion = item.propuesta.FechaResolucion,
                            DetalleResolucion = item.propuesta.DetalleResolucion,
                            ResolucionUsuarioId = item.propuesta.ResolucionUsuarioId,
                            Resolucion = item.propuesta.Resolucion,
                            PropuestaOrigen = new DataTransferObject.Model.PropuestaOrigen()
                            {
                                PropuestaOrigenId = item.propuestaOrigen.PropuestaOrigenId,
                                GlosaPropuestaOrigen = item.propuestaOrigen.GlosaPropuestaOrigen,
                                EstadoRegistroId = item.propuestaOrigen.EstadoRegistroId
                            },
                            PropuestaTipo = new DataTransferObject.Model.PropuestaTipo()
                            {
                                PropuestaTipoId = item.propuestaTipo.PropuestaTipoId,
                                GlosaPropuestaTipo = item.propuestaTipo.GlosaPropuestaTipo,
                                EstadoRegistroId = item.propuestaTipo.EstadoRegistroId
                            }
                        };

                        propuesta.PropuestaAntecedente = (from p in ctx.PropuestaAntecedente
                                                          where p.PropuestaId == item.propuesta.PropuestaId && p.EstadoRegistroId
                                                          select new DataTransferObject.Model.PropuestaAntecedente()
                                                          {
                                                              PropuestaAntecedenteId = p.PropuestaAntecedenteId,
                                                              PropuestaId = p.PropuestaId,
                                                              AntecedenteTipoId = p.AntecedenteTipoId,
                                                              AntecedenteId = p.AntecedenteId,
                                                              Origen = p.Origen,
                                                              FechaRegistro = p.FechaRegistro,
                                                              EstadoRegistroId = p.EstadoRegistroId,
                                                              UsuarioId = p.UsuarioId
                                                          }).ToList();

                        propuesta.PropuestaDerivacion = (from p in ctx.PropuestaDerivacion
                                                         where p.PropuestaId == item.propuesta.PropuestaId && p.EstadoRegistroId
                                                         select new DataTransferObject.Model.PropuestaDerivacion()
                                                         {
                                                             PropuestaDerivacionId = p.PropuestaDerivacionId,
                                                             PropuestaId = p.PropuestaId,
                                                             MotivoDerivacion = p.MotivoDerivacion,
                                                             EncabezadoXml = p.EncabezadoXml,
                                                             ParrafoXml = p.ParrafoXml,
                                                             MotivoXml = p.MotivoXml,
                                                             FechaRegistro = p.FechaRegistro,
                                                             EstadoRegistroId = p.EstadoRegistroId,
                                                             UsuarioId = p.UsuarioId,
                                                             SistemaDestinoId = p.SistemaDestinoId,
                                                         }).ToList();

                        propuesta.PropuestaMotivo = (from p in ctx.PropuestaMotivo
                                                     where p.PropuestaId == item.propuesta.PropuestaId && p.EstadoRegistroId
                                                     select new DataTransferObject.Model.PropuestaMotivo()
                                                     {
                                                         PropuestaMotivoId = p.PropuestaMotivoId,
                                                         PropuestaId = p.PropuestaId,
                                                         DevolucionMotivoId = p.DevolucionMotivoId,
                                                         FechaRegistro = p.FechaRegistro,
                                                         EstadoRegistroId = p.EstadoRegistroId,
                                                         UsuarioId = p.UsuarioId,
                                                     }).ToList();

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

        public IList<DataTransferObject.Model.Propuesta> ObtenerPropuestas(int antecedenteTipoId, int antecedenteId)
        {
            try
            {
                return ObtenerPropuestas(0, antecedenteTipoId, antecedenteId).ToList();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<DataTransferObject.Model.Propuesta> ObtenerPropuestasPendientes(int antecedenteTipoId, int antecedenteId, bool incluirResolucion)
        {
            try
            {
                var result = ObtenerPropuestas(0, antecedenteTipoId, antecedenteId).ToList();

                return incluirResolucion ? result.Where(p => p.Resolucion == null).ToList() : result;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public DataTransferObject.Dto.PropuestaTipoDto ObtenerPropuestaTipoById(int tipoPropuestaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PropuestaTipo.SingleOrDefault(p => p.PropuestaTipoId == tipoPropuestaId && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public DataTransferObject.Model.Propuesta Resumen(int id)
        {
            try
            {
                if (id == 0)
                {
                    return new Propuesta();
                }
                else
                {
                    return ObtenerPropuestas(id).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<Propuesta> ObtenerPropuestasByPropuestaTipoId(int propuestaTipoId, bool resolucionesRespondidas, int? usuarioResponsableId = null)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var propuestas = ctx.Propuesta
                        .Where(p => p.PropuestaTipoId == propuestaTipoId
                                 && (!resolucionesRespondidas ? p.Resolucion == null : (p.Resolucion == true || p.Resolucion == false))
                                 && (usuarioResponsableId == null || p.ResponsableUsuarioId == usuarioResponsableId)
                                 && p.EstadoRegistroId)
                        .ToList()
                        .Select(item => new Propuesta
                        {
                            PropuestaId = item.PropuestaId,
                            PropuestaTipoId = item.PropuestaTipoId,
                            PropuestaOrigenId = item.PropuestaOrigenId,
                            FechaRegistro = item.FechaRegistro,
                            PropuestaDetalle = item.PropuestaDetalle,
                            ResponsableUsuarioId = item.ResponsableUsuarioId,
                            FechaResolucion = item.FechaResolucion,
                            DetalleResolucion = item.DetalleResolucion,
                            ResolucionUsuarioId = item.ResolucionUsuarioId,
                            Resolucion = item.Resolucion,
                            PropuestaOrigen = new DataTransferObject.Model.PropuestaOrigen()
                            {
                                PropuestaOrigenId = item.PropuestaOrigen.PropuestaOrigenId,
                                GlosaPropuestaOrigen = item.PropuestaOrigen.GlosaPropuestaOrigen,
                                EstadoRegistroId = item.PropuestaOrigen.EstadoRegistroId
                            },
                            PropuestaTipo = new DataTransferObject.Model.PropuestaTipo()
                            {
                                PropuestaTipoId = item.PropuestaTipo.PropuestaTipoId,
                                GlosaPropuestaTipo = item.PropuestaTipo.GlosaPropuestaTipo,
                                EstadoRegistroId = item.PropuestaTipo.EstadoRegistroId
                            },
                            PropuestaAntecedente = ctx.PropuestaAntecedente
                                .Where(p => p.PropuestaId == item.PropuestaId && p.EstadoRegistroId)
                                .Select(p => new DataTransferObject.Model.PropuestaAntecedente()
                                {
                                    PropuestaAntecedenteId = p.PropuestaAntecedenteId,
                                    PropuestaId = p.PropuestaId,
                                    AntecedenteTipoId = p.AntecedenteTipoId,
                                    AntecedenteId = p.AntecedenteId,
                                    Origen = p.Origen,
                                    FechaRegistro = p.FechaRegistro,
                                    EstadoRegistroId = p.EstadoRegistroId,
                                    UsuarioId = p.UsuarioId
                                })
                                .ToList()
                        })
                        .ToList();

                    return propuestas;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<Propuesta> GetPropuestasByFilters(int propuestaOrigenId, int propuestaTipoId, int antecedenteId)
        {
            using (var ctx = new SiprosEntities())
            {
                return (from a in ctx.Propuesta.Include(p => p.PropuestaOrigen).Include(p => p.PropuestaTipo)
                        join b in ctx.PropuestaAntecedente on a.PropuestaId equals b.PropuestaId
                        where a.PropuestaOrigenId == propuestaOrigenId && a.PropuestaTipoId == propuestaTipoId
                        && a.EstadoRegistroId && b.AntecedenteId == antecedenteId && b.Origen
                        select new Propuesta
                        {
                            PropuestaId = a.PropuestaId,
                            PropuestaTipoId = a.PropuestaTipoId,
                            PropuestaOrigenId = a.PropuestaOrigenId,
                            FechaRegistro = a.FechaRegistro,
                            PropuestaDetalle = a.PropuestaDetalle,
                            ResponsableUsuarioId = a.ResponsableUsuarioId,
                            FechaResolucion = a.FechaResolucion,
                            DetalleResolucion = a.DetalleResolucion,
                            ResolucionUsuarioId = a.ResolucionUsuarioId,
                            Resolucion = a.Resolucion,
                            PropuestaOrigen = new DataTransferObject.Model.PropuestaOrigen()
                            {
                                PropuestaOrigenId = a.PropuestaOrigen.PropuestaOrigenId,
                                GlosaPropuestaOrigen = a.PropuestaOrigen.GlosaPropuestaOrigen
                            },
                            PropuestaTipo = new DataTransferObject.Model.PropuestaTipo()
                            {
                                PropuestaTipoId = a.PropuestaTipo.PropuestaTipoId,
                                GlosaPropuestaTipo = a.PropuestaTipo.GlosaPropuestaTipo
                            }
                        }
                        ).ToList();
            }
        }

        public int GetProcesoSancionByPropuestaPlanificacion(int propuestaId, int antecedenteTipoId)
        {
            using (var ctx = new SiprosEntities())
            {
                var result = (from p in ctx.Propuesta
                              join pa in ctx.PropuestaAntecedente on p.PropuestaId equals pa.PropuestaId
                              where p.EstadoRegistroId && pa.EstadoRegistroId
                                    && p.PropuestaTipoId == 3 // planificacion
                                    && p.PropuestaId ==  propuestaId
                                    && pa.AntecedenteTipoId ==  antecedenteTipoId
                                    && pa.Origen
                              select pa.AntecedenteId).FirstOrDefault();
                return result;
            }
        }
        #endregion
    }
}