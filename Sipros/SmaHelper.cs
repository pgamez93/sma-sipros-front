using System;
using System.IO;
using System.Xml;
using System.Net;
using System.Web;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Net.Http;
using Newtonsoft.Json;
using Sipros.Services;
using AutenticacionSma;
using System.Diagnostics;
using Sipros.Models.Enum;
using LibreriaBaseSma.Base;
using System.Configuration;
using System.Globalization;
using Newtonsoft.Json.Linq;
using DataTransferObject.Dto;
using System.Threading.Tasks;
using System.Xml.Serialization;
using DataTransferObject.Model;
using System.Net.Http.Headers;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;
using DataTransferObject.General;
using System.Text.RegularExpressions;
using AutenticacionSma.Models.ViewModel;
using LibreriaBaseSma.InstrumentoService;

namespace Sipros
{
    public class SmaHelper
    {
        private static readonly HttpClient client = new HttpClient();
        private static readonly ICommonService _commonService = new CommonService();

        #region Methods
        /// <summary>
        /// Función que valida si el usuario posee un perfil determinado.
        /// </summary>
        /// <returns></returns>
        public static Boolean UserIsAdmin()
        {
            return SmaSeguridad.ValidarPerfilUsuario(SmaSeguridad.UserId, (int)EnumPerfil.Administrador);
        }

        /// <summary>
        /// Función que valida si el usuario posee al menos un perfil.
        /// </summary>
        /// <param name="listadoPerfil">Listado de perfiles.</param>
        /// <returns></returns>
        public static Boolean ValidarPerfilUsuario(IEnumerable<Int32> listadoPerfil)
        {
            return SmaSeguridad.ValidarPerfilUsuario(SmaSeguridad.UserId, listadoPerfil);
        }

        /// <summary>
        /// Función que obtiene listado de perfiles por el usuario actual del sistema y el identificador
        /// </summary>
        /// <param name="identificador"></param>
        /// <returns></returns>
        public static bool ValidarListadoPerfiles(int identificador)
        {
            List<int> perfiles = SmaSeguridad.GetPerfilByUsuarioId(SmaSeguridad.UserId, Functions.ObtenerSistemaId()).ToList();
            return perfiles.Contains(identificador);
        }

        /// <summary>
        /// Función que retorna la información del usuario del sistema.
        /// </summary>
        /// <returns></returns>
        public static SmaUsuario ObtenerInformacionUsuario()
        {
            return SmaSeguridad.ObtenerUsuario(new List<int>(new int[] { (int)SmaSeguridad.UserId })).FirstOrDefault();
        }

        /// <summary>
        /// Función que retorna la información de un usuario del sistema.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        public static SmaUsuario ObtenerInformacionUsuario(int usuarioId)
        {
            return SmaSeguridad.ObtenerUsuario(new List<int>(new int[] { usuarioId })).FirstOrDefault();
        }

        /// <summary>
        /// Función que retorna los email de los usuarios que poseen perfil de jefatura.
        /// </summary>
        /// <returns></returns>
        public static String ObtenerCorreoJefatura()
        {
            return Functions.ObtenerCorreoUsuarioPorPerfil(new List<int>(new int[] { (int)EnumPerfil.Jefatura }));
        }

        /// <summary>
        /// Función que retorna los email de los usuarios que poseen perfil de fiscalía jefatura.
        /// </summary>
        /// <returns></returns>
        public static String ObtenerCorreoJefaturaFiscalia()
        {
            return Functions.ObtenerCorreoUsuarioPorSistemaYPerfil((int)EnumSistema.Sif, new List<int>(new int[] { (int)EnumPerfil.FiscalíaJefatura }));
        }

        /// <summary>
        /// Función que retorna los email de los usuarios que poseen perfil de fiscalizador.
        /// </summary>
        /// <returns></returns>
        public static String ObtenerCorreoFiscalizador()
        {
            return Functions.ObtenerCorreoUsuarioPorSistemaYPerfil((int)EnumSistema.Sisfa, new List<int>(new int[] { (int)EnumPerfil.JefaturaFiscalizacion }));
        }

        /// <summary>
        /// Función que retorna un listado de usuarios que poseen el perfil de instructor.
        /// </summary>
        /// <returns></returns>
        public static IList<SmaUsuario> ObtenerInstructores()
        {
            return Functions.ObtenerUsuarioPorPerfil(new List<int>(new int[] { (int)EnumPerfil.Instructor }));
        }

        /// <summary>
        /// Función que retorna un listado de usuarios que poseen el perfil de técnico.
        /// </summary>
        /// <returns></returns>
        public static IList<SmaUsuario> ObtenerTecnicos()
        {
            return Functions.ObtenerUsuarioPorPerfil(new List<int>(new int[] { (int)EnumPerfil.Tecnico }));
        }

        /// <summary>
        /// Función que retorna un listado de usuarios que poseen el perfil de jefe.
        /// </summary>
        /// <returns></returns>
        public static IList<SmaUsuario> ObtenerJefatura()
        {
            return Functions.ObtenerUsuarioPorPerfil(new List<int>(new int[] { (int)EnumPerfil.Jefatura }));
        }

