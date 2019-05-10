using System;
using System.Xml;
using System.Linq;
using System.Xml.Linq;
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
    /// Clase que contiene las funciones de acceso a la tabla MedidaProvisional.
    /// </summary>
    public class MedidaProvisionalDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla MedidaProvisional.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SifEntities())
                {
                    return ctx.MedidaProvisional.Any(f => f.MedidaProvisionalId == id);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla MedidaProvisional.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        public MedidaProvisionalDto GetById(int id)
        {
            try
            {
                using (var ctx = new SifEntities())
                {
                    return ctx.MedidaProvisional.SingleOrDefault(p => p.MedidaProvisionalId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el resumen completo de una medida provisional determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        public DatoMedidaProvisional ResumenCompleto(int id)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                using (var ctx = new SifEntities())
                    csql = ctx.SPS_MedidaProvisionalResumen(id).SingleOrDefault();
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
        /// Función que retorna un listado de registros de MP filtrados a través de un buscador.
        /// </summary>
        /// <param name="nombre">Nombre de la unidad fiscalizable.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="expediente">Expediente de Fiscalización.</param>
        /// <param name="expedienteProcesoSancion">Expediente de Proceso Sancion.</param>
        /// <returns></returns>
        public IList<DatoMedidaProvisional> BuscarMedidaProvisional(string nombre, string listadoRegion, string listadoComuna, string expediente, string  expedienteProcesoSancion)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                string sql = String.Format(
                    "EXEC [Sif].[dbo].[SPS_BuscarMedidaProvisional] {0}, {1}, {2}, {3}, {4}, {5}",
                    !string.IsNullOrEmpty(nombre) ? String.Format("'{0}'", nombre) : "NULL",
                    !string.IsNullOrEmpty(listadoRegion) ? String.Format("'{0}'", listadoRegion) : "NULL",
                    !string.IsNullOrEmpty(listadoComuna) ? String.Format("'{0}'", listadoComuna) : "NULL",
                    "NULL",
                    !string.IsNullOrEmpty(expediente) ? String.Format("'{0}'", expediente) : "NULL",
                    !string.IsNullOrEmpty(expedienteProcesoSancion) ? String.Format("'{0}'", expedienteProcesoSancion) : "NULL");
                using (var ctx = new SiprosEntities())
                    csql = ctx.Database.SqlQuery<String>(sql).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return new List<DatoMedidaProvisional>();
                doc.LoadXml(csql);
                return MapearListadoObjeto(XDocument.Parse(doc.OuterXml));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        #endregion

        #region MapearObjeto
        private DatoMedidaProvisional MapearObjeto(XDocument xDocument)
        {
            try
            {
                return (from x in xDocument.Elements("MedidaProvisional")
                        select new DatoMedidaProvisional
                        {
                            MedidaProvisional = ObtenerInformacion(x), // Se obtiene la información básica de la MP.    
                            Expediente = Xml.GetValorElemento(x, "Expediente"), // Se obtiene sancionatorio id
                            FechaIngreso = Convert.ToDateTime(Xml.GetValorElemento(x, "FechaInicio")),
                            FechaTermino = Convert.ToDateTime(Xml.GetValorElemento(x, "FechaTermino")),
                            FechaRenovacion = Convert.ToDateTime(Xml.GetValorElemento(x, "FechaRenovacion")),
                            Sancionatorio = Xml.GetValorElemento(x, "Sancionatorio"), // Se obtiene sancionatorio
                            SancionatorioId = Convert.ToInt32(Xml.GetValorElemento(x, "SancionatorioId")), // Se obtiene sancionatorio id
                            SancionatorioEstado = Xml.GetValorElemento(x, "SancionatorioEstado"), // Se obtiene sancionatorio id
                            Personas = ObtenerPersonas(x.Descendants("Personas").FirstOrDefault()), // Se obtienen los titulares asociados a la MP.
                            UnidadesFiscalizables = ObtenerUnidadesFiscalizables(x.Descendants("UnidadFiscalizable").FirstOrDefault()), // Se obtienen las unidades fiscalizables asociadas a la MP.                            
                            Estado = ObtenerEstado(x.Descendants("Estado").FirstOrDefault()), // Se obtiene el estado de la mp.
                            MPOrigen = ObtenerOrigen(x.Descendants("MedidaProvisionalOrigen").FirstOrDefault()), // Se obtiene el origen de la mp.                            
                            Encargados = ObtenerEncargado(x.Descendants("Encargado").FirstOrDefault()), // Se obtienen los encargados de la MP.
                            EncargadoSancion = ObtenerEncargadoSancion(x.Descendants("EncargadosSancion").FirstOrDefault()), // Se obtienen los encargados del sancionatorio asociado a la MP.
                            Documentos = ObtenerDocumentos(x.Descendants("Documentos").FirstOrDefault()), // Se obtienen los encargados de la MP.
                            ProcesoPublico = Convert.ToBoolean(Xml.GetValorElemento(x, "ProcesoPublico")), // Se obtienen las bitacoras de MP.
                            ResolucionTA = Convert.ToInt32(Xml.GetValorElemento(x, "ResolucionTA"))
                        }).SingleOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private IList<DatoMedidaProvisional> MapearListadoObjeto(XDocument xDocument)
        {
            try
            {
                return (from x in xDocument.Elements("MedidaProvisionalCollection").Elements("MedidaProvisional")
                        select new DatoMedidaProvisional
                        {
                            MedidaProvisional = ObtenerInformacion(x), // Se obtiene la información básica de MP.
                            Sancionatorio = Xml.GetValorElemento(x, "Sancionatorio"), // Se obtiene sancionatorio id
                            Estado = ObtenerEstado(x.Descendants("Estado").FirstOrDefault()), // Se obtiene el estado de la MP.
                            //MPOrigen = ObtenerOrigen(x.Descendants("MedidaProvisionalOrigen").FirstOrDefault()), // Se obtiene el estado de la MP.
                            Encargados = ObtenerEncargado(x.Descendants("Encargado").FirstOrDefault()), // Se obtienen los encargados de la MP.
                            UnidadesFiscalizables = ObtenerUnidadesFiscalizables(x.Descendants("UnidadFiscalizable").FirstOrDefault()), // Se obtienen las unidades fiscalizables asociadas a la MP.

                        }).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private DataTransferObject.Model.MedidaProvisional ObtenerInformacion(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return null;
                return new DataTransferObject.Model.MedidaProvisional
                {
                    MedidaProvisionalId = Convert.ToInt32(Xml.GetValorElemento(xElement, "MedidaProvisionalId")), // Se obtiene el identificador de la MP.
                    FechaIngreso = Convert.ToDateTime(Xml.GetValorElemento(xElement, "FechaInicio")), // Se obtiene la fecha de ingreso de la MP.                    
                    UsuarioId = Convert.ToInt32(Xml.GetValorElemento(xElement, "UsuarioId")), // Se obtiene el identificador del usuario que realizó modificaciones en la MP.
                    Expediente = Xml.GetValorElemento(xElement, "Expediente"),// Se obtiene el identificador del usuario que realizó modificaciones en la MP.
                    ProcesoPublico = Convert.ToBoolean(Xml.GetValorElemento(xElement, "ProcesoPublico"))
                    //Estado = Convert.ToInt32(Xml.GetValorElemento(xElement, "Expediente")) // Se obtiene el expediente MP
                    //Origen = Convert.ToInt32(Xml.GetValorElemento(xElement, "OrigenId")) // Se obtiene el expediente MP
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<Estado> ObtenerEstado(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<Estado>();
                return (from i in xElement.Elements("MPE")
                        select new Estado
                        {
                            Nombre = Xml.GetValorElemento(i, "GlosaMedidaProvisionalEstado"),
                            EstadoId = Convert.ToByte(Xml.GetValorElemento(i, "MedidaProvisionalEstadoId"))
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<MPOrigen> ObtenerOrigen(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<MPOrigen>();
                return (from i in xElement.Elements("MPO")
                        select new MPOrigen
                        {
                            MPOrigenId = Convert.ToByte(Xml.GetValorElemento(i, "MedidaProvisionalOrigenId")), // Se obtiene el identificador del origen la MP.
                            Nombre = Xml.GetValorElemento(i, "GlosaMedidaProvisionalOrigen") // Se obtiene el nombre del origen de la MP.
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<Encargado> ObtenerEncargado(XElement xElement)
        {
            try
            {
                if (xElement == null)
                    return new List<DataTransferObject.Model.Encargado>();
                return (from i in xElement.Elements("MPI")
                        select new DataTransferObject.Model.Encargado
                        {
                            Titular = Xml.GetValorElemento(i, "Titular"), // Se obtiene el nmbre de titular.                            
                            TitularId = Convert.ToInt32(Xml.GetValorElemento(i, "TitularId")), // Se obtiene id titular
                            Suplente = Xml.GetValorElemento(i, "Suplente"),
                            SuplenteId = Convert.ToInt32(Xml.GetValorElemento(i, "SuplenteId")),
                            FechaRegistro = Convert.ToDateTime(Xml.GetValorElemento(i, "FechaRegistro")),
                            //EstadoRegistroId = Convert.ToBoolean(Xml.GetValorElemento(i, "EstadoRegistroId"))
                        }
                       ).ToList();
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
                            Nombre = ObtenerNombreUnidadFiscalizable(Xml.GetValorElemento(i, "Prefijo", "GlosaPrefijo"), Xml.GetValorElemento(i, "Nombre"), Xml.GetValorElemento(i, "Complemento")), // Se obtiene el nombre de la unidad fiscalizable.
                            Latitud = Xml.GetValorElemento(i, "Ubicacion", "Direccion", "Latitud"), // Se obtiene la latitud de la dirección asociada a la unidad fiscalizable.
                            Longitud = Xml.GetValorElemento(i, "Ubicacion", "Direccion", "Longitud"), // Se obtiene la longitud de la dirección asoicada a la unidad fiscalizable.
                            ComunaId = Functions.GetValorInt((Xml.GetValorElemento(i, "Ubicacion", "Direccion", "Comuna", "ComunaId"))), // Se obtiene el identificador de la comuna asociada a la unidad fiscalizable.
                            Comuna = Xml.GetValorElemento(i, "Ubicacion", "Direccion", "Comuna", "NombreComuna"), // Se obtiene el nombre de la comuna asociada a la unidad fiscalizable.
                            Region = Xml.GetValorElemento(i, "Ubicacion", "Direccion", "Comuna", "Region", "NombreRegion") // Se obtiene el nombre de la región asociada a la unidad fiscalizable.
                        }
                       ).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private String ObtenerNombreUnidadFiscalizable(string prefijo, string nombre, string complemento)
        {
            try
            {
                return String.Format("{0} {1} {2}", prefijo, nombre, complemento).Trim();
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
                            TipoDocumento = Xml.GetValorElemento(i, "TipoDocumento", "GlosaDocumentoTipo"), // Se obtiene el nombre del tipo de documento.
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
        #endregion
    }
}