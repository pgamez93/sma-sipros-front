using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using LibreriaBaseSma.Base;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sipros.Models.Xml;
using LibreriaBaseSma.Enum;
using Sipros.Models.Enum;
using System.Linq;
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

        public Propuesta Resumen(int id)
        {
            var propuestaDal = new PropuestaDal();
            return propuestaDal.Resumen(id);
        }

        public async Task<int> ObtenerNumeroMemorandum(int anio)
        {
            var url = Functions.ObtenerValorAppSettings("GetNumeroMemorandum");

            dynamic getNumeroMemorandum = new
            {
                Anio = anio,
                ProcesoId = 0,
                MemorandumOrigenId = 0,
                UsuarioId = 0,
            };

            return await SmaHelper.ConsumePostRestService<int>(url, getNumeroMemorandum);
        }

        public async Task<int> SumarNumeroMemorandum(int numeroMemorandum, int anio, int procesoId, int memorandumOrigenId, int usuarioId)
        {
            var url = Functions.ObtenerValorAppSettings("SumarNumeroMemorandum");

            dynamic getNumeroMemorandum = new
            {
                Anio = anio,
                ProcesoId = procesoId,
                MemorandumOrigenId = memorandumOrigenId,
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
                var isHtml = (parrafo.Tipo == "H");

                parrafosMemorandum.Add(new
                {
                    FontFamily = 1,
                    FontColor = "BLACK",
                    FontSize = 10,
                    IsBold = false,
                    Alignment = 1,
                    IsHtmlForPdf = isHtml,
                    Texto = parrafo.Texto
                });
            }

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
                    TieneOrientacionHorizontal = false,
                    TextoCodigoQR = string.Empty,
                    Numero = numeroMemorandum,
                    UsuarioId = usuarioId,
                },
                ContenidoDocumento = new
                {
                    DocumentoEncabezado = new
                    {
                        Titulo = $"Memorándum Derivación DSC N° {numeroMemorandum}/{DateTime.Now.Year}",
                        Subtitulo = string.Empty,
                        Destinatario = new
                        {
                            Nombre = encabezado.Destinatario,
                            Cargo = encabezado.CargoDestinatario
                        },
                        Remitente = new
                        {
                            Nombre = encabezado.Remitente,
                            Cargo = encabezado.CargoRemitente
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
                        Organismo = string.Empty,
                        Sigla = string.Empty,
                    },
                    Siglas = new
                    {
                        UsuarioGeneraPropuesta = usuarioGeneraPropuesta,
                        UsuarioApruebaPropuesta = usuarioApruebaPropuesta,
                    },
                    FirmaDistribucion = new
                    {
                        Distribucion = new List<string>(),
                        Cc = new List<string>(),
                        Adjunto = new List<string>()
                    }
                }
            };            

            var result = await SmaHelper.ConsumePostRestService<bool>(url, derivacion);
            return result;
        }

        private string ObtenerInicialesPorUsuarioId(int? usuarioId)
        {
            var usuario = Functions.ObtenerInformacionUsuario(usuarioId ?? 0) ?? new SmaUsuario();
            return Functions.ObtenerIniciales(usuario.NombreCompleto, ". ");
        }
        #endregion
    }
}