        /// <summary>
        /// Función que retorna la ruta del directorio temporal de documentos.
        /// </summary>
        /// <returns></returns>
        public static String ObtenerDirectorioTemporalDocumento()
        {
            try
            {
                return ConfigurationManager.AppSettings["RutaDocumentosTemp"];
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna la ruta del directorio de un denuncia determinada.
        /// </summary>
        /// <param name="denunciaId">Identificador de la denuncia.</param>
        /// <returns></returns>
        public static String ObtenerDirectorioDocumentoDenuncia(int denunciaId)
        {
            try
            {
                return Path.Combine(ConfigurationManager.AppSettings["RutaDocumentoDenuncia"], denunciaId.ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna la ruta del directorio de un procedimiento determinado.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public static String ObtenerDirectorioDocumentoPreInstruccion(int preInstruccionId)
        {
            try
            {
                return Path.Combine(ConfigurationManager.AppSettings["RutaDocumentoPreInstruccion"], preInstruccionId.ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna la ruta del directorio de un procedimiento determinado.
        /// </summary>
        /// <param name="expediente">Expediente del procedimiento sancionatorio.</param>
        /// <returns></returns>
        public static String ObtenerDirectorioDocumentoProcesoSancion(string expediente)
        {
            try
            {
                return Path.Combine(ConfigurationManager.AppSettings["RutaDocumentoProcesoSancion"], expediente);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna la ruta del directorio de una medida provisional.
        /// </summary>
        /// <param name="expediente">Identificador de la medida provisional.</param>
        /// <returns></returns>
        public static String ObtenerDirectorioDocumentoMedidaProvisional(string expediente)
        {
            try
            {
                var ipServidor = Functions.ObtenerIpServidor(); // Se obtiene la ip del servidor.
                return Path.Combine(ipServidor.Equals(ConfigurationManager.AppSettings["IpServidorProduccion"])
                    ? ConfigurationManager.AppSettings["RutaDocumentoMedidaProvisional"]
                    : ConfigurationManager.AppSettings["RutaDocumentoMedidaProvisional-dev"], expediente);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el identificador del tipo de propuesta.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public static Byte? UltimaPropuestaPreInstruccion(int id)
        {
            try
            {
                IPreInstruccionPropuesta repository = new RPreInstruccionPropuesta(); // Se crea una instancia al repositorio de propuesta.
                IRelPropuestaPreInstruccionTipo tipoRepository = new RRelPropuestaPreInstruccionTipo(); // Se crea una instancia al repositorio tipo de propuesta.
                var ultimaPropuesta = repository.ObtenerUltimaPropuestaAprobada(id); // Se obtiene la última propuesta aprobada de la pre-instrucción.
                if (ultimaPropuesta == null) // No existe el registro.
                    return null;
                return tipoRepository.GetByPropuestaId(ultimaPropuesta.PreInstruccionPropuestaId).Select(r => r.PreInstruccionTipoPropuestaId).FirstOrDefault(); // Se obtiene el tipo de la propuesta.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el identificador del tipo de propuesta.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public static String UltimoTipoPropuestaPreInstruccion(int id)
        {
            try
            {
                IPreInstruccionPropuesta repository = new RPreInstruccionPropuesta(); // Se crea una instancia al repositorio de propuesta.
                IRelPropuestaPreInstruccionTipo tipoRepository = new RRelPropuestaPreInstruccionTipo(); // Se crea una instancia al repositorio tipo de propuesta.
                IPreInstruccionSubTipoPropuesta subtipoRepository = new RPreInstruccionSubTipoPropuesta(); // Se crea una instancia al repositorio de subtipo de propuesta.
                var ultimaPropuesta = repository.ObtenerUltimaPropuestaAprobada(id); // Se obtiene la última propuesta aprobada de la pre-instrucción.
                if (ultimaPropuesta == null) // No existe el registro.
                    return null;
                var subTipoPropuestaId = tipoRepository.GetByPropuestaId(ultimaPropuesta.PreInstruccionPropuestaId).Select(r => r.PreInstruccionSubTipoPropuestaId).FirstOrDefault(); // Se obtiene el tipo de la propuesta.
                return (subTipoPropuestaId != null) ? subtipoRepository.GetById((byte)subTipoPropuestaId)?.GlosaSubTipoPropuesta : null;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los tipos de instrumentos disponibles.
        /// </summary>
        /// <returns></returns>
        public static IList<InstrumentoTipo> FetchAllInstrumentoTipo(IList<InstrumentoTipo> listadoInstrumento)
        {
            var instrumentoDisponible = new int[]
            {
                    (int) EnumTipoInstrumento.ResoluciónCalificaciónAmbiental, (int) EnumTipoInstrumento.NormaEmisión,
                    (int) EnumTipoInstrumento.NormaCalidad,
                    (int) EnumTipoInstrumento.PlanPrevenciónDescontaminaciónAmbiental, (int) EnumTipoInstrumento.Elusión,
                    (int) EnumTipoInstrumento.ProgramaCumplimiento, (int) EnumTipoInstrumento.Otro,
                    (int) EnumTipoInstrumento.NormasInstruccionesCarácterGeneral,
                    (int) EnumTipoInstrumento.RequerimientoInformación
            };
            return listadoInstrumento.Where(i => instrumentoDisponible.Contains(i.InstrumentoTipoId)).ToList();
        }

        /// <summary>
        /// Función que retorna un listado de años desde el 2013 hasta el año actual.
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<Int32> ObtenerFechaHistoricoDropDownList()
        {
            List<int> añoDropDownList = new List<int>();
            for (var i = 2013; i <= DateTime.Now.Year; i++)
                añoDropDownList.Add(i);
            return añoDropDownList;
        }

        /// <summary>
        /// Función que retorna un listado del año actual - 1, año actual y año actual + 1.
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<Int32> ObtenerRangoFechaDropDownList()
        {
            List<int> añoExpediente = new List<int>();
            añoExpediente.Add(DateTime.Today.Year - 1);
            añoExpediente.Add(DateTime.Today.Year);
            añoExpediente.Add(DateTime.Today.Year + 1);
            return añoExpediente;
        }

        /// <summary>
        /// Función que retorna una lista de infracciones de competencia de la sma para cargarse en un dropdownlist.
        /// </summary>
        /// <returns></returns>
        public static async Task<List<SelectListItem>> ObtenerInfracciones()
        {
            var infraccionList = await _commonService.InfraccionFetchAll();
            return infraccionList.Select(i => new SelectListItem
            {
                Value = i.InfraccionId.ToString(CultureInfo.InvariantCulture),
                Text = i.GlosaInfraccion.Length > 60 ? i.GlosaInfraccion.Substring(0, 60) + " ..." : i.GlosaInfraccion
            }).ToList();
        }

        /// <summary>
        /// Función que retorna una lista de infracciones de competencia de la sma para cargarse en un dropdownlist.
        /// </summary>
        /// <returns></returns>
        public static async Task<List<SelectListItem>> ObtenerClasificacionInfraccionDictamenRuido()
        {
            var listadoCategoriaClasificacion = await _commonService.ClasificacionInfraccionFetchAll();
            return listadoCategoriaClasificacion.Where(c => c.CategoriaClasificacionInfraccionId == (int)EnumCategoriaClasificacionInfraccion.Graves
                && c.ClasificacionInfraccionId == (int)EnumClasificacionInfraccion.GravesLetraB || c.ClasificacionInfraccionId == (int)EnumClasificacionInfraccion.GravesLetraH
                ).Select(i => new SelectListItem
                {
                    Value = i.ClasificacionInfraccionId.ToString(CultureInfo.InvariantCulture),
                    Text = i.GlosaClasificacionInfraccion.Length > 70 ? i.GlosaClasificacionInfraccion.Substring(0, 70) + " ..." : i.GlosaClasificacionInfraccion,
                }).ToList();
        }

        /// <summary>
        /// Función que retorna una lista de infracciones de competencia de la sma para cargarse en un dropdownlist.
        /// </summary>
        /// <returns></returns>
        public static async Task<List<GroupedSelectListItem>> ObtenerClasificacionInfraccion()
        {
            var listadoClasificacion = await _commonService.ClasificacionInfraccionFetchAll();
            var listadoCategoriaClasificacion = await _commonService.CategoriaClasificacionInfraccionFetchAll();
            return (from m in listadoClasificacion
                    select new GroupedSelectListItem
                    {
                        GroupKey = m.CategoriaClasificacionInfraccionId.ToString(),
                        GroupName =
                            listadoCategoriaClasificacion.Where(
                                c => c.CategoriaClasificacionInfraccionId == m.CategoriaClasificacionInfraccionId)
                                .Select(c => c.GlosaCategoria)
                                .FirstOrDefault(),
                        Text = m.GlosaClasificacionInfraccion.Length > 50 ? m.GlosaClasificacionInfraccion.Substring(0, 50) + " ..." : m.GlosaClasificacionInfraccion,
                        Value = m.ClasificacionInfraccionId.ToString()
                    }).ToList();
        }

        /// <summary>
        /// Función que retorna una lista de actividades económicas para cargarse en un dropdownlist.
        /// </summary>
        /// <returns></returns>
        public static IList<GroupedSelectListItem> ObtenerActividadEconomica()
        {
            try
            {
                return (from m in Diccionario.FetchAllActividadEconomicaSubCategoria()
                        select new GroupedSelectListItem
                    {
                        GroupKey = m.ActividadEconomicaCategoriaId.ToString(),
                        GroupName =
                            Diccionario.FetchAllActividadEconomicaCategoria().Where(
                                c => c.ActividadEconomicaCategoriaId == m.ActividadEconomicaCategoriaId)
                                .Select(c => c.Nombre)
                                .FirstOrDefault(),
                        Text = (m.Nombre.Length > 50) ? m.Nombre.Substring(0, 50) + "..." : m.Nombre,
                        Value = m.ActividadEconomicaSubCategoriaId.ToString()
                    }).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de registros de la tabla MateriaAmbientalReceptor de un tipo de receptor afectado determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla TipoReceptorAfectado.</param>
        /// <returns></returns>
        public static IList<SelectListItem> ObtenerMateriaReceptor(byte id)
        {
            try
            {
                return Diccionario.GetMateriaAmbientalReceptorByTipoReceptorId(id).Select(i => new SelectListItem
                {
                    Value = i.MateriaAmbientalReceptorId.ToString(CultureInfo.InvariantCulture),
                    Text = i.Nombre
                }).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna los email de los encargados del módulo de denuncias para notificación de formulado cargos.
        /// </summary>
        /// <returns></returns>
        public static String GetCorreoEncargadoDenuncia()
        {
            try
            {
                IParametro parametroRepository = new RParametro(); // Se crea una instancia al repositorio de la tabla Parametro.
                if (Functions.ObtenerIpServidor().Equals(ConfigurationManager.AppSettings["IpServidorProduccion"]))
                    return parametroRepository.Get("CorreoDenuncia").Valor;
                else
                    return Functions.ObtenerCorreoDesarrolladorSistema();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que valida el acceso del usuario a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public static Boolean ValidarAccesoPreInstruccion(int preInstruccionId)
        {
            try
            {
                IPreInstruccionInstructor preInstruccionInstructorRepository = new RPreInstruccionInstructor(); // Se crea una instancia al repositorio de la tabla PreInstruccionInstructor.
                return (preInstruccionInstructorRepository.ValidarEncargadoPreInstruccion(preInstruccionId, SmaSeguridad.UserId) || SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Jefatura, (int)EnumPerfil.Administrador })));
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que valida el acceso del usuario a un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la procedimiento sancionatorio.</param>
        /// <returns></returns>
        public static Boolean ValidarAccesoProcesoSancion(int procesoSancionId)
        {
            try
            {
                IProcesoSancionInstructor procesoSancionInstructorRepository = new RProcesoSancionInstructor(); // Se crea una instancia al repositorio de la tabla ProcesoSancionInstructor.
                return (procesoSancionInstructorRepository.ValidarEncargadoProcesoSancion(procesoSancionId, SmaSeguridad.UserId) || SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Jefatura, (int)EnumPerfil.Administrador })));
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que valida el acceso del usuario a una medida provisional determinada.
        /// </summary>
        /// <param name="encargadoSancion">Objeto Encargado.</param>
        /// <returns></returns>
        public static Boolean ValidarAccesoMedidaProvisional(DataTransferObject.Model.Encargado encargadoSancion)
        {
            return ((encargadoSancion.TitularId == SmaSeguridad.UserId || encargadoSancion.SuplenteId == SmaSeguridad.UserId || encargadoSancion.TecnicoId == SmaSeguridad.UserId) || SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Jefatura, (int)EnumPerfil.Administrador })));
        }

        /// <summary>
        /// Función que genera un objeto con la información de una notificación determinada.
        /// </summary>
        /// <param name="notificaciontipoId">Identificador del tipo de notificación.</param>
        /// <param name="descripcion">Detalle de la notificación.</param>
        /// <param name="origenId">Identificador del origen de la notificación.</param>
        /// <returns></returns>
        public static NotificacionDto GenerarNotificacion(byte notificaciontipoId, string descripcion, int origenId)
        {
            try
            {
                INotificacionTipo notificacionTipoRepository = new RNotificacionTipo(); // Se crea una instancia al repositorio de la tabla NotificacionTipo.
                return new NotificacionDto // Se crea una instancia del objeto NotificacionDto.
                {
                    NotificacionTipoId = notificaciontipoId, // Se asocia el tipo de notificación.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual.
                    Titulo = notificacionTipoRepository.GetById(notificaciontipoId).GlosaNotificacionTipo, // Se asocia el título de la notificación.
                    Descripcion = descripcion, // Se asocia la descripción de la notificación.
                    OrigenId = origenId, // Se asocia el identificador del origen de la notificación.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la creación.
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que genera un objeto con la información de una notificación determinada.
        /// </summary>
        /// <param name="notificaciontipoId">Identificador del tipo de notificación.</param>
        /// <param name="titulo">Título de la notificación.</param>
        /// <param name="descripcion">Detalle de la notificación.</param>
        /// <param name="origenId">Identificador del origen de la notificación.</param>
        /// <returns></returns>
        public static NotificacionDto GenerarNotificacion(byte notificaciontipoId, string titulo, string descripcion, int origenId)
        {
            return new NotificacionDto // Se crea una instancia del objeto NotificacionDto.
            {
                NotificacionTipoId = notificaciontipoId, // Se asocia el tipo de notificación.
                FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual.
                Titulo = titulo, // Se asocia el título de la notificación.
                Descripcion = descripcion, // Se asocia la descripción de la notificación.
                OrigenId = origenId, // Se asocia el identificador del origen de la notificación.
                EstadoRegistroId = true, // Se asocia el flag de registro activo.
                UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la creación.
            };
        }

        /// <summary>
        /// Función que genera un objeto con la información de la persona a quién se le asigna una notificación determinada.
        /// </summary>
        /// <param name="notificacionId">Identificador de la notificación.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        public static NotificacionPersonaDto GenerarNotificacionPersona(int notificacionId, int usuarioId)
        {
            return new NotificacionPersonaDto // Se crea una instancia del objeto NotificacionPersonaDto.
            {
                NotificacionId = notificacionId, // Se asocia el identificador de la notificación.
                EstadoRegistroId = true, // Se asocia el flag de registro activo.
                UsuarioId = usuarioId // Se asocia el identificador del usuario.
            };
        }

        /// <summary>
        /// Función que retorna un listado de documentos que puede agregar, editar y/o eliminar DSC.
        /// </summary>
        /// <returns></returns>
        public static IList<Byte> ObtenerListadoDocumentoDsc()
        {
            return
                new List<byte>(new byte[]
                {
                    (byte) EnumProcesoSancionTipoDocumento.Otros,
                    (byte) EnumProcesoSancionTipoDocumento.MemoDsc,
                    (byte) EnumProcesoSancionTipoDocumento.Dictamen,
                    (byte) EnumProcesoSancionTipoDocumento.Descargos,
                    (byte) EnumProcesoSancionTipoDocumento.RechazoPdC,
                    (byte) EnumProcesoSancionTipoDocumento.Suspensión,
                    (byte) EnumProcesoSancionTipoDocumento.PdcRefundido,
                    (byte) EnumProcesoSancionTipoDocumento.AprobaciónPdC,
                    (byte) EnumProcesoSancionTipoDocumento.PresentaciónPdC,
                    (byte) EnumProcesoSancionTipoDocumento.FormulaciónCargos,
                    (byte) EnumProcesoSancionTipoDocumento.PdcObservacionesSma,
                    (byte) EnumProcesoSancionTipoDocumento.PdcObservacionesDfz,
                    (byte) EnumProcesoSancionTipoDocumento.ReformulaciónCargos,
                    (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                    (byte) EnumProcesoSancionTipoDocumento.SolicitudDiligencias,
                    (byte) EnumProcesoSancionTipoDocumento.TérminoInvestigación,
                    (byte) EnumProcesoSancionTipoDocumento.ReiniciaSancionatorio,
                    (byte) EnumProcesoSancionTipoDocumento.AbreTérminoProbatorio,
                    (byte) EnumProcesoSancionTipoDocumento.DeclaraNoPresentadoPdc,
                    (byte) EnumProcesoSancionTipoDocumento.PdcSolicitaRevisiónDfz,
                    (byte) EnumProcesoSancionTipoDocumento.NotificacionFallidaFdC,
                    (byte) EnumProcesoSancionTipoDocumento.ReaperturaProcedimiento,
                    (byte) EnumProcesoSancionTipoDocumento.NotificacionRechazoPDC,
                    (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                    (byte) EnumProcesoSancionTipoDocumento.AmplíaTérminoProbatorio,
                    (byte) EnumProcesoSancionTipoDocumento.ResoluciónFinalArchivado,
                    (byte) EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC,
                    (byte) EnumProcesoSancionTipoDocumento.NotificaciónAprobaciónPdC,
                    (byte) EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargos,
                    (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                    (byte) EnumProcesoSancionTipoDocumento.PDCPresentacionExtemporanea,
                    (byte) EnumProcesoSancionTipoDocumento.ReabreProcedimientoSuspendido,
                    (byte) EnumProcesoSancionTipoDocumento.NotificaciónFormulaciónCargos,
                    (byte) EnumProcesoSancionTipoDocumento.RegistroAsistenciaCumplimiento,
                    (byte) EnumProcesoSancionTipoDocumento.AmpliaciónPlazosPresentaciónPdC,
                    (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                    (byte) EnumProcesoSancionTipoDocumento.SolicitudAsistenciaAlCumplimiento,
                    (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma,
                    (byte) EnumProcesoSancionTipoDocumento.PDCInadmisibilidadPorExtemporaneidad,
                    (byte) EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargosPresentaciónPdC,
                    (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                    (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                    (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica
                });
        }

        /// <summary>
        /// Función que retorna un listado de estados de DSC.
        /// </summary>
        /// <returns></returns>
        public static IList<Byte> ObtenerListadoEstadoDsc()
        {
            return
                new List<byte>(new byte[]
                {
                    (byte) EnumProcesoSancionEstado.Suspendido,
                    (byte) EnumProcesoSancionEstado.PdcAnálisis,
                    (byte) EnumProcesoSancionEstado.PdcEjecución,
                    (byte) EnumProcesoSancionEstado.DictamenProceso,
                    (byte) EnumProcesoSancionEstado.DictamenEntregado,
                    (byte) EnumProcesoSancionEstado.DictamenPendiente,
                    (byte) EnumProcesoSancionEstado.TerminoProbatorio,
                    (byte) EnumProcesoSancionEstado.FormulaciónDeCargos,
                    (byte) EnumProcesoSancionEstado.TérminoInvestigación,
                    (byte) EnumProcesoSancionEstado.TerminoProbatorioConcluido,
                    (byte) EnumProcesoSancionEstado.ReaperturaFormulaciónDeCargos
                });
        }

        /// <summary>
        /// Función que retorna un listado de documentos que no se pueden eliminar.
        /// </summary>
        /// <returns></returns>
        public static IList<Byte> ObtenerListadoDocumentoSinEliminar()
        {
            return
                new List<byte>(new byte[]
                {
                    (byte) EnumProcesoSancionTipoDocumento.Dictamen,
                    (byte) EnumProcesoSancionTipoDocumento.Descargos,
                    (byte) EnumProcesoSancionTipoDocumento.RechazoPdC,
                    (byte) EnumProcesoSancionTipoDocumento.Suspensión,
                    (byte) EnumProcesoSancionTipoDocumento.PdcRefundido,
                    (byte) EnumProcesoSancionTipoDocumento.AprobaciónPdC,
                    (byte) EnumProcesoSancionTipoDocumento.PresentaciónPdC,
                    (byte) EnumProcesoSancionTipoDocumento.FormulaciónCargos,
                    (byte) EnumProcesoSancionTipoDocumento.PdcObservacionesSma,
                    (byte) EnumProcesoSancionTipoDocumento.PdcObservacionesDfz,
                    (byte) EnumProcesoSancionTipoDocumento.ReformulaciónCargos,
                    (byte) EnumProcesoSancionTipoDocumento.SolicitudDiligencias,
                    (byte) EnumProcesoSancionTipoDocumento.TérminoInvestigación,
                    (byte) EnumProcesoSancionTipoDocumento.ReiniciaSancionatorio,
                    (byte) EnumProcesoSancionTipoDocumento.AbreTérminoProbatorio,
                    (byte) EnumProcesoSancionTipoDocumento.PdcSolicitaRevisiónDfz,
                    (byte) EnumProcesoSancionTipoDocumento.ReaperturaProcedimiento,
                    (byte) EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC,
                    (byte) EnumProcesoSancionTipoDocumento.NotificaciónAprobaciónPdC,
                    (byte) EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargos,
                    (byte) EnumProcesoSancionTipoDocumento.NotificaciónFormulaciónCargos,
                    (byte) EnumProcesoSancionTipoDocumento.AmpliaciónPlazosPresentaciónPdC,
                });
        }

        /// <summary>
        /// Método que se encarga de actualizar el estado de un listado de procesos de fiscalización.
        /// </summary>
        /// <param name="listadoProcesoFiscalizacionId">Listado que contiene indentificadores de procesos de fiscalización.</param>
        /// <param name="estadoGeneralId">Identificador del estado.</param>
        public static void ActualizarEstadoProcesoFiscalizacion(IEnumerable<Int32> listadoProcesoFiscalizacionId, int estadoGeneralId)
        {
            try
            {
                ISisfa sisfaRepository = new RSisfa();// Se crea una instancia al repositorio del servicio de SISFA.
                IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla AntecedenteProcesoFiscalizacion.
                foreach (var procesoFiscalizacionId in listadoProcesoFiscalizacionId) // Se recorre el listado.
                {
                    var antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.GetByProcesoFiscalizacionId(procesoFiscalizacionId); // Se obtiene un registro de la tabla AntecedenteProcesoFiscalizacion.
                    try
                    {
                        var respuesta = sisfaRepository.ActualizarEstadoDerivacion(procesoFiscalizacionId, antecedenteProcesoFiscalizacion.AntecedenteProcesoFiscalizacionId, estadoGeneralId, SmaSeguridad.UserId); // Se actualiza el estado del proceso de fiscalización.
                        if (!respuesta.Respuesta) // Existe un error.
                            throw new Exception(String.Format("ProcesoFiscalizacionId #{0} -> Error: {1}", procesoFiscalizacionId, respuesta.Mensaje)); // Se levanta la excepción manualmente.
                    }
                    catch (Exception ex)
                    {
                        ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar el estado de los procesos de fiscalización asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="estadoGeneralId">Identificador del estado.</param>
        public static void ActualizarEstadoProcesoFiscalizacion(int procesoSancionId, int estadoGeneralId)
        {
            try
            {
                IProcesoSancionAntecedente procesoSancionAntecedenteRepository = new RProcesoSancionAntecedente(); // Se crea una instancia al repositorio de la tabla ProcesoSancionAntecedente.
                var listadoProcesoFiscalizacionId = procesoSancionAntecedenteRepository.ObtenerListadoAntecedenteId(procesoSancionId, (byte)EnumProcesoSancionTipoAntecedente.ProcesoFiscalización); // Se obtienen los procesos de fiscalización asociados al proceso sancionatorio.
                SmaHelper.ActualizarEstadoProcesoFiscalizacion(listadoProcesoFiscalizacionId, estadoGeneralId); // Se actualizan los estados de los procesos de fiscalización.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el tipo de devolución asignada a un tipo de propuesta de pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionTipoPropuestaId">Identificador del tipo de propuesta de pre-instrucción.</param>
        /// <returns></returns>
        public static Int32 GetTipoDevolucionByPreInstruccionTipoPropuestaId(byte preInstruccionTipoPropuestaId)
        {
            switch (preInstruccionTipoPropuestaId) // Se valida el tipo de propuesta.
            {
                case (byte)EnumPreInstruccionTipoPropuesta.SolicitudRevisión:
                case (byte)EnumPreInstruccionTipoPropuesta.Derivacion:
                    return (int)EnumTipoDevolucion.Derivacion;
                case (byte)EnumPreInstruccionTipoPropuesta.DevoluciónDefinitiva:
                case (byte)EnumPreInstruccionTipoPropuesta.Publicacion:
                    return (int)EnumTipoDevolucion.Publicacion;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// Función que retorna el motivo de la devolución asignada a un tipo de propuesta de pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionSubTipoPropuestaId">Identificador del subtipo de propuesta de pre-instrucción.</param>
        /// <returns></returns>
        public static Int32 GetDevolucionMotivoByPreInstruccionTipoPropuestaId(byte preInstruccionSubTipoPropuestaId)
        {
            switch (preInstruccionSubTipoPropuestaId) // Se valida el subtipo de propuesta.
            {
                case (byte)EnumPreInstruccionSubTipoPropuesta.PrecisarContenidoInforme:
                    return (int)EnumDevolucionMotivo.PrecisarContenidoInforme;
                case (byte)EnumPreInstruccionSubTipoPropuesta.ComplementarContenidoInforme:
                    return (int)EnumDevolucionMotivo.ComplementarContenidoInforme;
                case (byte)EnumPreInstruccionSubTipoPropuesta.HallazgosNoConstituyenInfracciones:
                    return (int)EnumDevolucionMotivo.HallazgosNoConstituyenInfraccionesOriginal;
                case (byte)EnumPreInstruccionSubTipoPropuesta.ObservacionesRespectoFiscalización:
                    return (int)EnumDevolucionMotivo.ObservacionesRespectoFiscalización;
                case (byte)EnumPreInstruccionSubTipoPropuesta.AsistenciaCorrecciónTempranaConcluida:
                    return (int)EnumDevolucionMotivo.AsistenciaCorrecciónTempranaConcluida;
                case (byte)EnumPreInstruccionSubTipoPropuesta.CartaAdvertenciaConcluida:
                    return (int)EnumDevolucionMotivo.CartaAdvertenciaConcluida;
                case (byte)EnumPreInstruccionSubTipoPropuesta.IfaPresentaInformacionIncompletaONoConcluyente:
                    return (int)EnumDevolucionMotivo.IfaPresentaInformacionIncompletaONoConcluyente;
                case (byte)EnumPreInstruccionSubTipoPropuesta.HallazgosNoConstituyenInfraccionesDerivacion:
                    return (int)EnumDevolucionMotivo.HallazgosNoConstituyenInfracciones;
                case (byte)EnumPreInstruccionSubTipoPropuesta.HallazgosNoConstituyenInfraccionesPublicacion:
                    return (int)EnumDevolucionMotivo.HallazgosNoConstituyenInfracciones;
                case (byte)EnumPreInstruccionSubTipoPropuesta.HallazgosNoReunenMeritoParaIniciarSancionatorio:
                    return (int)EnumDevolucionMotivo.HallazgosNoReunenMeritoParaIniciarSancionatorio;
                case (byte)EnumPreInstruccionSubTipoPropuesta.HallazgosNoSonCompetenciaDeLaSma:
                    return (int)EnumDevolucionMotivo.HallazgosNoSonCompetenciaDeLaSma;
                case (byte)EnumPreInstruccionSubTipoPropuesta.HallazgosPresentanErroresDeficienciasTecnicas:
                    return (int)EnumDevolucionMotivo.HallazgosPresentanErroresDeficienciasTecnicas;
                case (byte)EnumPreInstruccionSubTipoPropuesta.HallazgosSubsanados:
                    return (int)EnumDevolucionMotivo.HallazgosSubsanados;
                case (byte)EnumPreInstruccionSubTipoPropuesta.SeEnvioCartaAdvertenciaHallazgosMenorEntidad:
                    return (int)EnumDevolucionMotivo.SeEnvioCartaAdvertenciaHallazgosMenorEntidad;
                case (byte)EnumPreInstruccionSubTipoPropuesta.SeRequirioCorreccionPreProcedimental:
                    return (int)EnumDevolucionMotivo.SeRequirioCorreccionPreProcedimental;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// Método que se encarga de realizar una devolución parcial de procesos de fiscalización a SISFA.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="listadoProcesoFiscalizacionId">Listado de identificadores de procesos de fiscalización.</param>
        /// <param name="descripcion">Motivo de la devolución.</param>
        /// <param name="tipoDevolucionMotivo">Objeto TipoDevolucionMotivo.</param>
        /// <param name="documento">Objeto que contiene la información del documento de devolución.</param>
        /// <param name="fileBytes">Arreglo de bytes que contiene el archivo.</param>
        public static void DerivacionProcesoFiscalizacion(int preInstruccionDevolucionId, IEnumerable<int> listadoProcesoFiscalizacionId, string descripcion, List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> tipoDevolucionMotivoList, LibreriaBaseSma.SisfaService.Documento documento = null, byte[] fileBytes = null)
        {
            try
            {
                ISisfa sisfaRepository = new RSisfa();// Se crea una instancia al repositorio del servicio de SISFA.
                IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla AntecedenteProcesoFiscalizacion.
                var tipoDevolucionMotivo = tipoDevolucionMotivoList.FirstOrDefault();
                foreach (var procesoFiscalizacionId in listadoProcesoFiscalizacionId) // Se recorre el listado.
                {
                    var antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.GetByProcesoFiscalizacionId(procesoFiscalizacionId); // Se obtiene un registro de la tabla AntecedenteProcesoFiscalizacion.
                    try
                    {
                        var respuesta = sisfaRepository.DevolucionSancion(procesoFiscalizacionId, antecedenteProcesoFiscalizacion.AntecedenteProcesoFiscalizacionId, preInstruccionDevolucionId, tipoDevolucionMotivo.TipoDevolucion.TipoDevolucionId, tipoDevolucionMotivo.DevolucionMotivo.DevolucionMotivoId, descripcion, SmaSeguridad.UserId, documento, fileBytes); // Se deriva el proceso de fiscalización a SISFA.
                        if (!respuesta.Respuesta) // Existe un error.
                            throw new Exception(String.Format("ProcesoFiscalizacionId {0} : {1}", procesoFiscalizacionId, respuesta.Mensaje)); // Se levanta la excepción manualmente.
                    }
                    catch (Exception ex)
                    {
                        ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static string  ObtenerGlosaTipoPublicacion(byte tipoPublicacionId)
        {
            string tipoPublicacionTexto;

            switch (tipoPublicacionId)
            {
                case (byte)EnumTipoPublicacion.FDC:
                    tipoPublicacionTexto = "a raíz de una formulación de cargos";
                    break;
                case (byte)EnumTipoPublicacion.PDC:
                    tipoPublicacionTexto = "a raíz del análisis de la fiscalización del programa de cumplimiento";
                    break;
                case (byte)EnumTipoPublicacion.ResolucionArchivoDenuncia:
                    tipoPublicacionTexto = "a raíz de un archivo de denuncia";
                    break;
                case (byte)EnumTipoPublicacion.MemoPublicacion:
                    tipoPublicacionTexto = "por medio de un memorándum de publicación en etapa de pre-instrucción";
                    break;
                default:
                    tipoPublicacionTexto = "";
                    break;
            }
            return tipoPublicacionTexto;
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la publicación de un procedimiento sancionatorio en SNIFA.
        /// </summary>
        /// <param name="procesoSancion">Objeto DatoProcesoSancionatorio.</param>
        private static void EnviarCorreoElectronicoPublicacionIFA(List<Antecedente> antecedentes, List<SmaUsuario> listadoUsuario, byte tipoPublicacionId)
        {
            var glosaTipoPublicacion = ObtenerGlosaTipoPublicacion(tipoPublicacionId);
            const string subject = "Publicación de Proceso de Fiscalización en SNIFA";
            var sb = new StringBuilder();
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append($"<p>Desde SIPROS se {(antecedentes.Count > 1 ? "han publicado unos procesos de fiscalización" : "ha publicado un proceso de fiscalización")} en SNIFA {glosaTipoPublicacion}. ");
            sb.Append("El detalle es el siguiente:</p>");
            sb.Append("<ul>");
            if (antecedentes.Any())
            {
                sb.Append("<li>Informes de Fiscalización<ul>");
                foreach (var informe in antecedentes)
                    sb.Append($"<li><b>{informe.Expediente}</b></li>");
                sb.Append("</ul></li>");
            }
            sb.Append("</ul>");
            sb.Append("<p>Para revisar la información publicada en SNIFA, ingrese al siguiente <a href='http://snifa.sma.gob.cl/Fiscalizacion'>link</a>.</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");

            // Filtrar correos electrónicos que terminen con "@sma.gob.cl"
            var to = string.Join(",", listadoUsuario
                                            .Where(u => u.Email != null && u.Email.EndsWith("@sma.gob.cl"))
                                            .Select(u => u.Email)
                                            .Distinct());

            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to);
        }

        public static async Task PublicacionProcesoFiscalizacion(byte publicacionTipo, List<Antecedente> antecedentes, int usuarioId)
        {
            var procesoFiscalizacionIds = antecedentes.Select(a => a.AntecedenteId);
            await PublicacionProcesoFiscalizacion(procesoFiscalizacionIds.ToList(), usuarioId);

            List<int> participantes = new List<int>();
            foreach (var procesoFiscalizacionId in procesoFiscalizacionIds)
            {
                var participante = await ObtenerProcesoFiscalizacionParticipantes(procesoFiscalizacionId);
                participantes.Add(participante.Elaborador);
                participantes.Add(participante.Aprobador);
            }

            var usuarios = ObtenerUsuarios(participantes.Distinct().ToList());
            EnviarCorreoElectronicoPublicacionIFA(antecedentes, usuarios, publicacionTipo);
        }

        /// <summary>
        /// Método que se encarga de publicar un listado de procesos de fiscalización en SNIFA.
        /// </summary>
        /// <param name="listadoProcesoFiscalizacionId">Listado de identificadores de procesos de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        public static async Task PublicacionProcesoFiscalizacion(IEnumerable<int> listadoProcesoFiscalizacionId, int usuarioId)
        {
            string uri = Functions.ObtenerValorAppSettings("PublicacionProcesoFiscalizacion");
            foreach (var procesoFiscalizacionId in listadoProcesoFiscalizacionId)
            {
                try
                {
                    var sendObj = new
                    {
                        sistemaId = (int)EnumSistema.Sipros,
                        procesoFiscalizacionId = procesoFiscalizacionId,
                        usuarioId = usuarioId
                    };
                    var respuesta = await Functions.ConsumePostRestService<bool>(uri, sendObj);
                    if (!respuesta) {
                            throw new Exception($"ProcesoFiscalizacionId #{procesoFiscalizacionId} : {respuesta.message}");
                    }
                }
                catch (Exception ex)
                {
                    ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                }
            }
        }

        public static List<SmaUsuario> ObtenerUsuarios(List<int> personaIds)
        {
            List<SmaUsuario> usuarios = new List<SmaUsuario>();
            foreach (var id in personaIds)
                usuarios.Add(SmaSeguridad.ObtenerUsuarioPorPersonaId(id));

            return usuarios.Where(u => u != null).ToList();
        }

        /// <summary>
        /// Función que retorna obtiene el texto dentro uno o más tag html del mismo tipo.
        /// </summary>
        /// <param name="textoHtml">Texto html a limpiar. Ejemplo: <li>Primer texto a obtener</li><li>Segundo texto a obterner</li></param>
        /// <param name="tagHtml">Nombre del tag html. Ejemplo: li.</param>
        /// <returns></returns>
        public static String[] ObtenerTextoLimpioHtml(string textoHtml, string tagHtml)
        {
            try
            {
                var texto = Regex.Split(textoHtml, String.Format("</{0}>", tagHtml)); // Se genera un arreglo.
                for (var i = 0; i < texto.Length; i++) // Se recorre el arreglo.
                    texto[i] = texto[i].Replace(String.Format("<{0}>", tagHtml), string.Empty); // Se limpia el html del texto.
                return texto;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que obtiene la sigla del instructor titular de un listado de pre-instrucciones.
        /// </summary>
        /// <param name="listadoPreInstruccionId">Listado de identificadores de pre-instrucción.</param>
        /// <returns></returns>
        public static List<String> ObtenerSiglaInstructor(IEnumerable<int> listadoPreInstruccionId)
        {
            try
            {
                IPreInstruccionInstructor preInstruccionInstructorRepository = new RPreInstruccionInstructor(); // Se crea una instancia al repositorio de la tabla PreInstruccionInstructor.
                var listadoInstructor = preInstruccionInstructorRepository.ObtenerInformacionInstructor(listadoPreInstruccionId); // Se obtiene un listado de instructores asociados a un listado de pre-instrucciones.
                if (listadoInstructor.Any() == false) // No existen registros.
                    return new List<string>(); // Retorna listado vacío.
                return listadoInstructor.Select(l => l.Sigla).ToList(); // Retorna el listado de siglas de los instructores.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de convertir bytes a megabytes.
        /// </summary>
        /// <param name="bytes">Bytes a transformar.</param>
        /// <returns></returns>
        public static Int32 ConvertBytesToMegabytes(int bytes)
        {
            return ((bytes/1024)/1024);
        }

        /// <summary>
        /// Función que se encarga de convertir megabytes a bytes.
        /// </summary>
        /// <param name="megabytes">Megabytes a transformar</param>
        /// <returns></returns>
        public static Int32 ConvertMegabytesToBytes(int megabytes)
        {
            return ((megabytes * 1024) * 1024);
        }

        /// <summary>
        /// Función que permite validar puntos mínimos en la carga de un documento.
        /// </summary>
        /// <param name="flDocumento">Archivo subido por el usuario.</param>
        /// <returns></returns>
        public static Proceso ValidarTamanoDocumento(HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (flDocumento == null) // Se valida la existencia del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se ha adjuntado el documento a añadir al procedimiento sancionatorio.";
                    return proceso;
                }

                if (flDocumento.ContentLength > 314572800) // Se valida el tamaño del archivo (300 mb).
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El archivo adjunto no debe superar los 300MB.";
                    return proceso;
                }
                return proceso;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que convierte un archivo enviado por formulario en un arreglo de byte.
        /// </summary>
        /// <param name="httpPostedFileBase">Objeto HttpPostedFileBase.</param>
        /// <returns></returns>
        public static byte[] ConvertirArchivoEnBytes(HttpPostedFileBase httpPostedFileBase)
        {
            try
            {
                byte[] data;
                using (Stream inputStream = httpPostedFileBase.InputStream)
                {
                    MemoryStream memoryStream = inputStream as MemoryStream;
                    if (memoryStream == null)
                    {
                        memoryStream = new MemoryStream();
                        inputStream.CopyTo(memoryStream);
                    }
                    data = memoryStream.ToArray();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que convierte un archivo en un arreglo de byte.
        /// </summary>
        /// <param name="pathFile">Ruta del archivo.</param>
        /// <returns></returns>
        public static byte[] ConvertirArchivoEnBytes(string pathFile)
        {
            return File.ReadAllBytes(pathFile);
        }

        /// <summary>
        /// Función que se encarga de dar termino a las denuncias asociadas a una formulación de cargos determinada.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto procesoSancionDto.</param>
        /// <param name="denunciaId">Listado que contiene las denuncias asociadas a la formulación de cargos.</param>
        public static void FinalizarDenunciaPorFormulacionCargos(ProcesoSancionDto procesoSancionDto, List<int> denunciaId)
        {
            try
            {
                ISiden sidenRepository = new RSiden(); // Se crea una instancia al repositorio al webservice de SIDEN.
                IProcesoSancionVersion procesoSancionVersionRepository = new RProcesoSancionVersion(); // Se crea una instancia al repositorio de la tabla ProcesoSancionVersion.
                IProcesoSancionDocumento procesoSancionDocumentoRepository = new RProcesoSancionDocumento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionDocumento.
                var procesoSancionDocumento = procesoSancionDocumentoRepository.Get(procesoSancionDto.ProcesoSancionId, procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId).ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoDocumento.FormulaciónCargos); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
                if (procesoSancionDocumento != null) // Existe el registro.
                {
                    var rutaDocumento = String.Format("{0}.zip", Path.Combine(SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(procesoSancionDto.Expediente), procesoSancionDocumento.InternalFileName)); // Se genera el path donde se aloja el documento.
                    var rutaDocumentoTemporal = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se descomprimirá el archivo temporalmente.
                    if (!IonicZip.DescomprimirArchivo(rutaDocumento, rutaDocumentoTemporal)) // Se descomprime el archivo en la carpeta temporal.
                        throw new Exception(); // En caso de error genera una excepción.
                    foreach (var item in denunciaId) // Se recorre el listado.
                    {
                        var nuevaRutaDocumento = SmaHelper.ObtenerDirectorioDocumentoDenuncia(item); // Se genera la ruta donde se guardará el archivo finalmente.
                        var pathZip = Path.Combine(rutaDocumentoTemporal, procesoSancionDocumento.InternalFileName); // Se obtiene el path temporal donde se subirá el archivo.
                        if (!IonicZip.ComprimirArchivo(pathZip, procesoSancionDocumento.InternalFileName, nuevaRutaDocumento + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                            throw new Exception(); // En caso de error genera una excepción.
                    }
                    LibreriaBaseSma.SidenService.Documento documentoFormulacionCargo = new LibreriaBaseSma.SidenService.Documento // Se crea una instancia del objeto Documento.
                    {
                        InternalFileName = procesoSancionDocumento.InternalFileName, // Se asocia el nombre interno del archivo.
                        ContentLength = procesoSancionDocumento.ContentLength, // Se asocia el tamaño del archivo.
                        ContentType = procesoSancionDocumento.ContentType, // Se asocia el tipo de archivo.
                        ExtensionDocumento = procesoSancionDocumento.ExtensionName, // Se asocia la extensión del archivo.
                        FechaDocumento = procesoSancionDocumento.FechaDocumento, // Se asocia la fecha del documento.
                    };
                    sidenRepository.FinalizarDenunciaPorFormulacionCargos(denunciaId, documentoFormulacionCargo, SmaSeguridad.UserId); // Se cambia el estado de la denuncia a terminado y se guarda el documento de formulación de cargos como respuesta de las denuncias asociadas.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de calcular las fechas límites de un proceso sancionatorio mediante la fecha de notificación de formulación de cargos.
        /// </summary>
        /// <param name="procesoSancionTipoFechaId">Identificador del tipo de fecha.</param>
        /// <param name="fechaNotificacionFdC">Fecha de notificación de formulación de cargos.</param>
        /// <returns></returns>
        public static DateTime CalcularFechaLimiteProcesoSancion(byte procesoSancionTipoFechaId, DateTime fechaNotificacionFdC)
        {
            DateTime resultado;
            switch (procesoSancionTipoFechaId)
            {
                case (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC:
                    resultado = Diccionario.SumarDiaHabil(fechaNotificacionFdC, 10);
                    break;
                case (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos:
                    resultado = Diccionario.SumarDiaHabil(fechaNotificacionFdC, 15);
                    break;
                case (byte)EnumProcesoSancionTipoFecha.FechaLímiteDictamen:
                    resultado = Diccionario.SumarDiaHabil(fechaNotificacionFdC, 180);
                    break;
                default:
                    resultado = new DateTime();
                    break;
            }
            return resultado;
        }

        /// <summary>
        /// Función que se encarga de consumir un servicio rest genérico de tipo GET.
        /// </summary>
        /// <typeparam name="T">Objeto a deserializar.</typeparam>
        /// <param name="uri">Identificador de recursos uniforme.</param>
        /// <param name="accessToken">Token del servicio (opcional).</param>
        /// <param name="headers">Cabecera específica (opcional).</param>
        /// <returns></returns>
        public static async Task<dynamic> ConsumeGetRestService<T>(string uri, string accessToken = "", Dictionary<string, string> headers = null)
        {
            try
            {
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Clear();
                if (!string.IsNullOrEmpty(accessToken))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Replace("Bearer ", string.Empty));
                if (headers != null)
                    foreach (var header in headers)
                        client.DefaultRequestHeaders.Add(header.Key, header.Value);
                var strGet = client.GetStringAsync(uri);
                var msgGet = await strGet;
                if (string.IsNullOrEmpty(msgGet))
                    return null;
                dynamic data = JObject.Parse(msgGet);
                if (data.data != null)
                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data.data));
                else
                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
            }
            catch (HttpRequestException ex)
            {
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Función que se encarga de consumir un servicio rest genérico de tipo POST
        /// </summary>
        /// <typeparam name="T">Objeto a deserializar.</typeparam>
        /// <param name="uri">Identificador de recursos uniforme</param>
        /// <param name="requestBody">Parámetros del servicio</param>
        /// <param name="accessToken">Token del servicio (opcional)</param>
        /// <param name="headers">Cabecera específica (opcional)</param>
        /// <returns></returns>
        public static async Task<dynamic> ConsumePostRestService<T>(string uri, object requestBody, string accessToken = "", Dictionary<string, string> headers = null)
        {
            try
            {
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Clear();
                if (!string.IsNullOrEmpty(accessToken))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Replace("Bearer ", string.Empty));
                if (headers != null)
                    foreach (var header in headers)
                        client.DefaultRequestHeaders.Add(header.Key, header.Value);
                var response = await client.PostAsJsonAsync(uri, requestBody);
                var content = await response.Content.ReadAsStringAsync();
                dynamic data = JObject.Parse(content);
                if (data.data != null)
                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data.data));
                else
                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Función que se encarga de consumir un servicio rest genérico de tipo PATCH
        /// </summary>
        /// <typeparam name="T">Objeto a deserializar.</typeparam>
        /// <param name="uri">Identificador de recursos uniforme</param>
        /// <param name="requestBody">Parámetros del servicio</param>
        /// <param name="headers">Cabecera específica (opcional)</param>
        /// <returns></returns>
        public static async Task<T> ConsumePatchRestService<T>(string uri, object requestBody, string accessToken = "", Dictionary<string, string> headers = null)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Accept.Clear();
                    if (!string.IsNullOrEmpty(accessToken))
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Replace("Bearer ", string.Empty));
                    if (headers != null)
                        foreach (var header in headers)
                            client.DefaultRequestHeaders.Add(header.Key, header.Value);

                    var jsonRequest = JsonConvert.SerializeObject(requestBody);
                    var httpContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                    var patchRequest = new HttpRequestMessage(new HttpMethod("PATCH"), uri)
                    {
                        Content = httpContent
                    };

                    using (var response = await client.SendAsync(patchRequest))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            if (response.StatusCode == HttpStatusCode.NoContent)
                                return default(T);
                            else
                            {
                                var content = await response.Content.ReadAsStringAsync();
                                dynamic data = JObject.Parse(content);

                                if (data.data != null)
                                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data.data));
                                else
                                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
                            }
                        }
                        else
                            return default(T);
                    }
                }
            }
            catch (HttpRequestException e)
            {
                // Manejar la excepción de la solicitud HTTP
                Console.WriteLine($"Error en la solicitud HTTP: {e.Message}");
                throw;
            }
            catch (JsonException e)
            {
                // Manejar la excepción de deserialización JSON
                Console.WriteLine($"Error al deserializar JSON: {e.Message}");
                throw;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error desconocido: {e.Message}");
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de consumir un servicio rest genérico de tipo PATCH
        /// </summary>
        /// <typeparam name="T">Objeto a deserializar.</typeparam>
        /// <param name="uri">Identificador de recursos uniforme</param>
        /// <param name="headers">Cabecera específica (opcional)</param>
        /// <returns></returns>
        public static async Task<T> ConsumeDeleteRestService<T>(string uri, Dictionary<string, string> headers = null)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Accept.Clear();

                    if (headers != null)
                        foreach (var header in headers)
                            client.DefaultRequestHeaders.Add(header.Key, header.Value);

                    var deleteRequest = new HttpRequestMessage(new HttpMethod("DELETE"), uri);

                    using (var response = await client.SendAsync(deleteRequest))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            if (response.StatusCode == HttpStatusCode.NoContent)
                                return default(T);
                            else
                            {
                                var content = await response.Content.ReadAsStringAsync();
                                dynamic data = JObject.Parse(content);

                                if (data.data != null)
                                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data.data));
                                else
                                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
                            }
                        }
                        else
                            return default(T);
                    }
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Error en la solicitud HTTP: {e.Message}");
                throw;
            }
            catch (JsonException e)
            {
                Console.WriteLine($"Error al deserializar JSON: {e.Message}");
                throw;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error desconocido: {e.Message}");
                throw;
            }
        }



        /// <summary>
        /// Método que se encarga de crear la carpeta del expediente de pre-instrucción en caso de no existir.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        public static String CrearCarpetaExpedientePreInstruccion(int preInstruccionId)
        {
            var preInstruccionDirectory = ObtenerDirectorioDocumentoPreInstruccion(preInstruccionId);
            if (!Directory.Exists(preInstruccionDirectory))
                Directory.CreateDirectory(preInstruccionDirectory);
            return preInstruccionDirectory;
        }

        /// <summary>
        /// Función que valida si una cadena de texto contiene código HTML
        /// </summary>
        /// <param name="checkString">Texto a validar</param>
        /// <returns></returns>
        public static bool ContainsHTML(string checkString)
        {
            return Regex.IsMatch(checkString, "<(.|\n)*?>");
        }

        /// <summary>
        /// Función que se encarga de calcular las fechas límites dependiendo del tipo de notificacion .
        /// </summary>
        /// <param name="notificacionTipoId">Identificador del tipo de notificacion.</param>
        /// <param name="fechaNotificacion">Fecha de notificación.</param>
        /// <returns></returns>
        public static DateTime CalcularFechaLimiteNotificacion(byte notificacionTipoId, DateTime fechaNotificacion)
        {
            try
            {
                DateTime resultado;
                switch (notificacionTipoId)
                {
                    case (byte)EnumTipoNotificacion.CartaCertificada:
                        resultado = Diccionario.SumarDiaHabil(fechaNotificacion, 3);
                        break;
                    default:
                        resultado = fechaNotificacion;
                        break;
                }
                return resultado;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que obtiene los usuarios fiscal y subrogante
        /// </summary>
        /// <returns></returns>
        public static List<SelectListItem> ObtenerFiscalYSubrogante()
        {
            var fiscal = new SelectListItem() { Value = "27820", Text = "BRUNO RAGLIANTI SEPULVEDA" };
            var subrogante = new SelectListItem() { Value = "13895", Text = "JORGE ALVIÑA AGUAYO (S)" };
            var lstFiscalSubrogante = new List<SelectListItem>
            {
                fiscal,
                subrogante
            };
            return lstFiscalSubrogante;
        }

        /// <summary>
        /// Función que obtiene los usuarios jefatura y subrogante DSC
        /// </summary>
        /// <returns></returns>
        public static List<SelectListItem> ObtenerJefacturaYSubrogante()
        {
            var jefatura = new SelectListItem() { Value = "13843", Text = "DANIEL GARCÉS PAREDES" };
            var subrogante = new SelectListItem() { Value = "13794", Text = "DÁNISA ESTAY VEGA (S)" };
            var subroganteSuplente = new SelectListItem() { Value = "16692", Text = "BARBARA ORELLANA LAVOZ (S)" };
            var lstJefaturaSubrogante = new List<SelectListItem>
            {
                jefatura,
                subrogante,
                subroganteSuplente
            };
            return lstJefaturaSubrogante;
        }

        /// <summary>
        /// Función que obtiene las categorías de clasificación de infracciones
        /// </summary>
        /// <returns></returns>
        public static async Task<List<SelectListItem>> ObtenerCategoriasClasificacionInfraccion()
        {
            var listadoCategoriaClasificacion = await _commonService.CategoriaClasificacionInfraccionFetchAll();
            return listadoCategoriaClasificacion.Select(i => new SelectListItem
            {
                Value = i.CategoriaClasificacionInfraccionId.ToString(CultureInfo.InvariantCulture),
                Text = i.GlosaCategoria.ToString(CultureInfo.InvariantCulture)
            }).ToList();
        }

        /// <summary>
        /// Función que obtiene la maxima superacion de la norma de ruido
        /// </summary>
        /// <param name="antecedentes"></param>
        /// <returns></returns>
        public static async Task<string> ObtieneMaxSuperacionNormaRuido(List<DataTransferObject.Model.Antecedente> antecedentes)
        {
            var informesRuido = await ObtieneInformesRuido(antecedentes);
            if (informesRuido != null && informesRuido.Any(i => (i.SuperacionNorma ?? false) || (i.SuperacionNormaHomologado ?? false)))
                return informesRuido.Where(i => i.MaximaSuperacion != null).Max(i => (int)i.MaximaSuperacion).ToString();
            return string.Empty;
        }

        /// <summary>
        /// Retorna un listado con el resultado de la verificación de la norma de ruido asociados a uno o más procesos de fiscalización
        /// </summary>
        /// <param name="antecedentes">Listado de antecedentes de pre-instrucción o proceso sancionatorio</param>
        /// <returns></returns>
        public static async Task<List<DataTransferObject.Model.InformeResultadoRuido>> ObtieneInformesRuido(List<DataTransferObject.Model.Antecedente> antecedentes)
        {
            IRuidos rRuidos = new RRuidos();
            if (antecedentes.Any(a => a.Tipo == "DFZ"))
                return await rRuidos.GetInformeResultadoRuidoPorProcesoFiscalizacion(antecedentes.Where(a => a.Tipo == "DFZ").Select(p => p.AntecedenteId).ToList());
            return null;
        }

        /// <summary>
        /// Función que serializa un objeto de tipo T en un string xml.
        /// </summary>
        /// <typeparam name="T">Tipo del objeto a serializar</typeparam>
        /// <param name="value">Objeto a serializar</param>
        /// <returns></returns>
        public static string SerializeXmlToString<T>(T value)
        {
            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            var serializer = new XmlSerializer(value.GetType());
            var settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.OmitXmlDeclaration = true;

            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                serializer.Serialize(writer, value, emptyNamespaces);
                return stream.ToString();
            }
        }

        /// <summary>
        /// Función que deserializa un string xml en un objeto de tipo T
        /// </summary>
        /// <typeparam name="T">Tipo de objeto a serializar</typeparam>
        /// <param name="xmlString">Cadena string de objeto xml</param>
        /// <param name="nodeName">Nombre del nodo a deserializar</param>
        /// <returns></returns>
        public static T DeserializeXmlStringToObject<T>(string xmlString, string rootNodeName) where T : class
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T), new XmlRootAttribute(rootNodeName));
            StringReader stringReader = new StringReader(xmlString);
            return (T)serializer.Deserialize(stringReader);
        }

        public static async Task<Participante> ObtenerProcesoFiscalizacionParticipantes(int id)
        {
            var _sisfaRepository = new RSisfa();
            return await _sisfaRepository.GetProcesoFiscalizacionParticipantes(id);
        }
        #endregion
    }
}