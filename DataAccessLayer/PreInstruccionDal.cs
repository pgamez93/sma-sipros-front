using System;
using System.Xml;
using System.Linq;
using System.Xml.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using DataTransferObject.General;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccion.
    /// </summary>
    public class PreInstruccionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccion.Any(f => f.PreInstruccionId == id && f.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public PreInstruccionDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccion.SingleOrDefault(p => p.PreInstruccionId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccion.
        /// </summary>
        /// <param name="preInstruccionDto">Objeto PreInstruccionDto.</param>
        /// <returns></returns>
        public PreInstruccionDto Add(PreInstruccionDto preInstruccionDto)
        {
            try
            {
                var preInstruccion = preInstruccionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccion.Add(preInstruccion);
                    ctx.SaveChanges();
                }
                return preInstruccion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccion.
        /// </summary>
        /// <param name="preInstruccionDto">Objeto PreInstruccionDto.</param>
        /// <returns></returns>
        public PreInstruccionDto Update(PreInstruccionDto preInstruccionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de crear una pre-instruccionón asociada un listado de unidades fiscalizables y antecedentes determinao.
        /// </summary>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identificador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        /// <param name="denuncia">Listado de denuncias.</param>
        /// <param name="procesoFiscalizacion">Listado de procesos de fiscalización.</param>
        /// <param name="medidaProvisional">Listado de medidas provisionales.</param>
        /// <param name="reporteSeguimiento">Listado de reportes de seguimiento.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        public Proceso CrearPreInstruccion(int? instructorId, int? suplenteId, int? tecnicoId, string denuncia, string procesoFiscalizacion, string medidaProvisional, string requerimientoIngreso, string reporteSeguimiento, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var respuesta = ctx.SPI_CrearPreInstruccion(instructorId, suplenteId, tecnicoId, denuncia, procesoFiscalizacion, medidaProvisional, requerimientoIngreso, reporteSeguimiento, usuarioId).SingleOrDefault();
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
        /// Función que se encarga de generar pre-instrucciones de un listado determinado de procesos de fiscalización.
        /// </summary>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identificador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        /// <param name="procesoFiscalizacion">Listado de procesos de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        public Proceso GenerarPreInstruccionMasivo(int? instructorId, int? suplenteId, int? tecnicoId, string procesoFiscalizacion, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var respuesta = ctx.SPI_PreInstruccionMasivo(instructorId, suplenteId, tecnicoId, procesoFiscalizacion, usuarioId).SingleOrDefault();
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
        /// Función que retorna el resumen completo de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        public DatoPreInstruccion Resumen(int id)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_PreInstruccionLiviano(id).SingleOrDefault();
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
        /// Función que retorna el resumen completo de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public DatoPreInstruccion ResumenCompleto(int id)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_PreInstruccion(id).SingleOrDefault();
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
        /// Función que retorna un listado de registros de pre-instrucción filtrados a través de un buscador.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="nombreUnidadFiscalizable">Nombre de la unidad fiscalizable.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="listadoEstado">Listado de estados filtrados.</param>
        /// <param name="listadoInstrumento">Listado de instrumentos filtrados.</param>
        /// <param name="expediente">Expediente de Fiscalización.</param>
        /// <returns></returns>
        public IList<DatoPreInstruccion> BuscarPreInstruccion(int? preInstruccionId, int? unidadFiscalizableId, string nombreUnidadFiscalizable, string listadoRegion, string listadoComuna, string listadoEstado, string listadoInstrumento, string expediente)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                string sql = String.Format("EXEC [Sipros].[dbo].[SPS_BuscarPreInstruccion] {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}",
                    (preInstruccionId != null) ? String.Format("{0}", preInstruccionId) : "NULL",
                    (unidadFiscalizableId != null) ? String.Format("{0}", unidadFiscalizableId) : "NULL",
                    !string.IsNullOrEmpty(nombreUnidadFiscalizable) ? String.Format("'{0}'", nombreUnidadFiscalizable) : "NULL",
                    !string.IsNullOrEmpty(listadoRegion) ? String.Format("'{0}'", listadoRegion) : "NULL",
                    !string.IsNullOrEmpty(listadoComuna) ? String.Format("'{0}'", listadoComuna) : "NULL",
                    !string.IsNullOrEmpty(listadoEstado) ? String.Format("'{0}'", listadoEstado) : "NULL",
                    !string.IsNullOrEmpty(listadoInstrumento) ? String.Format("'{0}'", listadoInstrumento) : "NULL",
                    !string.IsNullOrEmpty(expediente) ? String.Format("'{0}'", expediente) : "NULL");
                using (var ctx = new SiprosEntities())
                    csql = ctx.Database.SqlQuery<String>(sql).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return new List<DatoPreInstruccion>();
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
        /// Función que retorna un listado histórico de estados de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public IList<SPS_PreInstruccionHistorialEstado_ResultDto> ListadoHistoricoEstado(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_PreInstruccionHistorialEstado(id).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de pre-instrucciones que se pueden agrupar a través de una palabra clave que se puedan agrupar.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <param name="preinstruccionId">Identificadores de pre-instrucción que no serán considerados en la búsqueda.</param>
        /// <returns></returns>
        public IList<DatoPreInstruccion> ListadoBuscadorAgrupacion(string textoBuscador, string preinstruccionId)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_AgruparPreInstruccion(textoBuscador, preinstruccionId).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return new List<DatoPreInstruccion>();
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
        /// Función que retorna un listado de pre-instrucciones a través de una palabra clave para poder realizar acciones masivas.
        /// </summary>
        /// <param name="busquedaPorId">Booleano que indica si se busca por identificador o por palabra clave.</param>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <param name="preinstruccionId">Identificadores de pre-instrucción que no serán considerados en la búsqueda.</param>
        /// <returns></returns>
        public IList<DatoPreInstruccion> ListadoBuscadorPropuestaMasiva(bool busquedaPorId, string textoBuscador, string preinstruccionId)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_BuscarPreInstruccionPropuestaMasiva(busquedaPorId, textoBuscador, preinstruccionId).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return new List<DatoPreInstruccion>();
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
        /// Función que retorna un listado de pre-instrucciones asociadas a un usuario determinado.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        public IList<SPS_PreInstruccionAsignado_ResultDto> ListadoPreInstruccionAsignado(int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                    return ctx.SPS_PreInstruccionAsignado(usuarioId).ToList().ToDTOs();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de los procesos de fiscalización que han sido devueltos a DFZ.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de una pre-instrucción.</param>
        /// <returns></returns>
        public IList<SPS_PreInstruccionDevolucion_ResultDto> ListadoDevolucionProcesoFiscalizacion(int preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                    return ctx.SPS_PreInstruccionDevolucion(preInstruccionId).ToList().ToDTOs();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de procesos de fiscalización asociadas a un listado de pre-instrucciones.
        /// </summary>
        /// <param name="preInstruccionId">Identificadores de pre-instrucción.</param>
        /// <returns></returns>
        public IList<SPS_ProcesoFiscalizacionUnidadFiscalizable_ResultDto> ListadoProcesoFiscalizacionUnidadFiscalizable(string preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                    return ctx.SPS_ProcesoFiscalizacionUnidadFiscalizable(preInstruccionId).ToList().ToDTOs();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que obtiene pre-instrucciones mediante una unidad fiscalizable y exclusión de estados.
        /// </summary>
        /// <param name="unidadFiscalizableId">Identificador de la unidad fiscalizable</param>
        /// <param name="lstEstadosExcluidos">Colección de identificadores de estados a excluir</param>
        /// <returns></returns>
        public IList<DatoPreInstruccion> GetPreInstruccionesByUnidadFiscalizable(int unidadFiscalizableId, List<byte> lstEstadosExcluidos)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from p in ctx.PreInstruccion
                            join rel in ctx.RelPreInstruccionUnidadFiscalizable on p.PreInstruccionId equals rel.PreInstruccionId
                            join pe in ctx.PreInstruccionEstado on p.PreInstruccionEstadoId equals pe.PreInstruccionEstadoId
                            join pi in ctx.PreInstruccionInstructor on p.PreInstruccionId equals pi.PreInstruccionId
                            where p.EstadoRegistroId
                            && rel.EstadoRegistroId
                            && pi.EstadoRegistroId
                            && rel.UnidadFiscalizableId == unidadFiscalizableId
                            && !lstEstadosExcluidos.Contains(p.PreInstruccionEstadoId)
                            select new DatoPreInstruccion
                            {
                                PreInstruccion = new DataTransferObject.Model.PreInstruccion()
                                {
                                    PreInstruccionId = p.PreInstruccionId,
                                    FlujoRuido = p.FlujoRuido,
                                    ProcesoPublico = p.ProcesoPublico,
                                    FechaRegistro = p.FechaRegistro
                                },
                                Estado = new Estado()
                                {
                                    EstadoId = p.PreInstruccionEstadoId,
                                    Nombre = pe.GlosaEstado
                                },
                                Encargado = new Encargado()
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
        private DatoPreInstruccion MapearObjeto(XDocument xDocument)
        {
            try
            {
                return (from x in xDocument.Elements("PreInstruccion")
                        select new DatoPreInstruccion
                        {
                            PreInstruccion = ObtenerInformacion(x), // Se obtiene la información básica de la pre-instrucción.
                            Estado = ObtenerEstado(x.Descendants("Estado").LastOrDefault()), // Se obtiene el estado de la pre-instrucción.
                            ProcesoSancion = ObtenerProcesoSancionatorio(x.Descendants("ProcesoSancion").FirstOrDefault()), // Se obtiene el proceso sancionatorio asociado a la pre-instrucción.
                            Encargado = ObtenerEncargado(x.Descendants("Encargados").FirstOrDefault()), // Se obtienen los encargados de la pre-instrucción.
                            Documentos = ObtenerDocumentos(x.Descendants("Documentos").FirstOrDefault()), // Se obtienen los documentos de la pre-instrucción.
                            Hechos = ObtenerHechos(x.Descendants("Infracciones").FirstOrDefault()), // Se obtienen las infracciones descritas de la pre-instrucción.
                            Personas = ObtenerPersonas(x.Descendants("Personas").FirstOrDefault()), // Se obtienen los titulares asociados a la pre-instrucción.
                            UnidadesFiscalizables = ObtenerUnidadesFiscalizables(x.Descendants("UnidadesFiscalizables").FirstOrDefault()), // Se obtienen las unidades fiscalizables asociadas a la pre-instrucción.
                            Bitacoras = ObtenerBitacoras(x.Descendants("Bitacora").FirstOrDefault()), // Se obtienen las unidades fiscalizables asociadas a la pre-instrucción.
                            Antecedentes = ObtenerAntecedentes(x.Descendants("Antecedentes").FirstOrDefault()), // Se obtienen antecedentes asociados a la pre-instrucción.
                        }).SingleOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private IList<DatoPreInstruccion> MapearListadoObjeto(XDocument xDocument)
        {
            return (from x in xDocument.Elements("PreInstruccionCollection").Elements("PreInstruccion")
                    select new DatoPreInstruccion
                    {
                        PreInstruccion = ObtenerInformacion(x), // Se obtiene la información básica de la pre-instrucción.
                        Estado = ObtenerEstado(x.Descendants("Estado").LastOrDefault()), // Se obtiene el estado de la pre-instrucción.
                        Encargado = ObtenerEncargado(x.Descendants("Encargados").FirstOrDefault()), // Se obtienen los encargados de la pre-instrucción.
                        Personas = ObtenerPersonas(x.Descendants("Personas").FirstOrDefault()), // Se obtienen los titulares asociados a la pre-instrucción.
                        UnidadesFiscalizables = ObtenerUnidadesFiscalizables(x.Descendants("UnidadesFiscalizables").FirstOrDefault()), // Se obtienen las unidades fiscalizables asociadas a la pre-instrucción.
                        Antecedentes = ObtenerAntecedentes(x.Descendants("Antecedentes").FirstOrDefault()), // Se obtienen antecedentes asociados a la pre-instrucción.
                    }).ToList();
        }

        private DataTransferObject.Model.PreInstruccion ObtenerInformacion(XElement xElement)
        {
            if (xElement == null)
                return null;
            return new DataTransferObject.Model.PreInstruccion
            {
                PreInstruccionId = Convert.ToInt32(Xml.GetValorElemento(xElement, "PreInstruccionId")),
                FlujoRuido = Convert.ToBoolean(Xml.GetValorElemento(xElement, "FlujoRuido")),
                FechaRegistro = Convert.ToDateTime(Xml.GetValorElemento(xElement, "FechaRegistro")),
                ProcesoPublico = Convert.ToBoolean(Xml.GetValorElemento(xElement, "ProcesoPublico")),
                UsuarioId = Convert.ToInt32(Xml.GetValorElemento(xElement, "UsuarioId"))
            };
        }

        private Estado ObtenerEstado(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new Estado
                {
                    EstadoId = Convert.ToByte(Xml.GetValorElemento(xElement, "EstadoId")), // Se obtiene el identificador del estado la pre-instrucción.
                    Nombre = Xml.GetValorElemento(xElement, "GlosaEstado") // Se obtiene el nombre del estado de la pre-instrucción.
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private DataTransferObject.Model.ProcesoSancion ObtenerProcesoSancionatorio(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new DataTransferObject.Model.ProcesoSancion
                {
                    ProcesoSancionId = Convert.ToInt32(Xml.GetValorElemento(xElement, "ProcesoSancionId")), // Se obtiene el identificador del sancionatorio asociado a la pre-instrucción.
                    Expediente = Xml.GetValorElemento(xElement, "Expediente") // Se obtiene el expediente sancionatorio asociada a la pre-instrucción.
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private Encargado ObtenerEncargado(XElement xElement)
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
                            Orden = Convert.ToByte(Xml.GetValorElemento(i, "Orden")), // Se obtiene el orden del documento.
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
                            Numero = Convert.ToByte(Xml.GetValorElemento(i, "Numero")), // Se obtiene el número del hecho infraccional.
                            Detalle = Xml.GetValorElemento(i, "Detalle"), // Se obtiene el detalle del hecho.
                            UsuarioId = Convert.ToInt32(Xml.GetValorElemento(i, "UsuarioId")), // Se obtiene el identificador del usuario.
                            CuerposReceptores = ObtenerCuerposReceptores(i.Descendants("CuerpoReceptor").FirstOrDefault()), // Se obtienen los cuerpos receptores asociados al hecho infraccional.
                            InstrumentosSma = ObtenerInstrumentos(i) // Se obtienen los instrumentos asociados al hecho infraccional.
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
            try
            {
                var instrumentoSma = new InstrumentosSma() { Instrumento = new List<DataTransferObject.Model.Instrumento>() };
                if (xElement == null)
                    return instrumentoSma;
                instrumentoSma.Instrumento.AddRange((from i in xElement.Elements("Instrumento")
                    select new DataTransferObject.Model.Instrumento
                    {
                        InstrumentoSmaId = Convert.ToInt32(Xml.GetValorElemento(i, "InstrumentoSmaId")), // Se obtiene el identificador del instrumento.
                        SiglaInstrumento = Xml.GetValorElemento(i, "SiglaInstrumento"), // Se obtiene la sigla del tipo de instrumento.
                        TipoInstrumentoId = Convert.ToInt32(Xml.GetValorElemento(i, "TipoInstrumentoId")), // Se obtiene el identificador del tipo de instrumento.
                        TipoInstrumento = Xml.GetValorElemento(i, "TipoInstrumento"), // Se obtiene el nombre del tipo de instrumento.
                        IdSea = Functions.GetValorLong(Xml.GetValorElemento(i, "IdSea")), // Se obtiene el identificador del sea.
                        Numero = Xml.GetValorElemento(i, "Numero"), // Se obtiene el número del instrumento.
                        Año = Functions.GetValorInt(Xml.GetValorElemento(i, "Año")), // Se obtiene el año del instrumento.
                        Nombre = Xml.GetValorElemento(i, "Nombre"), // Se obtiene el nombre del instumento.
                    }
                    ).ToList());

                return instrumentoSma;
            }
            catch (Exception)
            {
                throw;
            }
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
                            TipoPersonaTamano = ObtenerTipoPersonaTamano(i), // Se obtiene del tamaño de la persona.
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
                var tipoPersonaTamanoId = Xml.GetValorElemento(xElement, "TipoPersonaTamanoId");
                if (string.IsNullOrEmpty(tipoPersonaTamanoId))
                    return null;
                return new TipoPersonaTamano
                {
                    TipoPersonaTamanoId = Convert.ToByte(tipoPersonaTamanoId), // Se obtiene el identificador del tamaño de la persona.
                    Nombre = Xml.GetValorElemento(xElement, "TipoPersonaTamanoNombre") // Se obtiene el nombre ddel tamaño de la persona.
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<UnidadFiscalizable> ObtenerUnidadesFiscalizables(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<UnidadFiscalizable>();
                return (from i in xElement.Elements("Item")
                        select new UnidadFiscalizable
                        {
                            UnidadFiscalizableId = Convert.ToInt32(Xml.GetValorElemento(i, "UnidadFiscalizableId")), // Se obtiene el identificador de la unidad fiscalizable.
                            Nombre = Xml.GetValorElemento(i, "Nombre"), // Se obtiene el nombre de la unidad fiscalizable.
                            Latitud = Xml.GetValorElemento(i, "Latitud"), // Se obtiene la latitud de la dirección asociada a la unidad fiscalizable.
                            Longitud = Xml.GetValorElemento(i, "Longitud"), // Se obtiene la longitud de la dirección asoicada a la unidad fiscalizable.
                            ComunaId = Functions.GetValorInt((Xml.GetValorElemento(i, "ComunaId"))), // Se obtiene el identificador de la comuna asociada a la unidad fiscalizable.
                            Comuna = Xml.GetValorElemento(i, "ComunaNombre"), // Se obtiene el nombre de la comuna asociada a la unidad fiscalizable.
                            Region = Xml.GetValorElemento(i, "RegionNombre") // Se obtiene el nombre de la región asociada a la unidad fiscalizable.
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
                            Detalle = Xml.GetValorElemento(i, "Detalle"), // Se obtiene el detalle de la bitácora.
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
                        EstadoId = Convert.ToInt32(Xml.GetValorElemento(i, "EstadoId")),
                        Estado = Xml.GetValorElemento(i, "Estado"),
                        FechaRegistro = Convert.ToDateTime(Xml.GetValorElemento(i, "FechaRegistro")),
                        Instrumento = Xml.GetValorElemento(i, "Instrumento"),
                        UnidadFiscalizable = Xml.GetValorElemento(i, "UnidadFiscalizable")
                    }
                   ).ToList();
        }
        #endregion
    }
}