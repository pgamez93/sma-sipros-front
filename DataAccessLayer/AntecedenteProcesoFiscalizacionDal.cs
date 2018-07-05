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
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla AntecedenteProcesoFiscalizacion.
    /// </summary>
    public class AntecedenteProcesoFiscalizacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.AntecedenteProcesoFiscalizacion.Any(a => a.ProcesoFiscalizacionId == id && a.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla AntecedenteProcesoFiscalizacion.</param>
        /// <returns></returns>
        public AntecedenteProcesoFiscalizacionDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.AntecedenteProcesoFiscalizacion.SingleOrDefault(i => i.AntecedenteProcesoFiscalizacionId == id && i.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        public AntecedenteProcesoFiscalizacionDto GetByProcesoFiscalizacionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.AntecedenteProcesoFiscalizacion.SingleOrDefault(i => i.ProcesoFiscalizacionId == id && i.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="antecedenteProcesoFiscalizacionDto">Objeto AntecedenteProcesoFiscalizacionDto.</param>
        /// <returns></returns>
        public AntecedenteProcesoFiscalizacionDto Add(AntecedenteProcesoFiscalizacionDto antecedenteProcesoFiscalizacionDto)
        {
            try
            {
                var antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.AntecedenteProcesoFiscalizacion.Add(antecedenteProcesoFiscalizacion);
                    ctx.SaveChanges();
                }
                return antecedenteProcesoFiscalizacion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="antecedenteProcesoFiscalizacionDto">Objeto AntecedenteProcesoFiscalizacionDto.</param>
        /// <returns></returns>
        public AntecedenteProcesoFiscalizacionDto Update(AntecedenteProcesoFiscalizacionDto antecedenteProcesoFiscalizacionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(antecedenteProcesoFiscalizacionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return antecedenteProcesoFiscalizacionDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de registros de procesos de fiscalización derivados a DSC filtrados a través de un buscador.
        /// </summary>
        /// <param name="nombreUnidadFiscalizable">Nombre de la unidad fiscalizable.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="fechaInicio">Fecha de inicio de derivación del informe de fiscalización.</param>
        /// <param name="fechaTermino">Fecha de término de derivación del informe de fiscalización.</param>
        /// <param name="listadoEstado">Listado de estados filtrados.</param>
        /// <param name="expediente">Expediente de Fiscalización.</param>
        /// <returns></returns>
        public IList<DatoProcesoFiscalizacion> BuscarProcesoFiscalizacion(string nombreUnidadFiscalizable, string listadoRegion, string listadoComuna, DateTime? fechaInicio, DateTime? fechaTermino, string listadoEstado, string expediente)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SiprosEntities())
                    csql = ctx.SPS_BuscarProcesoFiscalizacion(nombreUnidadFiscalizable, listadoRegion, listadoComuna, fechaInicio, fechaTermino, listadoEstado, expediente).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return new List<DatoProcesoFiscalizacion>();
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
        /// Función que se encarga de retorna uno o más procesos de fiscalización coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <returns></returns>
        public IList<SPS_AntecedenteProcesoFiscalizacion_ResultDto> ListarProcesoFiscalizacionDisponible(string textoBuscador)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_AntecedenteProcesoFiscalizacion(textoBuscador).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retorna uno o más procesos de fiscalización asociados a una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="id">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        public IList<SPS_AntecedenteProcesoFiscalizacionByUnidadFiscalizableId_ResultDto> ListarProcesoFiscalizacionByUnidadFiscalizableId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_AntecedenteProcesoFiscalizacionByUnidadFiscalizableId(id).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retorna un listado de procesos de fiscalización que no han sido considerados como antecedentes de un caso.
        /// </summary>
        /// <returns></returns>
        public IList<SPS_ProcesoFiscalizacionNoAsignado_ResultDto> ListarProcesoFiscalizacionNoAsignado()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_ProcesoFiscalizacionNoAsignado().ToList().ToDTOs();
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
        private IList<DatoProcesoFiscalizacion> MapearListadoObjeto(XDocument xDocument)
        {
            try
            {
                return (from x in xDocument.Elements("ProcesoFiscalizacionCollection").Elements("ProcesoFiscalizacion")
                        select new DatoProcesoFiscalizacion
                        {
                            ProcesoFiscalizacion = ObtenerInformacion(x), // Se obtiene la información básica del proceso de fiscalización.
                            Estado = ObtenerEstado(x), // Se obtiene el estado del proceso de fiscalización en DSC.
                            UnidadesFiscalizables = ObtenerUnidadesFiscalizables(x.Descendants("UnidadFiscalizable").FirstOrDefault()), // Se obtienen las unidades fiscalizables asociadas al proceso de fiscalización.
                            Personas = ObtenerPersonas(x.Descendants("Personas").FirstOrDefault()), // Se obtienen los titulares asociados al proceso de fiscalización.
                            ExpedienteFiscalizacion = ObtenerExpedientesFiscalizacion(x.Descendants("ExpedienteFiscalizacion").FirstOrDefault()), // Se obtienen expedientes asociados del proceso de fiscalización.
                        }).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private ProcesoFiscalizacion ObtenerInformacion(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new ProcesoFiscalizacion
                {
                    ProcesoFiscalizacionId = Convert.ToInt32(Xml.GetValorElemento(xElement, "ProcesoFiscalizacionId")), // Se obtiene el identificador del proceso de fiscalización.
                    FechaRegistro = Convert.ToDateTime(Xml.GetValorElemento(xElement, "FechaRegistro")), // Se obtiene la fecha de ingreso del proceso de fiscalización.
                    ProcesoPublico = Convert.ToBoolean(Xml.GetValorElemento(xElement, "ProcesoPublico")), // Se obtiene el flag que indica si el proceso de fiscalización está publicada en SNIFA.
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
                    Nombre = Xml.GetValorElemento(xElement, "Estado") // Se obtiene el nombre del estado de la pre-instrucción.
                };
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
                            Nombre = Xml.GetValorElemento(i, "Nombre"), // Se obtiene el nombre de la unidad fiscalizable.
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
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        private List<ExpedienteFiscalizacion> ObtenerExpedientesFiscalizacion(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<ExpedienteFiscalizacion>();
                return (from i in xElement.Elements("Item")
                        select new ExpedienteFiscalizacion
                        {
                            Expediente = Xml.GetValorElemento(i, "Expediente"), // Se obtiene el expediente del expediente de fiscalización.
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}