using System;
using System.IO;
using System.Web;
using System.Linq;
using Sipros.Models;
using System.Web.Mvc;
using System.Diagnostics;
using Sipros.Models.Enum;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Threading.Tasks;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using Sipros.Models.ApiRest.Sipros;

namespace Sipros.Services
{
    public class PreInstruccionService : IPreInstruccionService
    {
        private readonly ICommonService _commonService;
        private readonly IPreInstruccion _preInstruccion;
        private readonly IDenunciaService _denunciaService;
        private readonly IPreInstruccionFecha _preInstruccionFecha;
        private readonly IPreInstruccionAccion _preInstruccionAccion;
        private readonly IPreInstruccionDocumento _preInstruccionDocumento;
        private readonly IPreInstruccionAntecedente _preInstruccionAntecedente;

        public PreInstruccionService(ICommonService commonService, IPreInstruccion preInstruccion, IDenunciaService denunciaService, IPreInstruccionFecha preInstruccionFecha, IPreInstruccionAccion preInstruccionAccion, IPreInstruccionDocumento preInstruccionDocumento, IPreInstruccionAntecedente preInstruccionAntecedente)
        {
            _commonService = commonService;
            _preInstruccion = preInstruccion;
            _denunciaService = denunciaService;
            _preInstruccionFecha = preInstruccionFecha;
            _preInstruccionAccion = preInstruccionAccion;
            _preInstruccionDocumento = preInstruccionDocumento;
            _preInstruccionAntecedente = preInstruccionAntecedente;
        }

