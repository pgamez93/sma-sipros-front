using System;
using System.IO;
using System.Xml;
using System.Linq;
using System.Xml.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Xml.Serialization;
using DataTransferObject.General;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancion.
    /// </summary>
    public class ProcesoSancionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancion.Any(f => f.ProcesoSancionId == id && f.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de una pre-instrucción.</param>
        /// <returns></returns>
        public Boolean ExistsByPreInstruccionId(int preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from ps in ctx.ProcesoSancion
                            join rel in ctx.RelProcesoSancionPreInstruccion on ps.ProcesoSancionId equals rel.ProcesoSancionId
                            where rel.EstadoRegistroId && ps.EstadoRegistroId && rel.PreInstruccionId == preInstruccionId
                            select ps).Any();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="expediente">Expediente de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public Boolean ExistsByExpediente(string expediente)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancion.Any(f => f.Expediente == expediente && f.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public ProcesoSancionDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancion.SingleOrDefault(p => p.ProcesoSancionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancion.
        /// </summary>
        /// <param name="expediente">Expediente de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public ProcesoSancionDto GetByExpediente(string expediente)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancion.SingleOrDefault(p => p.Expediente == expediente && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <returns></returns>
        public ProcesoSancionDto Add(ProcesoSancionDto procesoSancionDto)
        {
            try
            {
                var procesoSancion = procesoSancionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancion.Add(procesoSancion);
                    ctx.SaveChanges();
                }
                return procesoSancion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancion.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <returns></returns>
        public ProcesoSancionDto Update(ProcesoSancionDto procesoSancionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de un resumen de procedimientos sancionatorios asociados a un instructor o técnico determinado.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <param name="opcion">Tipo de listado a obtener.</param>
        /// <returns></returns>
        public IList<SPS_PanelControlSancionatorio_ResultDto> FetchAllByUsuarioId(int usuarioId, byte opcion)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                    return (ctx.SPS_PanelControlSancionatorio(usuarioId, opcion).ToList().ToDTOs());
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de procedimientos sancionatorios por dilación.
        /// </summary>
        /// <param name="opcion">1) 3 años en curso y aún no se han terminado; 2) PDC en ejecución más de 1 año; 3) Sin movimiento en 6 meses</param>
        /// <param name="usuarioId">Identificador del encargado. Nulo si es jefatura para listar todos los casos</param>
        /// <returns></returns>
        public IList<SPS_PanelControlDilacion_ResultDto> ProcesosSancionatoriosPorDilacion(byte opcion, int? usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                    return (ctx.SPS_PanelControlDilacion(opcion, usuarioId).ToList().ToDTOs());
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un resumen liviano de un procedimiento sancionatorio determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        public DatoProcesoSancion Resumen(int id)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_ProcesoSancionLiviano(id).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return null;
                doc.LoadXml(csql);
                return MapearObjeto(XDocument.Parse(doc.OuterXml));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el resumen completo de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public DatoProcesoSancion ResumenCompleto(int id)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_ProcesoSancion(id).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return null;
                doc.LoadXml(csql);
                return MapearObjeto(XDocument.Parse(doc.OuterXml));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de registros de procedimientos sancionatorios filtrados a través de un buscador.
        /// </summary>
        /// <param name="nombre">Nombre del titular o de la unidad fiscalizable.</param>
        /// <param name="listadoInstrumento">Listado de instrumentos filtrados.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="listadoCategoria">Listado de las categorías filtradas.</param>
        /// <param name="listadoEstado">Listado de estados filtrados.</param>
        /// <param name="expedienteFiscalizacion">Expediente de fiscalización.</param>
        /// <param name="expediente">Expediente del sancionatorio.</param>
        /// <returns></returns>
        public IList<DatoProcesoSancion> BuscarProcesoSancion(int? unidadFiscalizableId, string nombre, string listadoInstrumento, string listadoRegion, string listadoComuna, string listadoCategoria, string listadoEstado, string expedienteFiscalizacion, string expediente)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_BuscarProcesoSancion(unidadFiscalizableId, nombre, listadoInstrumento, listadoRegion, listadoComuna, listadoCategoria, listadoEstado, expedienteFiscalizacion, expediente).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return new List<DatoProcesoSancion>();
                doc.LoadXml(csql);
                return MapearListadoObjeto(XDocument.Parse(doc.OuterXml));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el penúltimo estado de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public Byte ObtenerPenultimoEstado(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return Convert.ToByte(ctx.SPS_ProcesoSancionPenultimoEstado(id).SingleOrDefault());
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de procesos sancionatorios asociados a un listado de unidades fiscalizables para desplegarlos en el buscador de SAFA.
        /// </summary>
        /// <param name="unidadFiscalizableId">Listado de unidades fiscalizables.</param>
        /// <returns></returns>
        public IList<DatoProcesoSancion> ListarProcesoSancionBuscadorSafa(IEnumerable<int> unidadFiscalizableId)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_ListarProcesoSancionBuscadorSafa(string.Join(",", unidadFiscalizableId)).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return new List<DatoProcesoSancion>();
                doc.LoadXml(csql);
                return MapearListadoObjeto(XDocument.Parse(doc.OuterXml));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de procesos sancionatorios para desplegarlos en el buscador de SAFA.
        /// </summary>
        /// <param name="procesoSancionId">Listado de procesos sancionatorios.</param>
        /// <returns></returns>
        public IList<DatoProcesoSancion> ListarProcesoSancionBuscadorSafaByProcesoSancionId(IEnumerable<int> procesoSancionId)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_ListarProcesoSancionBuscadorSafa_2(string.Join(",", procesoSancionId)).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return new List<DatoProcesoSancion>();
                doc.LoadXml(csql);
                return MapearListadoObjeto(XDocument.Parse(doc.OuterXml));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de bifurcar un procedimiento sancionatorio y generar uno nuevo de tipo de programa de cumplimiento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="expediente">Expediente del nuevo proceso sancionatorio.</param>
        /// <param name="hechos">Listado de hechos.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        public Proceso BifurcarProcesoSancionatorio(int procesoSancionId, string expediente, string hechos, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var respuesta = ctx.SPI_BifurcarProcesoSancion(procesoSancionId, expediente, hechos, usuarioId).SingleOrDefault();
                    if (respuesta == null)
                        return null;
                    return new Proceso
                    {
                        Respuesta = (respuesta.Estado == 1),
                        Mensaje = respuesta.Mensaje
                    };
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un objeto ProcesosSancion, adecuado para ser utilizado por el sistema PdC.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public ProcesoSancionPdC GetProcesoSancionByIdForPdC(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    // Se obtiene el dato
                    string resultadoProcedimiento = ctx.SPS_ProcesoSancionSistemaPdC(id).FirstOrDefault();

                    // Resultado a obtener.
                    DataTransferObject.Model.ProcesoSancionPdC resultado = null;

                    // Se transforman los resultados (solo si el resultado no es nulo)
                    if (resultadoProcedimiento != null)
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(DataTransferObject.Model.ProcesoSancionPdC));
                        TextReader reader = new StringReader(resultadoProcedimiento);
                        resultado = (DataTransferObject.Model.ProcesoSancionPdC)serializer.Deserialize(reader);
                    }

                    // Se restorna el resultado obtenido
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que obtiene los registros de la tabla ProcesoSancion, asociados a la persona. Si el id de la persona es nulo, no se filtra por ese dato.
        /// </summary>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <returns></returns>
        public IList<SPS_ProcesoSancionPdCByPersonaId_ResultDto> ProcesoSancionPdCByPersonaId(int? personaId = null)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    // Se obtiene el dato
                    var resultadoProcedimiento = ctx.SPS_ProcesoSancionPdCByPersonaId(personaId);

                    // Resultado a obtener
                    IList<SPS_ProcesoSancionPdCByPersonaId_ResultDto> resultado = new List<SPS_ProcesoSancionPdCByPersonaId_ResultDto>();

                    // Se obtienen los datos
                    if (resultadoProcedimiento != null)
                    {
                        resultado = resultadoProcedimiento.ToList().ToDTOs();
                    }

                    // Se restorna el resultado obtenido
                    return resultado;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que obtiene procesos sancionatorios mediante una unidad fiscalizable y exclusión de estados.
        /// </summary>
        /// <param name="unidadFiscalizableId">Identificador de la unidad fiscalizable</param>
        /// <param name="lstEstadosExcluidos">Colección de identificadores de estados a excluir<</param>
        /// <returns></returns>
        public IList<DatoProcesoSancion> GetProcesoSancionByUnidadFiscalizable(int unidadFiscalizableId, List<byte> lstEstadosExcluidos)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from p in ctx.ProcesoSancion

                            join pu in ctx.ProcesoSancionUnidadFiscalizable on p.ProcesoSancionId equals pu.ProcesoSancionId
                            join pe in ctx.ProcesoSancionEstado on p.ProcesoSancionEstadoId equals pe.ProcesoSancionEstadoId
                            join pi in ctx.ProcesoSancionInstructor on p.ProcesoSancionId equals pi.ProcesoSancionId
                            where p.EstadoRegistroId
                            && pe.EstadoRegistroId
                            && pu.UnidadFiscalizableId == unidadFiscalizableId
                            && !lstEstadosExcluidos.Contains(p.ProcesoSancionEstadoId)
                            select new DatoProcesoSancion
                            {
                                ProcesoSancion = new DataTransferObject.Model.ProcesoSancion
                                {
                                    ProcesoSancionId = p.ProcesoSancionId,
                                    ProcesoPublico = p.ProcesoPublico,
                                    FechaRegistro = p.FechaRegistro,
                                    Expediente = p.Expediente
                                },
                                Estado = new Estado()
                                {
                                    EstadoId = p.ProcesoSancionEstadoId,
                                    Nombre = pe.GlosaEstado
                                },
                                EncargadoSancion = new Encargado()// ...Sancion o ...Fiscalía
                                {
                                    TitularId = pi.InstructorId,
                                    SuplenteId = pi.InstructorSuplenteId,
                                    TecnicoId = pi.TecnicoId
                                }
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

        #region MapearObjeto
        private DatoProcesoSancion MapearObjeto(XDocument xDocument)
        {
            try
            {
                return (from x in xDocument.Elements("ProcesoSancion")
                        select new DatoProcesoSancion
                        {
                            ProcesoSancion = ObtenerInformacion(x), // Se obtiene la información básica del proceso sancionatorio.
                            Estado = ObtenerEstado(x.Descendants("Estado").LastOrDefault()), // Se obtiene el estado del proceso sancionatorio.
                            EncargadoSancion = ObtenerEncargadoSancion(x.Descendants("EncargadosSancion").FirstOrDefault()), // Se obtienen los encargados de sacnión del proceso sancionatorio.
                            EncargadoFiscalia = ObtenerEncargadoFiscalia(x.Descendants("EncargadosFiscalia").FirstOrDefault()), // Se obtienen los encargados de fiscalía del proceso sancionatorio.
                            Personas = ObtenerPersonas(x.Descendants("Personas").FirstOrDefault()), // Se obtienen los titulares asociados al proceso sancionatorio.
                            UnidadesFiscalizables = ObtenerUnidadesFiscalizables(x.Descendants("UnidadesFiscalizables").FirstOrDefault()), // Se obtienen las unidades fiscalizables asociadas al proceso sancionatorio.
                            Documentos = ObtenerDocumentos(x.Descendants("Documentos").FirstOrDefault()), // Se obtienen los documentos del proceso sancionatorio.
                            Hechos = ObtenerHechos(x.Descendants("Infracciones").FirstOrDefault()), // Se obtienen las infracciones descritas del proceso sancionatorio.
                            Bitacoras = ObtenerBitacoras(x.Descendants("Bitacora").FirstOrDefault()), // Se obtienen las unidades fiscalizables asociadas al proceso sancionatorio.
                            Antecedentes = ObtenerAntecedentes(x.Descendants("Antecedentes").FirstOrDefault()), // Se obtienen antecedentes asociados al proceso sancionatorio.
                        }).SingleOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private IList<DatoProcesoSancion> MapearListadoObjeto(XDocument xDocument)
        {
            try
            {
                return (from x in xDocument.Elements("ProcesoSancionCollection").Elements("ProcesoSancion")
                        select new DatoProcesoSancion
                        {
                            ProcesoSancion = ObtenerInformacion(x), // Se obtiene la información básica del proceso sancionatorio.
                            Estado = ObtenerEstado(x.Descendants("Estado").LastOrDefault()), // Se obtiene el estado del proceso sancionatorio.
                            EncargadoSancion = ObtenerEncargadoSancion(x.Descendants("EncargadosSancion").FirstOrDefault()), // Se obtienen los encargados de sacnión del proceso sancionatorio.
                            EncargadoFiscalia = ObtenerEncargadoFiscalia(x.Descendants("EncargadosFiscalia").FirstOrDefault()), // Se obtienen los encargados de fiscalía del proceso sancionatorio.
                            Personas = ObtenerPersonas(x.Descendants("Personas").FirstOrDefault()), // Se obtienen los titulares asociados al proceso sancionatorio.
                            UnidadesFiscalizables = ObtenerUnidadesFiscalizables(x.Descendants("UnidadFiscalizable").FirstOrDefault()), // Se obtienen las unidades fiscalizables asociadas al proceso sancionatorio.
                            Documentos = ObtenerDocumentos(x.Descendants("Documentos").FirstOrDefault()), // Se obtienen los documentos del proceso sancionatorio.
                            Antecedentes = ObtenerAntecedentes(x.Descendants("Antecedentes").FirstOrDefault()), // Se obtienen antecedentes asociados al proceso sancionatorio.
                        }).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private DataTransferObject.Model.ProcesoSancion ObtenerInformacion(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new DataTransferObject.Model.ProcesoSancion
                {
                    ProcesoSancionId = Convert.ToInt32(Xml.GetValorElemento(xElement, "ProcesoSancionId")),
                    Expediente = Xml.GetValorElemento(xElement, "Expediente"),
                    FechaInicio = Convert.ToDateTime(Xml.GetValorElemento(xElement, "FechaInicio")),
                    FechaRegistro = Convert.ToDateTime(Xml.GetValorElemento(xElement, "FechaRegistro")),
                    FechaTermino = Functions.GetValorDateTime(Xml.GetValorElemento(xElement, "FechaTermino")),
                    MultaTotalUta = Xml.GetValorElemento(xElement, "MultaTotalUta"),
                    ProgramaCumplimiento = Convert.ToBoolean(Xml.GetValorElemento(xElement, "ProgramaCumplimiento")),
                    ProcesoPublico = Convert.ToBoolean(Xml.GetValorElemento(xElement, "ProcesoPublico")),
                    UsuarioId = Convert.ToInt32(Xml.GetValorElemento(xElement, "UsuarioId")),
                    Estado = ObtenerEstado(xElement.Descendants("Estado").LastOrDefault())
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private Estado ObtenerEstado(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new Estado
                {
                    EstadoId = Convert.ToByte(Xml.GetValorElemento(xElement, "EstadoId")), // Se obtiene el identificador del estado del proceso sancionatorio.
                    Nombre = Xml.GetValorElemento(xElement, "GlosaEstado") // Se obtiene el nombre del estado del proceso sancionatorio.
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private Encargado ObtenerEncargadoSancion(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new Encargado
                {
                    EncargadoId = Convert.ToInt32(Xml.GetValorElemento(xElement, "EncargadoId")), // Se obtiene el identificador del encargado.
                    FechaRegistro = Convert.ToDateTime(Xml.GetValorElemento(xElement, "FechaRegistro")), // Se obtiene la fecha de asignación de los encargados.
                    TitularId = Functions.GetValorInt(Xml.GetValorElemento(xElement, "TitularId")), // Se obtiene el identificador del instructor titular.
                    Titular = Functions.CambiarPrimeraLetraMayusculaPorPalabra(Xml.GetValorElemento(xElement, "Titular")), // Se obtiene el nombre del intructor titular.
                    SuplenteId = Functions.GetValorInt(Xml.GetValorElemento(xElement, "SuplenteId")), // Se obtiene el identificador del instructor suplente.
                    Suplente = Functions.CambiarPrimeraLetraMayusculaPorPalabra(Xml.GetValorElemento(xElement, "Suplente")), // Se obtiene el nombre del instructor suplente.
                    TecnicoId = Functions.GetValorInt(Xml.GetValorElemento(xElement, "TecnicoId")), // Se obtiene el identificador del técnico.
                    Tecnico = Functions.CambiarPrimeraLetraMayusculaPorPalabra(Xml.GetValorElemento(xElement, "Tecnico")) // Se obtiene el nombre del técnico.
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private Encargado ObtenerEncargadoFiscalia(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new Encargado
                {
                    EncargadoId = Convert.ToInt32(Xml.GetValorElemento(xElement, "EncargadoId")), // Se obtiene el identificador del encargado.
                    FechaRegistro = Convert.ToDateTime(Xml.GetValorElemento(xElement, "FechaRegistro")), // Se obtiene la fecha de asignación de los encargados.
                    TitularId = Functions.GetValorInt(Xml.GetValorElemento(xElement, "TitularId")), // Se obtiene el identificador del instructor titular.
                    Titular = Functions.CambiarPrimeraLetraMayusculaPorPalabra(Xml.GetValorElemento(xElement, "Titular")), // Se obtiene el nombre del intructor titular.
                    SuplenteId = Functions.GetValorInt(Xml.GetValorElemento(xElement, "SuplenteId")), // Se obtiene el identificador del instructor suplente.
                    Suplente = Functions.CambiarPrimeraLetraMayusculaPorPalabra(Xml.GetValorElemento(xElement, "Suplente")), // Se obtiene el nombre del instructor suplente.
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<Documento> ObtenerDocumentos(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<Documento>();
                return (from i in xElement.Elements("Item")
                        select new Documento
                        {
                            DocumentoId = Convert.ToInt32(Xml.GetValorElemento(i, "DocumentoId")), // Se obtiene el identificador del documento.
                            TipoDocumentoId = Convert.ToByte(Xml.GetValorElemento(i, "TipoDocumento", "TipoDocumentoId")), // Se obtiene el identificador del tipo de documento.
                            TipoDocumento = Xml.GetValorElemento(i, "TipoDocumento", "GlosaTipoDocumento"), // Se obtiene el nombre del tipo de documento.
                            Orden = Convert.ToInt32(Xml.GetValorElemento(i, "Orden")), // Se obtiene el orden del documento.
                            FechaDocumento = Convert.ToDateTime(Xml.GetValorElemento(i, "FechaDocumento")), // Se obtiene la fecha del documento.
                            Nombre = Xml.GetValorElemento(i, "Nombre"), // Se obtiene el nombre del documento.
                            Numero = Functions.GetValorShort(Xml.GetValorElemento(i, "Numero")), // Se obtiene el número del documento.
                            Año = Functions.GetValorShort(Xml.GetValorElemento(i, "Año")), // Se obtiene el año del documento.
                            Reservado = Convert.ToBoolean(Xml.GetValorElemento(i, "Reservado")), // Se obtiene el flag que indica si el documento es de carácter reservado.
                            ProcesoPublico = Convert.ToBoolean(Xml.GetValorElemento(i, "ProcesoPublico")), // Se obtiene el flag que indica si el documento está publicado en SNIFA.
                            UsuarioId = Convert.ToInt32(Xml.GetValorElemento(i, "UsuarioId")), // Se obtiene el identificador del usuario.
                            Usuario = Xml.GetValorElemento(i, "Usuario") // Se obtiene el nombre de usuario que generó el documento.
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<Hecho> ObtenerHechos(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<Hecho>();
                return (from i in xElement.Elements("Item")
                        select new Hecho
                        {
                            HechoId = Convert.ToInt32(Xml.GetValorElemento(i, "HechoId")), // Se obtiene el identificador del hecho.
                            ProcesoSancionHechoId = Convert.ToInt32(Xml.GetValorElemento(i, "HechoId")), // Se obtiene el identificador del hecho.
                            TipoHechoId = Functions.GetValorByte(Xml.GetValorElemento(i, "TipoHechoId")), // Se obtiene el identificador del tipo de hecho.
                            Infraccion = new DataTransferObject.Model.Infraccion
                            {
                                InfraccionId = Functions.GetValorByte(Xml.GetValorElemento(i, "Infraccion", "InfraccionId")), // Se obtiene el identificador de la infracción.
                                Nombre = Xml.GetValorElemento(i, "Infraccion", "GlosaInfraccion") // Se obtiene la glosa de la infracción.
                            },
                            ClasificacionInfraccion = new DataTransferObject.Model.ClasificacionInfraccion
                            {
                                ClasificacionInfraccionId = Functions.GetValorByte(Xml.GetValorElemento(i, "ClasificacionInfraccion", "ClasificacionInfraccionId")), // Se obtiene el identificador de la clasificación de la infracción.
                                Nombre = Xml.GetValorElemento(i, "ClasificacionInfraccion", "GlosaClasificacionInfraccion"), // Se obtiene la glosa de la clasificación de la infracción.
                                CategoriaClasificacionInfraccion = new DataTransferObject.Model.CategoriaClasificacionInfraccion
                                {
                                    CategoriaClasificacionInfraccionId = Functions.GetValorByte(Xml.GetValorElemento(i, "ClasificacionInfraccion", "CategoriaClasificacionInfraccion", "CategoriaClasificacionInfraccionId")), // Se obtiene el identificador de la categoría de la clasificación de la infracción.
                                    Nombre = Xml.GetValorElemento(i, "ClasificacionInfraccion", "CategoriaClasificacionInfraccion", "GlosaCategoria") // Se obtiene la glosa de la categoría de la clasificación de la infracción.
                                }
                            },
                            Sancion = new DataTransferObject.Model.Sancion
                            {
                                SancionId = Functions.GetValorByte(Xml.GetValorElemento(i, "Sancion", "SancionId")), // Se obtiene el identificador de la sanción.
                                Nombre = Xml.GetValorElemento(i, "Sancion", "GlosaSancion"), // Se obtiene la glosa de la sanción.
                                DetalleSancion = Xml.GetValorElemento(i, "Sancion", "DetalleSancion"), // Se obtiene el detalle de la sanción.
                            },
                            Numero = Convert.ToByte(Xml.GetValorElemento(i, "Numero")), // Se obtiene el número del hecho infraccional.
                            Detalle = Xml.GetValorElemento(i, "Detalle"), // Se obtiene el detalle del hecho.
                            UsuarioId = Convert.ToInt32(Xml.GetValorElemento(i, "UsuarioId")), // Se obtiene el identificador del usuario.
                            CuerposReceptores = ObtenerCuerposReceptores(i.Descendants("CuerpoReceptor").FirstOrDefault()), // Se obtienen los cuerpos receptores asociados al hecho infraccional.
                            InstrumentosSma = ObtenerInstrumentos(i.Descendants("Instrumentos").FirstOrDefault()) // Se obtienen los instrumentos asociados al hecho infraccional.
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private CuerpoReceptor ObtenerCuerposReceptores(XElement xElement)
        {
            try
            {
                var cuerpoReceptor = new CuerpoReceptor() { MateriaAmbientalReceptor = new List<MateriaAmbientalReceptor>() };
                if (xElement == null)
                    return cuerpoReceptor;
                cuerpoReceptor.MateriaAmbientalReceptor.AddRange((from i in xElement.Elements("Item")
                                                                  select new MateriaAmbientalReceptor
                                                                  {
                                                                      MateriaAmbientalReceptorId = Convert.ToInt32(Xml.GetValorElemento(i, "MateriaAmbientalReceptorId")), // Se obtiene el identificador del cuerpo receptor.
                                                                      Nombre = Xml.GetValorElemento(i, "GlosaMateriaReceptor") // Se obtiene el nombre del cuerpo receptor.
                                                                  }).ToList());
                return cuerpoReceptor;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private InstrumentosSma ObtenerInstrumentos(XElement xElement)
        {
            var instrumentoSma = new InstrumentosSma() { Instrumento = new List<DataTransferObject.Model.Instrumento>() };
            if (xElement == null)
                return instrumentoSma;
            instrumentoSma.Instrumento.AddRange((from i in xElement.Elements("Item")
                                                 select new DataTransferObject.Model.Instrumento
                                                 {
                                                     InstrumentoSmaId = Convert.ToInt32(Xml.GetValorElemento(i, "InstrumentoSmaId")),
                                                     SiglaInstrumento = Xml.GetValorElemento(i, "SiglaInstrumento"),
                                                     TipoInstrumentoId = Convert.ToInt32(Xml.GetValorElemento(i, "TipoInstrumentoId")),
                                                     TipoInstrumento = Xml.GetValorElemento(i, "TipoInstrumento"),
                                                     IdSea = Functions.GetValorLong(Xml.GetValorElemento(i, "IdSea")),
                                                     Numero = Xml.GetValorElemento(i, "Numero"),
                                                     Año = Functions.GetValorInt(Xml.GetValorElemento(i, "Año")),
                                                     Nombre = Xml.GetValorElemento(i, "Nombre")
                                                 }
                ).ToList());
            return instrumentoSma;
        }

        private List<DataTransferObject.Model.Persona> ObtenerPersonas(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<DataTransferObject.Model.Persona>();
                return (from i in xElement.Elements("Item")
                        select new DataTransferObject.Model.Persona
                        {
                            PersonaId = Convert.ToInt32(Xml.GetValorElemento(i, "PersonaId")), // Se obtiene el identificador de la persona.
                            Rut = Xml.GetValorElemento(i, "Rut"), // Se obtiene el rut de la persona.
                            Nombre = Xml.GetValorElemento(i, "Nombre"), // Se obtiene el nombre de la persona.
                            TipoPersona = Xml.GetValorElemento(i, "TipoPersona"), // Se obtiene el tipo de persona.
                            SectorPersona = ObtenerSectorPersona(i.Descendants("SectorPersona").FirstOrDefault()), // Se obtiene el sector de la persona.
                            TipoPersonaTamano = ObtenerTipoPersonaTamano(i.Descendants("TipoPersonaTamano").FirstOrDefault()), // Se obtiene del tamaño de la persona.
                            PersonaActividadEconomica = ObtenerActividadEconomica(i.Descendants("PersonaActividadEconomica").FirstOrDefault()), // Se obtienen las actividades económicas de la persona.
                            RepresentantesLegales = ObtenerRepresentantesLegales(i.Descendants("RepresentantesLegales").FirstOrDefault()), // Se obtienen los representantes legales del titular
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private TipoPersonaTamano ObtenerTipoPersonaTamano(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new TipoPersonaTamano
                {
                    TipoPersonaTamanoId = Convert.ToByte(Xml.GetValorElemento(xElement, "TipoPersonaTamanoId")), // Se obtiene el identificador del tamaño de la persona.
                    Nombre = Xml.GetValorElemento(xElement, "Tamano") // Se obtiene el nombre ddel tamaño de la persona.
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private SectorPersona ObtenerSectorPersona(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new SectorPersona
                {
                    SectorPersonaId = Convert.ToByte(Xml.GetValorElemento(xElement, "SectorPersonaId")), // Se obtiene el identificador del sector de la persona.
                    Nombre = Xml.GetValorElemento(xElement, "Nombre") // Se obtiene el nombre del sector de la persona.
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private PersonaActividadEconomica ObtenerActividadEconomica(XElement xElement)
        {
            try
            {
                var personaActividadEconomica = new PersonaActividadEconomica() { ActividadEconomicaSubCategoria = new List<ActividadEconomicaSubCategoria>() };
                if (xElement == null)
                    return personaActividadEconomica;
                personaActividadEconomica.ActividadEconomicaSubCategoria.AddRange((from i in xElement.Elements("Item")
                                                                                   select new ActividadEconomicaSubCategoria
                                                                                   {
                                                                                       ActividadEconomicaSubCategoriaId = Convert.ToByte(Xml.GetValorElemento(i, "ActividadEconomicaSubCategoriaId")), // Se obtiene el identificador de la subcategoría económica.
                                                                                       Nombre = Xml.GetValorElemento(i, "ActividadEconomicaSubCategoriaGlosa") // Se obtiene el nombre de la subcategoría económica.
                                                                                   }).ToList());
                return personaActividadEconomica;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<DataTransferObject.Model.UnidadFiscalizable> ObtenerUnidadesFiscalizables(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<DataTransferObject.Model.UnidadFiscalizable>();
                return (from i in xElement.Elements("Item")
                        select new DataTransferObject.Model.UnidadFiscalizable
                        {
                            UnidadFiscalizableId = Convert.ToInt32(Xml.GetValorElemento(i, "UnidadFiscalizableId")), // Se obtiene el identificador de la unidad fiscalizable.
                            Nombre = (Xml.GetValorElemento(i, "Nombre")), // Se obtiene el nombre de la unidad fiscalizable.
                            Latitud = Xml.GetValorElemento(i, "Coordenadas", "Latitud"), // Se obtiene la latitud de la dirección asociada a la unidad fiscalizable.
                            Longitud = Xml.GetValorElemento(i, "Coordenadas", "Longitud"), // Se obtiene la longitud de la dirección asoicada a la unidad fiscalizable.
                            ComunaId = Functions.GetValorInt((Xml.GetValorElemento(i, "ComunaId"))), // Se obtiene el identificador de la comuna asociada a la unidad fiscalizable.
                            Comuna = Xml.GetValorElemento(i, "NombreComuna"), // Se obtiene el nombre de la comuna asociada a la unidad fiscalizable.
                            Region = Xml.GetValorElemento(i, "NombreRegion") // Se obtiene el nombre de la región asociada a la unidad fiscalizable.
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<Bitacora> ObtenerBitacoras(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<Bitacora>();
                return (from i in xElement.Elements("Item")
                        select new Bitacora
                        {
                            BitacoraId = Convert.ToInt32(Xml.GetValorElemento(i, "BitacoraId")), // Se obtiene el identificador de la bitácora.
                            Fecha = Convert.ToDateTime(Xml.GetValorElemento(i, "Fecha")), // Se obtiene la fecha de registro de la bitácora.
                            Titulo = Xml.GetValorElemento(i, "Titulo"), // Se obtiene el titulo de la bitácora.
                            Detalle = Xml.GetValorElemento(i, "Detalle"), // Se obtiene el detalle de la bitácora.
                            Hito = Convert.ToBoolean(Xml.GetValorElemento(i, "Hito")), // Se obtiene el flag que indica si la bitácora es un hito del sancionatorio.
                            Usuario = Xml.GetValorElemento(i, "Usuario"), // Se obtiene el nombre del usuario que realizó la bitácora.
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<Antecedente> ObtenerAntecedentes(XElement xElement)
        {
            if (xElement == null)
                return new List<Antecedente>();
            return (from i in xElement.Elements("Item")
                    select new Antecedente
                    {
                        AntecedenteId = Convert.ToInt32(Xml.GetValorElemento(i, "AntecedenteId")),
                        Tipo = Xml.GetValorElemento(i, "Tipo"),
                        Expediente = Xml.GetValorElemento(i, "Expediente"),
                        Detalle = Xml.GetValorElemento(i, "Detalle"),
                        Nombre = Xml.GetValorElemento(i, "Nombre"),
                        Estado = Xml.GetValorElemento(i, "Estado"),
                        Instrumento = Xml.GetValorElemento(i, "Instrumento"),
                        UnidadFiscalizable = Xml.GetValorElemento(i, "UnidadFiscalizable"),
                        FechaRegistro = Convert.ToDateTime(Xml.GetValorElemento(i, "FechaRegistro")),
                        ProcesoPublico = Convert.ToBoolean(Xml.GetValorElemento(i, "ProcesoPublico"))
                    }
                   ).ToList();
        }

        private RepresentantesLegales ObtenerRepresentantesLegales(XElement xElement)
        {
            try
            {
                var representantesLegales = new RepresentantesLegales() { RepresentanteLegal = new List<RepresentanteLegal>() };
                if (xElement == null)
                    return representantesLegales;
                representantesLegales.RepresentanteLegal.AddRange((from i in xElement.Elements("Item")
                                                                   select new RepresentanteLegal
                                                                   {
                                                                       PersonaId = Convert.ToInt32(Xml.GetValorElemento(i, "PersonaId")), // Se obtiene el identificador del representante legal.
                                                                       Rut = Xml.GetValorElemento(i, "Rut"), // Se obtiene el rut del representante legal.
                                                                       Nombre = Xml.GetValorElemento(i, "Nombre"), // Se obtiene el nombre del representante legal.
                                                                       TipoPersona = Xml.GetValorElemento(i, "TipoPersona"), // Se obtiene el tipo de persona del representante legal.
                                                                   }).ToList());
                return representantesLegales;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

    }
}