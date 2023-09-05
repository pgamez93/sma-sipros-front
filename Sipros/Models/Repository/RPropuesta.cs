using System;
using System.Linq;
using DataAccessLayer;
using Sipros.Models.Xml;
using Sipros.Models.Enum;
using LibreriaBaseSma.Enum;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using AutenticacionSma.Models.ViewModel;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPropuesta.
    /// </summary>
    public class RPropuesta : IPropuesta
    {
        #region Métodos
        public PropuestaDto GetById(int id)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.GetById(id);
        }

        public PropuestaDto Add(PropuestaDto propuestaDto)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.Add(propuestaDto);
        }

        public PropuestaDto Update(PropuestaDto propuestaDto)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.Update(propuestaDto);
        }

        public IList<Propuesta> ObtenerPropuestas(int antecedenteTipoId = 0, int antecedenteId = 0)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.ObtenerPropuestas(antecedenteTipoId, antecedenteId);
        }

        public IList<Propuesta> ObtenerPropuestasPendientes(int antecedenteTipoId = 0, int antecedenteId = 0, bool incluirResolucion = true)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.ObtenerPropuestasPendientes(antecedenteTipoId, antecedenteId, incluirResolucion);
        }

        public IList<Propuesta> ObtenerPropuestasByPropuestaTipoId(int propuestaTipoId, bool resolucionesRespondidas, int? usuarioResponsableId = null)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.ObtenerPropuestasByPropuestaTipoId(propuestaTipoId, resolucionesRespondidas, usuarioResponsableId);
        }

        public PropuestaTipoDto ObtenerPropuestasTipoById(int propuestaTipoId)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.ObtenerPropuestaTipoById(propuestaTipoId);
        }
        public int GetProcesoSancionByPropuestaPlanificacion(int propuestaId, int antecedenteTipoId)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.GetProcesoSancionByPropuestaPlanificacion(propuestaId, antecedenteTipoId);
        }
        public Propuesta Resumen(int id)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.Resumen(id);
        }

        public async Task<int> ObtenerNumeroMemorandum(int tipoId, int anio)
        {
            var url = Functions.ObtenerValorAppSettings("GetNumeroMemorandum");
            url = url.Replace("{tipoId}", tipoId.ToString()).Replace("{anio}", anio.ToString());
            return await SmaHelper.ConsumeGetRestService<int>(url);
        }

        public async Task<int> SumarNumeroMemorandum(int numeroMemorandum, int anio, int procesoId, int memorandumOrigenId, int memorandumTipoId, int usuarioId)
        {
            var url = Functions.ObtenerValorAppSettings("SumarNumeroMemorandum");

            dynamic getNumeroMemorandum = new
            {
                Anio = anio,
                ProcesoId = procesoId,
                MemorandumOrigenId = memorandumOrigenId,
                MemorandumTipoId = memorandumTipoId,
                UsuarioId = usuarioId,
                Numero = numeroMemorandum
            };

            return await SmaHelper.ConsumePostRestService<int>(url, getNumeroMemorandum);
        }

        public async Task<bool> EnviarPropuesta(Propuesta propuesta, EncabezadoMemorandum encabezado, IList<ParrafoMemorandum> parrafos, int numeroMemorandum, int usuarioId)
        {
            var usuarioGeneraPropuesta = ObtenerInicialesPorUsuarioId(propuesta.ResponsableUsuarioId);
            var usuarioApruebaPropuesta = ObtenerInicialesPorUsuarioId(usuarioId);

            var url = Functions.ObtenerValorAppSettings("DerivacionMemorandum");

            var origenAntecedenteId = propuesta.PropuestaAntecedente.Where(p => p.Origen && p.AntecedenteTipoId == (int)EnumAntecedenteTipo.PreInstruccion).Select(p => p.AntecedenteId).FirstOrDefault();
            var sistemaDestinoId = propuesta.PropuestaDerivacion.SingleOrDefault().SistemaDestinoId;

            var destinoAntecedenteId = propuesta.PropuestaAntecedente.Where(p => !p.Origen && p.AntecedenteTipoId == (int)EnumAntecedenteTipo.ProcesoFiscalizacion).Select(p => p.AntecedenteId).ToList();
            var destinoTipoAntecedenteId = (byte)EnumAntecedenteTipo.ProcesoFiscalizacion;

            var motivosDerivacionId = propuesta.PropuestaMotivo.Select(propuestaMotivo => propuestaMotivo.DevolucionMotivoId).ToList();

            var parrafosMemorandum = new List<dynamic>();
            foreach (var parrafo in parrafos)
            {
                parrafosMemorandum.Add(new
                {
                    RotatePage = false,
                    NewPage = false,
                    IsHtmlForPdf = true,
                    FontFamily = 1,
                    FontColor = "BLACK",
                    FontSize = 10,
                    IsBold = false,
                    Italic = false,
                    Alignment = 4,
                    Text = parrafo.Texto
                });
            }

            parrafosMemorandum.Add(new
            {
                RotatePage = false,
                NewPage = false,
                IsHtmlForPdf = false,
                FontFamily = 1,
                FontColor = "BLACK",
                FontSize = 10,
                IsBold = false,
                Italic = false,
                Alignment = 1,
                Text = "Sin otro particular, le saluda atentamente,"
            });

            /******************Creando lista antecedenteDestinoId*************/
            List<dynamic> listaAntecedenteDestino = new List<dynamic>();
            foreach (var antecedenteId in destinoAntecedenteId)
            {
                listaAntecedenteDestino.Add(new
                {
                    AntecedenteId = antecedenteId,
                    TipoAntecedenteId = destinoTipoAntecedenteId,
                });
            }
            /******************Creando lista antecedenteDestinoId*************/
            dynamic derivacion = new
            {
                PropuestaAntecedenteId = propuesta.PropuestaAntecedente.Where(p => p.Origen && p.AntecedenteTipoId == (int)EnumAntecedenteTipo.PreInstruccion).Select(p => p.PropuestaAntecedenteId).FirstOrDefault(), // antecedente
                SistemaIdOrigen = EnumSistemaSma.Sipros,
                SistemaIdDestino = sistemaDestinoId,
                TipoDerivacion = propuesta.PropuestaTipoId,
                MotivoDerivacion = propuesta.PropuestaDerivacion?[0].MotivoDerivacion,
                MotivoDerivacionId = motivosDerivacionId,
                DestinatarioId = encabezado.DestinatarioId,
                RemitenteId = encabezado.RemitenteId,
                AntecedenteOrigen = new
                {
                    AntecedenteId = origenAntecedenteId,
                    TipoAntecedenteId = EnumAntecedenteTipo.PreInstruccion,
                },
                AntecedenteDestino = listaAntecedenteDestino,
                InformacionDocumento = new
                {
                    NombreArchivo = $"Memorándum Derivación DSC N° {numeroMemorandum}/{DateTime.Now.Year}",
                    TipoDocumento = EnumDocumentoTipo.Memorandum,
                    FechaDocumento = DateTime.Now,
                    EsHorizontal = false,
                    TextoCodigoQR = string.Empty,
                },
                ContenidoDocumento = new
                {
                    DocumentoEncabezado = new
                    {
                        Textos = new List<dynamic>()
                        {
                            new {
                                RotatePage = false,
                                NewPage = false,
                                IsHtmlForPdf = false,
                                FontFamily = 1,
                                FontColor = "BLACK",
                                FontSize = 14,
                                IsBold = true,
                                Italic = false,
                                Alignment = 2,
                                Text = $"MEMORÁNDUM DERIVACIÓN DSC N° {numeroMemorandum}/{DateTime.Now.Year}"
                            }
                        },
                        Remitente = new
                        {
                            Nombre = encabezado.Remitente,
                            Cargo = encabezado.CargoRemitente
                        },
                        Destinatario = new
                        {
                            Nombre = encabezado.Destinatario,
                            Cargo = encabezado.CargoDestinatario
                        },
                        Materia = encabezado.Materia,
                        Antecedente = encabezado.Antecedente,
                        Fecha = DateTime.Now
                    },
                    Parrafos = parrafosMemorandum,
                    Firma = new
                    {
                        Firmante = encabezado.Remitente,
                        Cargo = encabezado.CargoRemitente,
                        Departamento = string.Empty,
                        Organismo = "SUPERINTENDENCIA DEL MEDIO AMBIENTE",
                        Sigla = string.Empty,
                    },
                    Siglas = new
                    {
                        FontSize = 9,
                        Textos = new List<string>()
                        {
                            usuarioGeneraPropuesta,
                            usuarioApruebaPropuesta
                        }
                    },
                    FirmaDistribucion = new
                    {
                        FontSize = 9,
                        Distribucion = new List<string>(),
                        Cc = new List<string>(),
                        Adjunto = new List<string>()
                    }
                },
                NumeroDocumento = numeroMemorandum,
                UsuarioId = usuarioId
            };

            var result = await SmaHelper.ConsumePostRestService<bool>(url, derivacion);
            return result;
        }

        private string ObtenerInicialesPorUsuarioId(int? usuarioId)
        {
            var usuario = Functions.ObtenerInformacionUsuario(usuarioId ?? 0) ?? new SmaUsuario();
            return Functions.ObtenerIniciales(usuario.NombreCompleto, ".");
        }

        public IList<Propuesta> GetPropuestasByFilters(int propuestaOrigenId, int propuestaTipoId, int antecedenteId)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.GetPropuestasByFilters(propuestaOrigenId, propuestaTipoId, antecedenteId);
        }
        #endregion
    }
}