        #region Methods
        public Boolean ActualizarPreInstruccion(int preInstruccionId, byte preInstruccionEstadoId, DateTime fechaUltimoEstado, int usuarioId, bool procesoPublico = false)
        {
            bool resp = true;
            try
            {
                var preInstruccion = _preInstruccion.GetById(preInstruccionId);
                preInstruccion.PreInstruccionEstadoId = preInstruccionEstadoId;
                preInstruccion.FechaRegistro = fechaUltimoEstado;
                preInstruccion.ProcesoPublico = procesoPublico;
                preInstruccion.UsuarioId = usuarioId;
                _preInstruccion.Update(preInstruccion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                resp = false;
            }
            return resp;
        }

        public Boolean ActualizarPreInstruccion(PreInstruccionDto preInstruccionDto, byte preInstruccionEstadoId, DateTime fechaUltimoEstado, int usuarioId, bool procesoPublico = false)
        {
            bool resp = true;
            try
            {
                preInstruccionDto.PreInstruccionEstadoId = preInstruccionEstadoId;
                preInstruccionDto.FechaRegistro = fechaUltimoEstado;
                preInstruccionDto.ProcesoPublico = procesoPublico;
                preInstruccionDto.UsuarioId = usuarioId;
                _preInstruccion.Update(preInstruccionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                resp = false;
            }
            return resp;
        }

        public async Task<Boolean> ArchivarDenuncia(List<int> denuncias, int tipoArchivoId, PreInstruccionDocumentoDto preInstruccionDocumentoDto, int usuarioId)
        {
            try
            {
                var respList = new List<bool>();
                string fileName = $"{preInstruccionDocumentoDto.InternalFileName}.zip";
                foreach (var denunciaId in denuncias)
                {
                    var copyObj = new
                    {
                        fromBucketName = Functions.ObtenerValorAppSettings("MinioSipros"),
                        fromObjectName = Functions.ObtenerValorAppSettings("MinioSiprosRepoPreInstruccion") + "/" + preInstruccionDocumentoDto.PreInstruccionId + "/" + fileName,
                        destBucketName = Functions.ObtenerValorAppSettings("MinioSiden"),
                        destObjectName = Functions.ObtenerValorAppSettings("MinioSidenRepoDenuncia") + "/" + denunciaId + "/" + fileName
                    };
                    if (await _commonService.CopiarArchivoMinio(copyObj))
                    {
                        var documentoDenuncia = new
                        {
                            denunciaId = denunciaId,
                            denunciaTipoDocumentoId = (int)EnumDenunciaTipoDocumento.Archivo,
                            fechaDocumento = preInstruccionDocumentoDto.FechaDocumento,
                            nombre = preInstruccionDocumentoDto.Nombre,
                            numero = preInstruccionDocumentoDto.Numero,
                            año = preInstruccionDocumentoDto.Año,
                            internalFileName = preInstruccionDocumentoDto.InternalFileName,
                            contentType = preInstruccionDocumentoDto.ContentType,
                            contentLength = preInstruccionDocumentoDto.ContentLength,
                            extensionName = preInstruccionDocumentoDto.ExtensionName,
                            respuesta = true,
                            censurado = true,
                            usuarioId = usuarioId
                        };
                        var agregaDocumento = await _denunciaService.AgregarDocumento(denunciaId, documentoDenuncia);
                        var archivaDenuncia = await _denunciaService.ArchivarDenuncia(denunciaId, tipoArchivoId, usuarioId);
                        if (agregaDocumento && archivaDenuncia)
                        {
                            IAntecedente _antecedente = new Models.Repository.RAntecedente();
                            var denuncia = _antecedente.GetDenunciaById(denunciaId);
                            RegistrarPreInstruccionBitacora(preInstruccionDocumentoDto.PreInstruccionId, $"Se archiva la denuncia {denuncia.Expediente} y se publica en SNIFA los procesos de fiscalización asociados.", usuarioId);
                            respList.Add(true);
                        }
                        else
                            respList.Add(false);
                    }
                    else
                        respList.Add(false);
                }
                return !respList.Any();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public Boolean CambiarEstadoPreInstruccionEnBaseAntecedente(int preInstruccionId, DateTime fecha, int usuarioId)
        {
            if (ValidarAntecedentePreInstruccionEnCurso(preInstruccionId))
                return ActualizarPreInstruccion(preInstruccionId, (byte)EnumPreInstruccionEstado.EnCurso, fecha, usuarioId, true);
            else
                return ActualizarPreInstruccion(preInstruccionId, (byte)EnumPreInstruccionEstado.PublicadoEnSnifa, fecha, usuarioId, true);
        }

        public async Task<List<int>> ObtenerProcesoFiscalizacionDenuncia(int preInstruccionId, List<int> denuncias)
        {
            List<int> listaProcesosAsociadosPreInstruccion = new List<int>();
            foreach (var denunciaId in denuncias)
            {
                var url = Functions.ObtenerValorAppSettings("ProcesoFiscalizacionIdByDenuncia").Replace("{id}", denunciaId.ToString());
                var listaProcesos = await SmaHelper.ConsumeGetRestService<List<int>>(url);

                foreach (var procesoFiscalizacionId in listaProcesos)
                    if (_preInstruccionAntecedente.Exists(preInstruccionId, (int)EnumPreInstruccionAntecedenteTipo.ProcesoFiscalización, procesoFiscalizacionId))
                        listaProcesosAsociadosPreInstruccion.Add(procesoFiscalizacionId);
            }
            return listaProcesosAsociadosPreInstruccion;
        }

        public Boolean PublicarDocumentosPreInstruccion(List<int> preInstruccionDocumentoId, int usuarioId)
        {
            bool resp = true;
            try
            {
                foreach (var item in preInstruccionDocumentoId)
                {
                    var preInstruccionDocumento = _preInstruccionDocumento.GetById(item);
                    preInstruccionDocumento.ProcesoPublico = true;
                    preInstruccionDocumento.Reservado = false;
                    preInstruccionDocumento.UsuarioId = usuarioId;
                    _preInstruccionDocumento.Update(preInstruccionDocumento);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                resp = false;
            }
            return resp;
        }

        public PreInstruccionDocumentoDto PublicarEnSnifaConDenuncia(int preInstruccionId, List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> tipoDevolucionMotivo, FormCollection formCollection, HttpPostedFileBase flDocumento, int usuarioId)
        {
            IRelPropuestaPreInstruccion relPropuestaPreInstruccionRepository = new Models.Repository.RRelPropuestaPreInstruccion();
            var preInstruccionAccion = RegistrarPreInstruccionAccion((byte)EnumPreInstruccionTipoAccion.PublicaciónEnSnifa, relPropuestaPreInstruccionRepository.ObtenerRelacionUltimaPropuestaAprobada(preInstruccionId).RelPropuestaPreInstruccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), formCollection["txtDetalle"].Trim(), usuarioId);
            RegistrarPreInstruccionDevolucion(preInstruccionAccion, tipoDevolucionMotivo, usuarioId);
            RegistrarPreInstruccionFecha(preInstruccionId, (byte)EnumPreInstruccionTipoFecha.PublicaciónEnSnifa, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), usuarioId);
            return RegistrarPreInstruccionAccionDocumento(preInstruccionId, (byte)EnumPreInstruccionTipoDocumento.ResoluciónArchivoDenuncia, preInstruccionAccion.PreInstruccionAccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), !string.IsNullOrEmpty(formCollection["txtNumero"]) ? Convert.ToInt32(formCollection["txtNumero"].Trim()) : (int?)null, !string.IsNullOrEmpty(formCollection["txtAño"]) ? Convert.ToInt16(formCollection["txtAño"].Trim()) : (Int16?)null, flDocumento, usuarioId, true);
        }

        public PreInstruccionAccionDto RegistrarPreInstruccionAccion(byte preInstruccionTipoAccionId, int relPropuestaPreInstruccionId, DateTime fecha, string detalle, int usuarioId)
        {
            var preInstruccionAccion = new PreInstruccionAccionDto
            {
                PreInstruccionTipoAccionId = preInstruccionTipoAccionId,
                RelPropuestaPreInstruccionId = relPropuestaPreInstruccionId,
                Fecha = fecha,
                Detalle = detalle.Trim(),
                FechaRegistro = DateTime.Now,
                EstadoRegistroId = true,
                UsuarioId = usuarioId
            };
            return _preInstruccionAccion.Add(preInstruccionAccion);
        }

        public PreInstruccionFechaDto RegistrarPreInstruccionFecha(int preInstruccionId, byte preInstruccionTipoFechaId, DateTime fecha, int usuarioId)
        {
            var preInstruccionFecha = new PreInstruccionFechaDto
            {
                PreInstruccionTipoFechaId = preInstruccionTipoFechaId,
                PreInstruccionId = preInstruccionId,
                Fecha = fecha,
                FechaRegistro = DateTime.Now,
                EstadoRegistroId = true,
                UsuarioId = usuarioId
            };
            return _preInstruccionFecha.Add(preInstruccionFecha);
        }

        public Int32 RegistrarPreInstruccionDevolucion(PreInstruccionAccionDto preInstruccionAccionDto, List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> tipoDevolucionMotivo, int usuarioId)
        {
            IPreInstruccionDevolucion preInstruccionDevolucionRepository = new Models.Repository.RPreInstruccionDevolucion();
            var preInstruccionDevolucion = new PreInstruccionDevolucionDto
            {
                PreInstruccionAccionId = preInstruccionAccionDto.PreInstruccionAccionId,
                FechaRegistro = DateTime.Now,
                EstadoRegistroId = true,
                UsuarioId = usuarioId
            };
            preInstruccionDevolucion = preInstruccionDevolucionRepository.Add(preInstruccionDevolucion);
            RegistrarPreInstruccionDevolucionMotivo(preInstruccionDevolucion.PreInstruccionDevolucionId, tipoDevolucionMotivo, usuarioId);
            return preInstruccionDevolucion.PreInstruccionDevolucionId;
        }

        private void RegistrarPreInstruccionDevolucionMotivo(int preInstruccionDevolucionId, List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> tipoDevolucionMotivoList, int usuarioId)
        {
            IPreInstruccionDevolucionMotivo preInstruccionDevolucionMotivoRepository = new Models.Repository.RPreInstruccionDevolucionMotivo();
            foreach (var tipoDevolucionMotivo in tipoDevolucionMotivoList)
            {
                var preInstruccionDevolucionMotivo = new PreInstruccionDevolucionMotivoDto
                {
                    PreInstruccionDevolucionId = preInstruccionDevolucionId,
                    TipoDevolucionMotivoId = tipoDevolucionMotivo.TipoDevolucionMotivoId,
                    FechaRegistro = DateTime.Now,
                    EstadoRegistro = true,
                    UsuarioId = usuarioId
                };
                preInstruccionDevolucionMotivoRepository.Add(preInstruccionDevolucionMotivo);
            }
        }

        public PreInstruccionDocumentoDto RegistrarPreInstruccionAccionDocumento(int preInstruccionId, byte preInstruccionTipoDocumentoId, int preInstruccionAccionId, DateTime fechaDocumento, int? numeroDocumento, short? anioDocumento, HttpPostedFileBase flDocumento, int usuarioId, bool procesoPublico = false)
        {
            var preInstruccionDocumento = new PreInstruccionDocumentoDto
            {
                PreInstruccionId = preInstruccionId,
                PreInstruccionTipoDocumentoId = preInstruccionTipoDocumentoId,
                PreInstruccionAccionId = preInstruccionAccionId,
                Orden = (byte)_preInstruccionDocumento.ObtenerProximoOrden(preInstruccionId),
                FechaDocumento = fechaDocumento,
                Nombre = Path.GetFileNameWithoutExtension(flDocumento.FileName),
                Numero = numeroDocumento,
                Año = anioDocumento,
                InternalFileName = Guid.NewGuid().ToString(),
                ContentType = flDocumento.ContentType,
                ContentLength = flDocumento.ContentLength,
                ExtensionName = Path.GetExtension(flDocumento.FileName).ToLower(),
                Comprimido = true,
                UsuarioIdEdicion = usuarioId,
                FechaRegistroEdicion = DateTime.Now,
                Reservado = !procesoPublico,
                ProcesoPublico = procesoPublico,
                EstadoRegistroId = true,
                UsuarioId = usuarioId
            };
            var preInstruccionDirectory = SmaHelper.ObtenerDirectorioDocumentoPreInstruccion(preInstruccionId);
            var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento();
            if (!Directory.Exists(preInstruccionDirectory))
                Directory.CreateDirectory(preInstruccionDirectory);
            var pathZip = Path.Combine(pathDocumentoTemp, preInstruccionDocumento.InternalFileName);
            flDocumento.SaveAs(pathZip);
            if (!IonicZip.ComprimirArchivo(pathZip, preInstruccionDocumento.InternalFileName, preInstruccionDirectory + @"\"))
                throw new Exception($"Ha ocurrido un error al comprimir el archivo {flDocumento.FileName}.");
            return _preInstruccionDocumento.Add(preInstruccionDocumento);
        }

        public PreInstruccionBitacoraDto RegistrarPreInstruccionBitacora(int preInstruccionId, string detalle, int usuarioId)
        {
            IPreInstruccionBitacora _preInstruccionBitacora = new Models.Repository.RPreInstruccionBitacora();
            var preInstruccionBitacora = new PreInstruccionBitacoraDto
            {
                PreInstruccionId = preInstruccionId,
                FechaRegistro = DateTime.Now,
                Detalle = detalle.Trim(),
                EstadoRegistroId = true,
                UsuarioId = usuarioId
            };
            return _preInstruccionBitacora.Add(preInstruccionBitacora);
        }

        public Boolean ValidarAntecedentePreInstruccionEnCurso(int preInstruccionId)
        {
            var resumen = _preInstruccion.Resumen(preInstruccionId);
            return ((resumen.Antecedentes.Any(p => p.Tipo.Equals("DEN") && p.EstadoId == (int)EnumDenunciaEstado.EnCurso)) || (resumen.Antecedentes.Any(p => p.Tipo.Equals("DFZ") && p.EstadoId == (int)EnumProcesoFiscalizacionEstado.DerivadoSancion)));
        }

        public async Task<Boolean> GuardarMemoDesignaFiscalInstructorAsync(int preInstruccionId, DateTime fechaMemo, int usuarioId)
        {
            var url = Functions.ObtenerValorAppSettings("GuardarMemoDesignaFiscalInstructor");
            url = url.Replace("{id}", preInstruccionId.ToString());

            dynamic memorandum = new
            {
                fechaMemo = fechaMemo,
                usuarioId = usuarioId,
            };

            var response = await SmaHelper.ConsumePostRestService<dynamic>(url, memorandum);

            return response.status == 200;
        }

        public async Task<PagedResult<PreInstruccionBaseDTO>> BuscarPreInstruccionAsync(IEnumerable<byte> estadoId, int? unidadFiscalizableId, int? personaId, int? antecedenteId, byte? tipoAntecenteId, int page = 1, int pageSize = 25)
        {
            var headers = new Dictionary<string, string>();
            var url = Functions.ObtenerValorAppSettings("GetPreInstrucciones");
            headers.Add("X-API-Key", Functions.ObtenerValorAppSettings("ApiKeySiprosBackend"));
            if (estadoId != null && estadoId.Any())
                foreach(var estado in estadoId)
                    url += $"&estadoId={estado}";
            if (unidadFiscalizableId != null)
                url += $"&unidadFiscalizableId={unidadFiscalizableId}";
            if (personaId != null)
                url += $"&personaId={personaId}";
            if (antecedenteId != null && tipoAntecenteId != null)
                url += $"&antecedenteId={antecedenteId}&tipoAntecenteId={tipoAntecenteId}";
            url = url.Replace("{page}", page.ToString()).Replace("{pageSize}", pageSize.ToString());
            return await SmaHelper.ConsumeGetRestService<PagedResult<PreInstruccionBaseDTO>>(url, headers: headers);
        }
        #endregion
    }
}