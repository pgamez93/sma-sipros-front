using System;
using System.Net;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using LibreriaBaseSma.Clases;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;
using LibreriaBaseSma.BusquedaService;
using LibreriaBaseSma.DiccionarioService;
using LibreriaBaseSma.UnidadFiscalizableService;
using Organismo = LibreriaBaseSma.Servicios.Organismo;
using ServicioDenuncia = LibreriaBaseSma.SidenService;
using UF = LibreriaBaseSma.Servicios.UnidadFiscalizable;
using Comuna = LibreriaBaseSma.DiccionarioService.Comuna;
using Instrumento = LibreriaBaseSma.Servicios.Instrumento;
using Denuncia = LibreriaBaseSma.BusquedaService.Denuncia;
using SSA = LibreriaBaseSma.Servicios.SeguimientoAmbiental;
using ProcesoSancion = LibreriaBaseSma.SiprosService.ProcesoSancion;
using LibreriaBaseSmaUF = LibreriaBaseSma.Servicios.UnidadFiscalizable;
using UnidadFiscalizable = LibreriaBaseSma.BusquedaService.UnidadFiscalizable;
using SeguimientoAmbiental = LibreriaBaseSma.BusquedaService.SeguimientoAmbiental;

namespace Sipros.Controllers.Universal
{
    [AnonimoSma]
    public class BusquedaController : Controller
    {
        #region Constantes
        public int sistemaSmaId = Functions.ObtenerSistemaId();
        private static readonly int _organismoId = Functions.ObtenerValorAppSettingsInt("OrganismoId");
        private static readonly int _division = Functions.ObtenerValorAppSettingsInt("OrganigramaElementoId");
        #endregion

        #region VISTAS
        /*public ActionResult ProcesoFiscalizacion()
        {
            try
            {
                ILista listas = new RLista();
                IUniversal general = new RUniversal();
                ILista lista = new RLista();
                IProcesoFiscalizacion p = new RProcesoFiscalizacion();

                BusquedaProcesoFiscalizacion filtro = new BusquedaProcesoFiscalizacion();

                if (TempData["fomulario"] != null)
                {
                    filtro = (BusquedaProcesoFiscalizacion)TempData["fomulario"];
                }

                #region ComunasPorRegion
                var fetchAllComuna = Diccionario.FetchAllComuna();

                if (filtro.Region != null)
                {
                    if (filtro.Region.Any())
                    {
                        fetchAllComuna =
                            Diccionario.FetchAllComuna().Where(c => filtro.Region.Contains(c.RegionId)).ToList();
                    }
                }
                #endregion

                #region SubCategoriasPorCategorias
                var fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable();

                if (filtro.Categoria != null)
                {
                    if (filtro.Categoria.Any())
                    {
                        fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable().Where(c => filtro.Categoria.Contains(c.CategoriaEconomicaId)).ToList();
                    }
                }
                #endregion

                List<Funcionario> funcionarios = FuncionarioController.ListaFuncionariosSegunPerfil();

                ViewBag.AgnoCalendario = new MultiSelectList(general.ObtenerListaDeAñosDesc(), "AñoId", "Nombre", filtro.Año); // se genera un ddl con los anos de los PF 
                ViewBag.MesCalendario = new MultiSelectList(general.ObtenerListaDeMeses(), "MesId", "Nombre", filtro.Mes);
                ViewBag.Funcionario = new MultiSelectList(funcionarios, "PersonaId", "NombreCompletoCargo", "ElementoNombre", filtro.Funcionario);// se genera un ddl con los funcionarios 
                ViewBag.OrganismoSectorial = new MultiSelectList(Organismo.OrganismoPublicoLista(true), "OrganismoPublicoId", "Nombre", filtro.Organismo);// se genera un ddl con los Organismos Publicos     
                ViewBag.Origen = new MultiSelectList(listas.OrigenLista(), "OrigenTipoId", "GlosaOrigenTipo", filtro.Origen);
                ViewBag.Etapa = new MultiSelectList(lista.EtapaProcesoFiscalizacionLista(), "ProcesoFiscalizacionEtapaId", "NombreEtapa", filtro.Etapa);
                ViewBag.Estado = new MultiSelectList(lista.EstadoPorEtapaProcesoFiscalizacionLista(filtro.Etapa), "ProcesoFiscalizacionEstadoId", "Nombreestado", filtro.Estado);
                ViewBag.ProcesoId = filtro.Id;
                ViewBag.Expediente = filtro.Expediente;

                //Unidad Fiscalizable
                ViewBag.Region = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", filtro.Region);
                ViewBag.Comuna = new MultiSelectList(fetchAllComuna, "ComunaId", "Nombre", "Region.Nombre", filtro.Comuna);
                ViewBag.Categoria = new MultiSelectList(UF.ObtenerListadoCategoriasUnidadFiscalizable(), "CategoriaEconomicaId", "Nombre", filtro.Categoria);
                ViewBag.SubCategoria = new MultiSelectList(fetchAllSubCategoria, "SubcategoriaEconomicaId", "Nombre", "CategoriaEconomica.Nombre", filtro.SubCategoria);
                ViewBag.UfId = filtro.UfIdTexto;
                ViewBag.UfNombre = filtro.UfIdTextoCompleto;

                //Instrumento
                ViewBag.TipoInstrumento = new MultiSelectList(Instrumento.FetchAllInstrumentoTipo(), "InstrumentoTipoId", "Nombre", filtro.TipoInstrumento);
                ViewBag.IdSea = filtro.IdSea;
                ViewBag.IdSeaTexto = filtro.IdSeaTexto;
                ViewBag.NombreProyecto = filtro.NombreProyecto;

                List<ProcesoFiscalizacionConHtml> procesos = new List<ProcesoFiscalizacionConHtml>();
                if (filtro.PrimeraBusqueda > 0)
                {
                    procesos = p.Tabla(filtro);
                }

                return View(procesos);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }*/

        public ActionResult SeguimientoAmbiental()
        {
            try
            {
                BusquedaSeguimientoSeguimiento filtro = new BusquedaSeguimientoSeguimiento();

                if (TempData["fomulario"] != null)
                {
                    filtro = (BusquedaSeguimientoSeguimiento)TempData["fomulario"];
                }

                #region ComunasPorRegion
                var fetchAllComuna = Diccionario.FetchAllComuna();

                if (filtro.Region != null)
                {
                    if (filtro.Region.Any())
                    {
                        fetchAllComuna =
                            Diccionario.FetchAllComuna().Where(c => filtro.Region.Contains(c.RegionId)).ToList();
                    }
                }
                #endregion

                #region SubCategoriasPorCategorias
                var fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable();

                if (filtro.Categoria != null)
                {
                    if (filtro.Categoria.Any())
                    {
                        fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable().Where(c => filtro.Categoria.Contains(c.CategoriaEconomicaId)).ToList();
                    }
                }
                #endregion

                #region SubComponentesPorComponentes
                var fetchAllSubComponente = Diccionario.ListadoSubcomponenteAmbientalSeguimiento();

                if (filtro.ComponenteAmbiental != null)
                {
                    if (filtro.ComponenteAmbiental.Any())
                    {
                        fetchAllSubComponente = Diccionario.ListadoSubcomponenteAmbientalSeguimiento().Where(c => filtro.ComponenteAmbiental.Contains(c.ComponenteAmbientalId)).ToList();
                    }
                }
                #endregion

                ViewBag.Tipo = false;
                ViewBag.ListadoETFA = new MultiSelectList(ETFA.ListadoETFA(), "Id", "NombreLargo", filtro.ListadoETFA);
                ViewBag.Estado = new MultiSelectList(SSA.ListadoEstado(), "EstadoId", "NombreEstado", filtro.Estado);
                ViewBag.Frecuencia = new MultiSelectList(SSA.ListadoFrecuencia(), "FrecuenciaId", "NombreFrecuencia", filtro.Frecuencia);
                ViewBag.TipoReporte = new MultiSelectList(SSA.ListadoTipoReporte(), "TipoReporteId", "NombreTipoReporte", filtro.TipoReporte);
                ViewBag.ComponenteAmbiental = new MultiSelectList(Diccionario.FetchAllComponenteAmbiental(), "ComponenteAmbientalId", "NombreComponenteAmbiental", filtro.ComponenteAmbiental);
                ViewBag.SubcomponenteAmbiental = new MultiSelectList(fetchAllSubComponente, "SubcomponenteAmbientalSeguimientoId", "NombreSubcomponenteAmbientalSeguimiento", "NombreComponenteAmbiental", filtro.SubcomponenteAmbiental);

                ViewBag.InformeId = filtro.InformeId;
                ViewBag.NombreProyecto = filtro.NombreProyecto;
                ViewBag.RutOrganismoTercero = filtro.RutOrganismoTercero;
                ViewBag.RazonSocial = filtro.RazonSocial;
                ViewBag.FechaInicio = string.Format("{0:dd/MM/yyyy}", filtro.FechaInicioTexto);
                ViewBag.FechaTermino = string.Format("{0:dd/MM/yyyy}", filtro.FechaTerminoTexto);

                //Unidad Fiscalizable
                ViewBag.Region = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", filtro.Region);
                ViewBag.Comuna = new MultiSelectList(fetchAllComuna, "ComunaId", "Nombre", "Region.Nombre", filtro.Comuna);
                ViewBag.Categoria = new MultiSelectList(UF.ObtenerListadoCategoriasUnidadFiscalizable(), "CategoriaEconomicaId", "Nombre", filtro.Categoria);
                ViewBag.SubCategoria = new MultiSelectList(fetchAllSubCategoria, "SubcategoriaEconomicaId", "Nombre", "CategoriaEconomica.Nombre", filtro.SubCategoria);
                ViewBag.UfId = filtro.UfIdTexto;
                ViewBag.UfNombre = filtro.UfIdTextoCompleto;

                //Instrumento
                ViewBag.TipoInstrumento = new MultiSelectList(Instrumento.FetchAllInstrumentoTipo(), "InstrumentoTipoId", "Nombre", filtro.TipoInstrumento);
                ViewBag.IdSea = filtro.IdSea;
                ViewBag.IdSeaTexto = filtro.IdSeaTexto;
                ViewBag.NombreProyecto = filtro.NombreProyecto;


                List<SeguimientoAmbiental> informes = new List<SeguimientoAmbiental>();

                if (filtro.PrimeraBusqueda > 0)
                {
                    informes = Busqueda.ListadoSeguimientoAmbiental(filtro.InformeId, filtro.SubcomponenteAmbientalTexto, filtro.ComponenteAmbientalTexto, filtro.NombreProyecto,
                       filtro.FechaInicioTexto, filtro.FechaTerminoTexto, filtro.ListadoETFATexto, filtro.RutOrganismoTercero,
                       filtro.RazonSocial, filtro.FrecuenciaTexto, filtro.EstadoTexto, filtro.TipoReporteTexto, filtro.TipoInstrumentoTexto,
                       filtro.IdSeaTexto, filtro.UfIdTexto, filtro.RegionTexto);
                }
                ViewBag.PrimeraBusqueda = filtro.PrimeraBusqueda;
                return View(informes);

            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult IncidenteAmbiental()
        {
            try
            {
                BusquedaIncidenteAmbiental filtro = new BusquedaIncidenteAmbiental();

                if (TempData["fomulario"] != null)
                {
                    filtro = (BusquedaIncidenteAmbiental)TempData["fomulario"];
                }

                #region Comunas asociadas a la Region del Incidente
                var fetchAllComuna = Diccionario.FetchAllComuna();

                if (filtro.Region != null)
                {
                    if (filtro.Region.Any())
                    {
                        fetchAllComuna = Diccionario.FetchAllComuna().Where(c => filtro.Region.Contains(c.RegionId)).ToList();
                    }
                }
                #endregion

                #region Comunas asociadas a la Region de la UF
                var fetchAllComunaUF = Diccionario.FetchAllComuna();

                if (filtro.UnidadFiscalizableRegion != null)
                {
                    if (filtro.UnidadFiscalizableRegion.Any())
                    {
                        fetchAllComunaUF = Diccionario.FetchAllComuna().Where(c => filtro.UnidadFiscalizableRegion.Contains(c.RegionId)).ToList();
                    }
                }
                #endregion

                #region SubCategoriasPorCategorias

                var fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable();

                if (filtro.Categoria != null)
                {
                    if (filtro.Categoria.Any())
                    {
                        fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable().Where(c => filtro.Categoria.Contains(c.CategoriaEconomicaId)).ToList();
                    }
                }
                #endregion

                ViewBag.Tipo = false;
                ViewBag.TipoReporteIncidente = new MultiSelectList(SSA.ListadoTipoReporteIncidente(), "TipoReporteIncidenteId", "NombreTipoReporteIncidente", filtro.TipoReporteIncidente);
                ViewBag.TipoIncidente = new MultiSelectList(SSA.ListadoTipoIncidente(), "TipoIncidenteId", "NombreIncidente", filtro.TipoIncidente);
                ViewBag.ComponenteAmbiental = new MultiSelectList(Diccionario.FetchAllComponenteAmbiental(), "ComponenteAmbientalId", "NombreComponenteAmbiental", filtro.ComponenteAmbiental);
                ViewBag.Region = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", filtro.Region);
                ViewBag.Comuna = new MultiSelectList(fetchAllComunaUF, "ComunaId", "Nombre", "Region.Nombre", filtro.Comuna);
                ViewBag.IncidenteId = filtro.IncidenteId;
                ViewBag.FechaInicio = string.Format("{0:dd/MM/yyyy}", filtro.FechaInicioTexto);
                ViewBag.FechaTermino = string.Format("{0:dd/MM/yyyy}", filtro.FechaTerminoTexto);

                //Unidad Fiscalizable
                ViewBag.UnidadFiscalizableRegion = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", filtro.UnidadFiscalizableRegion);
                ViewBag.UnidadFiscalizableComuna = new MultiSelectList(fetchAllComuna, "ComunaId", "Nombre", "Region.Nombre", filtro.UnidadFiscalizableComuna);
                ViewBag.Categoria = new MultiSelectList(UF.ObtenerListadoCategoriasUnidadFiscalizable(), "CategoriaEconomicaId", "Nombre", filtro.Categoria);
                ViewBag.SubCategoria = new MultiSelectList(fetchAllSubCategoria, "SubcategoriaEconomicaId", "Nombre", "CategoriaEconomica.Nombre", filtro.SubCategoria);
                ViewBag.UfId = filtro.UfIdTexto;
                ViewBag.UfNombre = filtro.UfIdTextoCompleto;

                //Instrumento
                ViewBag.TipoInstrumento = new MultiSelectList(Instrumento.FetchAllInstrumentoTipo(), "InstrumentoTipoId", "Nombre", filtro.TipoInstrumento);
                ViewBag.IdSea = filtro.IdSea;
                ViewBag.IdSeaTexto = filtro.IdSeaTexto;
                ViewBag.NombreProyecto = filtro.NombreProyectoTexto;

                List<IncidenteAmbiental> incidentes = new List<IncidenteAmbiental>();

                if (filtro.PrimeraBusqueda > 0)
                {
                    incidentes = Busqueda.ListadoIncidenteAmbiental(filtro.IncidenteId, filtro.ComponenteAmbientalTexto, filtro.NombreProyectoTexto,
                    filtro.FechaInicioTexto, filtro.FechaTerminoTexto, filtro.RegionTexto, filtro.ComunaTexto, filtro.TipoReporteIncidenteTexto, filtro.TipoIncidenteTexto,
                    filtro.IdSeaTexto, filtro.UfIdTexto, filtro.UnidadFiscalizableRegionTexto, filtro.UnidadFiscalizableComunaTexto, filtro.CategoriaTexto, filtro.SubCategoriaTexto, filtro.TipoInstrumentoTexto);
                }

                ViewBag.PrimeraBusqueda = filtro.PrimeraBusqueda;

                return View(incidentes);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult RCA()
        {
            try
            {
                IUniversal general = new RUniversal();
                BusquedaRca filtro = new BusquedaRca();

                if (TempData["fomulario"] != null)
                {
                    filtro = (BusquedaRca)TempData["fomulario"];
                }

                #region ComunasPorRegion
                var fetchAllComuna = Diccionario.FetchAllComuna();

                if (filtro.Region != null)
                {
                    if (filtro.Region.Any())
                    {
                        fetchAllComuna =
                            Diccionario.FetchAllComuna().Where(c => filtro.Region.Contains(c.RegionId)).ToList();
                    }
                }
                #endregion

                #region SubCategoriasPorCategorias
                var fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable();

                if (filtro.Categoria != null)
                {
                    if (filtro.Categoria.Any())
                    {
                        fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable().Where(c => filtro.Categoria.Contains(c.CategoriaEconomicaId)).ToList();
                    }
                }
                #endregion

                ViewBag.Tipo = false;
                ViewBag.Agno = new MultiSelectList(general.ObtenerListaDeAñosDesc(1996), "AñoId", "Nombre", filtro.Agno);// se genera un ddl con los anos 
                ViewBag.Autoridad = new MultiSelectList(Instrumento.GetAutoridadRca(), "AutoridadId", "NombreAutoridad", filtro.Autoridad);
                ViewBag.RegionRCA = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", filtro.RegionRCA);
                ViewBag.NombreProyecto = filtro.NombreProyecto;
                ViewBag.IdSea = filtro.IdSea;
                ViewBag.Numero = filtro.Numero;

                //Unidad Fiscalizable
                ViewBag.Region = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", filtro.Region);
                ViewBag.Comuna = new MultiSelectList(fetchAllComuna, "ComunaId", "Nombre", "Region.Nombre", filtro.Comuna);
                ViewBag.Categoria = new MultiSelectList(UF.ObtenerListadoCategoriasUnidadFiscalizable(), "CategoriaEconomicaId", "Nombre", filtro.Categoria);
                ViewBag.SubCategoria = new MultiSelectList(fetchAllSubCategoria, "SubcategoriaEconomicaId", "Nombre", "CategoriaEconomica.Nombre", filtro.SubCategoria);
                ViewBag.UfId = filtro.UfIdTexto;
                ViewBag.UfNombre = filtro.UfIdTextoCompleto;

                List<LibreriaBaseSma.BusquedaService.Instrumento> rca = new List<LibreriaBaseSma.BusquedaService.Instrumento>();

                if (filtro.PrimeraBusqueda > 0)
                {
                    rca = Busqueda.ListadoRca(filtro);
                }

                ViewBag.PrimeraBusqueda = filtro.PrimeraBusqueda;

                return View(rca);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }

        }

        public ActionResult UnidadFiscalizable()
        {
            try
            {
                BusquedaUnidadFiscalizable filtro = new BusquedaUnidadFiscalizable();

                if (TempData["fomulario"] != null)
                {
                    filtro = (BusquedaUnidadFiscalizable)TempData["fomulario"];
                }

                #region ComunasPorRegion
                var fetchAllComuna = Diccionario.FetchAllComuna();

                if (filtro.Region != null)
                {
                    if (filtro.Region.Any())
                    {
                        fetchAllComuna =
                            Diccionario.FetchAllComuna().Where(c => filtro.Region.Contains(c.RegionId)).ToList();
                    }
                }
                #endregion

                #region SubCategoriasPorCategorias
                var fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable();

                if (filtro.Categoria != null)
                {
                    if (filtro.Categoria.Any())
                    {
                        fetchAllSubCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable().Where(c => filtro.Categoria.Contains(c.CategoriaEconomicaId)).ToList();
                    }
                }
                #endregion



                ViewBag.Tipo = false;
                ViewBag.NombreProyecto = filtro.NombreProyecto;
                ViewBag.RutSujetoRegulado = filtro.RutSujetoRegulado;
                ViewBag.SujetoRegulado = filtro.NombreRazonSocial;


                //Unidad Fiscalizable
                ViewBag.Region = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", filtro.Region);
                ViewBag.Comuna = new MultiSelectList(fetchAllComuna, "ComunaId", "Nombre", "Region.Nombre", filtro.Comuna);
                ViewBag.Categoria = new MultiSelectList(UF.ObtenerListadoCategoriasUnidadFiscalizable(), "CategoriaEconomicaId", "Nombre", filtro.Categoria);
                ViewBag.SubCategoria = new MultiSelectList(fetchAllSubCategoria, "SubcategoriaEconomicaId", "Nombre", "CategoriaEconomica.Nombre", filtro.SubCategoria);
                ViewBag.UnidadFiscalizableId = filtro.UnidadFiscalizableIdTexto;
                ViewBag.NombreRazonSocial = filtro.NombreRazonSocial;
                ViewBag.PalabraClave = filtro.PalabraClave;

                //Instrumento
                List<int> lista = new List<int>() { 2, 3, 4, 6, 8, 9, 11, 14, 15, 16 };

                ViewBag.TipoInstrumento = new MultiSelectList(Instrumento.ObtenerListaInstrumentos(lista), "InstrumentoSmaId", "DescripcionLarga", "TipoInstrumento");
                //ViewBag.TipoInstrumento = new MultiSelectList(Instrumento.ObtenerListaInstrumentos(), "InstrumentoTipoId", "Nombre", filtro.TipoInstrumento);
                ViewBag.IdSea = filtro.IdSea;
                ViewBag.IdSeaTexto = filtro.IdSeaTexto;
                ViewBag.NombreProyecto = filtro.NombreProyecto;


                List<UnidadFiscalizable> unidades = new List<UnidadFiscalizable>();

                if (filtro.PrimeraBusqueda > 0)
                {
                    unidades = Busqueda.ListadoUnidadFiscalizable(filtro.UnidadFiscalizableIdTexto, filtro.PalabraClave, filtro.NombreRazonSocial, filtro.RutSujetoRegulado, filtro.RegionTexto, filtro.ComunaTexto,
                       filtro.CategoriaTexto, filtro.SubCategoriaTexto, filtro.NombreProyecto, filtro.TipoInstrumentoTexto, filtro.IdSeaTexto);
                }
                ViewBag.PrimeraBusqueda = filtro.PrimeraBusqueda;
                return View(unidades);

            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult Denuncia()
        {
            try
            {
                BusquedaDenuncia filtro = new BusquedaDenuncia();

                if (TempData["fomulario"] != null)
                {
                    filtro = (BusquedaDenuncia)TempData["fomulario"];
                }

                #region ComunasPorRegion
                var fetchAllComuna = Diccionario.FetchAllComuna();

                if (filtro.Region != null)
                {
                    if (filtro.Region.Any())
                    {
                        fetchAllComuna =
                            Diccionario.FetchAllComuna().Where(c => filtro.Region.Contains(c.RegionId)).ToList();
                    }
                }

                var fetchAllComunaDenuncia = Diccionario.FetchAllComuna();

                if (filtro.RegionDenuncia != null)
                {
                    if (filtro.RegionDenuncia.Any())
                    {
                        fetchAllComunaDenuncia =
                            Diccionario.FetchAllComuna().Where(c => filtro.RegionDenuncia.Contains(c.RegionId)).ToList();
                    }
                }
                #endregion
                //Denuncia
                ViewBag.Tipo = false;
                ViewBag.DenunciaId = filtro.DenunciaId;
                ViewBag.NombreDenuncia = filtro.NombreDenunciaTexto;
                ViewBag.ExpedienteDenuncia = filtro.ExpedienteDenunciaTexto;
                ViewBag.RegionDenuncia = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", filtro.RegionDenuncia);
                ViewBag.ComunaDenuncia = new MultiSelectList(fetchAllComunaDenuncia, "ComunaId", "Nombre", "Region.Nombre", filtro.ComunaDenuncia);

                //Denunciante
                ViewBag.NombreDenunciante = filtro.NombreDenuncianteTexto;
                ViewBag.RutDenunciante = filtro.RutDenuncianteTexto;

                //Unidad Fiscalizable
                ViewBag.Region = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", filtro.Region);
                ViewBag.Comuna = new MultiSelectList(fetchAllComuna, "ComunaId", "Nombre", "Region.Nombre", filtro.Comuna);
                ViewBag.UfId = filtro.UfIdTexto;
                ViewBag.UfNombre = filtro.UfIdTextoCompleto;

                //ProcesoSancion
                ViewBag.ExpedienteSancion = filtro.ExpedienteSancionTexto;

                //ProcesoFiscalizacion
                ViewBag.ProcesoFiscalizacionId = filtro.ProcesoFiscalizacionIdTexto;
                ViewBag.ExpedienteProcesoFiscalizacion = filtro.ExpedienteProcesoFiscalizacionTexto;

                List<Denuncia> denuncias = new List<Denuncia>();

                if (filtro.PrimeraBusqueda > 0)
                {
                    denuncias = Busqueda.ListadoDenuncias(
                                                null,
                                                filtro.ExpedienteDenunciaTexto,
                                                filtro.NombreDenunciaTexto,
                                                filtro.RegionDenunciaTexto,
                                                filtro.ComunaDenunciaTexto,
                                                filtro.ExpedienteSancionTexto,
                                                filtro.UfIdTexto,
                                                filtro.RegionTexto,
                                                filtro.ComunaTexto,
                                                filtro.RutDenuncianteTexto,
                                                filtro.NombreDenuncianteTexto,
                                                filtro.ProcesoFiscalizacionIdTexto,
                                                filtro.ExpedienteProcesoFiscalizacionTexto);
                }
                ViewBag.PrimeraBusqueda = filtro.PrimeraBusqueda;
                return View(denuncias);

            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] =
                    "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }
        #endregion

        #region FILTROS
        [HttpPost]
        public ActionResult FiltrarSeguimientoAmbiental(FormCollection formulario)
        {
            try
            {
                BusquedaSeguimientoSeguimiento form = new BusquedaSeguimientoSeguimiento();

                if (!string.IsNullOrEmpty(formulario["PrimeraBusqueda"]))
                {
                    form.PrimeraBusqueda = Convert.ToInt32(formulario["PrimeraBusqueda"]);
                }

                if (!string.IsNullOrEmpty(formulario["InformeId"]))
                {
                    form.InformeId = Convert.ToInt32(formulario["InformeId"]);
                }

                if (!string.IsNullOrEmpty(formulario["Estado"]))
                {
                    form.Estado = (formulario["Estado"]).Split(',').Select(int.Parse).ToList();
                    form.EstadoTexto = formulario["Estado"];
                }

                if (!string.IsNullOrEmpty(formulario["ComponenteAmbiental"]))
                {
                    form.ComponenteAmbiental = (formulario["ComponenteAmbiental"]).Split(',').Select(int.Parse).ToList();
                    form.ComponenteAmbientalTexto = formulario["ComponenteAmbiental"];
                }

                if (!string.IsNullOrEmpty(formulario["SubcomponenteAmbiental"]))
                {
                    form.SubcomponenteAmbiental = (formulario["SubcomponenteAmbiental"]).Split(',').Select(int.Parse).ToList();
                    form.SubcomponenteAmbientalTexto = formulario["SubcomponenteAmbiental"];
                }

                if (!string.IsNullOrEmpty(formulario["TipoReporte"]))
                {
                    form.TipoReporte = (formulario["TipoReporte"]).Split(',').Select(int.Parse).ToList();
                    form.TipoReporteTexto = formulario["TipoReporte"];
                }

                if (!string.IsNullOrEmpty(formulario["Frecuencia"]))
                {
                    form.Frecuencia = (formulario["Frecuencia"]).Split(',').Select(int.Parse).ToList();
                    form.FrecuenciaTexto = formulario["Frecuencia"];
                }

                if (!string.IsNullOrEmpty(formulario["Inicio"]))
                {
                    var date = Convert.ToDateTime(formulario["Inicio"]);
                    if (date != DateTime.MinValue)
                    {
                        form.FechaInicio = Convert.ToDateTime(formulario["Inicio"]);
                        form.FechaInicioTexto = string.Format("{0:dd/MM/yyyy}", date);
                    }
                }

                if (!string.IsNullOrEmpty(formulario["Termino"]))
                {
                    var date = Convert.ToDateTime(formulario["Termino"]);
                    if (date != DateTime.MinValue)
                    {
                        form.FechaTermino = Convert.ToDateTime(formulario["Termino"]);
                        form.FechaTerminoTexto = string.Format("{0:dd/MM/yyyy}", date);
                    }
                }

                if (!string.IsNullOrEmpty(formulario["ListadoETFA"]))
                {
                    form.ListadoETFA = (formulario["ListadoETFA"]).Split(',').Select(int.Parse).ToList();
                    form.ListadoETFATexto = formulario["ListadoETFA"];
                }

                if (!string.IsNullOrEmpty(formulario["RutOrganismoTercero"]))
                {
                    form.RutOrganismoTercero = formulario["RutOrganismoTercero"];
                }

                if (!string.IsNullOrEmpty(formulario["RazonSocial"]))
                {
                    form.RazonSocial = formulario["RazonSocial"];
                }

                if (!string.IsNullOrEmpty(formulario["unidadFiscalizableId"]))
                {
                    form.UfId = (formulario["unidadFiscalizableId"]).Split(',').Select(int.Parse).ToList();
                    form.UfIdTexto = formulario["unidadFiscalizableId"];
                    form.UfIdTextoCompleto = formulario["unidadFiscalizable"];
                }

                if (!string.IsNullOrEmpty(formulario["Region"]))
                {
                    form.Region = (formulario["Region"]).Split(',').Select(int.Parse).ToList();
                    form.RegionTexto = formulario["Region"];
                }

                if (!string.IsNullOrEmpty(formulario["Comuna"]))
                {
                    form.Comuna = (formulario["Comuna"]).Split(',').Select(int.Parse).ToList();
                    form.ComunaTexto = formulario["Comuna"];
                }

                if (!string.IsNullOrEmpty(formulario["Categoria"]))
                {
                    form.Categoria = (formulario["Categoria"]).Split(',').Select(int.Parse).ToList();
                    form.CategoriaTexto = formulario["Categoria"];
                }

                if (!string.IsNullOrEmpty(formulario["SubCategoria"]))
                {
                    form.SubCategoria = (formulario["SubCategoria"]).Split(',').Select(int.Parse).ToList();
                    form.SubCategoriaTexto = formulario["SubCategoria"];
                }

                if (!string.IsNullOrEmpty(formulario["idSea"]))
                {
                    form.IdSea = (formulario["idSea"]).Split(',').Select(long.Parse).ToList();
                    form.IdSeaTexto = formulario["idSea"];
                }

                if (!string.IsNullOrEmpty(formulario["NombreProyecto"]))
                {
                    form.NombreProyecto = formulario["NombreProyecto"];
                }

                if (!string.IsNullOrEmpty(formulario["TipoInstrumento"]))
                {
                    form.TipoInstrumento = (formulario["TipoInstrumento"]).Split(',').Select(int.Parse).ToList();
                    form.TipoInstrumentoTexto = formulario["TipoInstrumento"];
                }

                TempData["fomulario"] = form;

                return RedirectToAction("SeguimientoAmbiental", "Busqueda");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult FiltrarIncidenteAmbiental(FormCollection formulario)
        {
            try
            {
                BusquedaIncidenteAmbiental form = new BusquedaIncidenteAmbiental();


                if (!string.IsNullOrEmpty(formulario["PrimeraBusqueda"]))
                {
                    form.PrimeraBusqueda = Convert.ToInt32(formulario["PrimeraBusqueda"]);
                }

                //INCIDENTE
                if (!string.IsNullOrEmpty(formulario["IncidenteId"]))
                {
                    form.IncidenteId = Convert.ToInt32(formulario["IncidenteId"]);
                }

                if (!string.IsNullOrEmpty(formulario["ComponenteAmbiental"]))
                {
                    form.ComponenteAmbiental = (formulario["ComponenteAmbiental"]).Split(',').Select(int.Parse).ToList();
                    form.ComponenteAmbientalTexto = formulario["ComponenteAmbiental"];
                }

                if (!string.IsNullOrEmpty(formulario["TipoReporteIncidente"]))
                {
                    form.TipoReporteIncidente = (formulario["TipoReporteIncidente"]).Split(',').Select(int.Parse).ToList();
                    form.TipoReporteIncidenteTexto = formulario["TipoReporteIncidente"];
                }

                if (!string.IsNullOrEmpty(formulario["TipoIncidente"]))
                {
                    form.TipoIncidente = (formulario["TipoIncidente"]).Split(',').Select(int.Parse).ToList();
                    form.TipoIncidenteTexto = formulario["TipoIncidente"];
                }


                if (!string.IsNullOrEmpty(formulario["Region"]))
                {
                    form.Region = (formulario["Region"]).Split(',').Select(int.Parse).ToList();
                    form.RegionTexto = formulario["Region"];
                }

                if (!string.IsNullOrEmpty(formulario["Comuna"]))
                {
                    form.Comuna = (formulario["Comuna"]).Split(',').Select(int.Parse).ToList();
                    form.ComunaTexto = formulario["Comuna"];
                }

                if (!string.IsNullOrEmpty(formulario["Inicio"]))
                {
                    var date = Convert.ToDateTime(formulario["Inicio"]);
                    if (date != DateTime.MinValue)
                    {
                        form.FechaInicio = Convert.ToDateTime(formulario["Inicio"]);
                        form.FechaInicioTexto = string.Format("{0:dd/MM/yyyy}", date);
                    }
                }

                if (!string.IsNullOrEmpty(formulario["Termino"]))
                {
                    var date = Convert.ToDateTime(formulario["Termino"]);
                    if (date != DateTime.MinValue)
                    {
                        form.FechaTermino = Convert.ToDateTime(formulario["Termino"]);
                        form.FechaTerminoTexto = string.Format("{0:dd/MM/yyyy}", date);
                    }
                }

                //UNIDAD FISCALIZABLE

                if (!string.IsNullOrEmpty(formulario["unidadFiscalizableId"]))
                {
                    form.UfId = (formulario["unidadFiscalizableId"]).Split(',').Select(int.Parse).ToList();
                    form.UfIdTexto = formulario["unidadFiscalizableId"];
                    form.UfIdTextoCompleto = formulario["unidadFiscalizable"];
                }


                if (!string.IsNullOrEmpty(formulario["UnidadFiscalizableRegion"]))
                {
                    form.UnidadFiscalizableRegion = (formulario["UnidadFiscalizableRegion"]).Split(',').Select(int.Parse).ToList();
                    form.UnidadFiscalizableRegionTexto = formulario["UnidadFiscalizableRegion"];
                }

                if (!string.IsNullOrEmpty(formulario["UnidadFiscalizableComuna"]))
                {
                    form.UnidadFiscalizableComuna = (formulario["UnidadFiscalizableComuna"]).Split(',').Select(int.Parse).ToList();
                    form.UnidadFiscalizableComunaTexto = formulario["UnidadFiscalizableComuna"];
                }

                if (!string.IsNullOrEmpty(formulario["Subcategoria"]))
                {
                    form.SubCategoria = (formulario["Subcategoria"]).Split(',').Select(int.Parse).ToList();
                    form.SubCategoriaTexto = formulario["Subcategoria"];
                }

                if (!string.IsNullOrEmpty(formulario["Categoria"]))
                {
                    form.Categoria = (formulario["Categoria"]).Split(',').Select(int.Parse).ToList();
                    form.CategoriaTexto = formulario["Categoria"];
                }


                //INSTRUMENTOS

                if (!string.IsNullOrEmpty(formulario["idSea"]))
                {
                    form.IdSea = (formulario["idSea"]).Split(',').Select(long.Parse).ToList();
                    form.IdSeaTexto = formulario["idSea"];
                }

                if (!string.IsNullOrEmpty(formulario["NombreProyecto"]))
                {
                    form.NombreProyectoTexto = formulario["NombreProyecto"];
                }

                if (!string.IsNullOrEmpty(formulario["TipoInstrumento"]))
                {
                    form.TipoInstrumento = (formulario["TipoInstrumento"]).Split(',').Select(int.Parse).ToList();
                    form.TipoInstrumentoTexto = formulario["TipoInstrumento"];
                }


                TempData["fomulario"] = form;

                return RedirectToAction("IncidenteAmbiental", "Busqueda");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult FiltrarRca(FormCollection formulario)
        {
            try
            {
                BusquedaRca form = new BusquedaRca();

                if (!string.IsNullOrEmpty(formulario["PrimeraBusqueda"]))
                {
                    form.PrimeraBusqueda = Convert.ToInt32(formulario["PrimeraBusqueda"]);
                }

                if (!string.IsNullOrEmpty(formulario["NombreProyecto"]))
                {
                    form.NombreProyecto = formulario["NombreProyecto"];
                }

                if (!string.IsNullOrEmpty(formulario["Numero"]))
                {
                    form.Numero = formulario["Numero"];
                }

                if (!string.IsNullOrEmpty(formulario["Agno"]))
                {
                    form.Agno = (formulario["Agno"]).Split(',').Select(int.Parse).ToList();
                    form.AgnoTexto = formulario["Agno"];
                }

                if (!string.IsNullOrEmpty(formulario["Autoridad"]))
                {
                    form.Autoridad = (formulario["Autoridad"]).Split(',').Select(int.Parse).ToList();
                    form.AutoridadTexto = formulario["Autoridad"];
                }

                if (!string.IsNullOrEmpty(formulario["idSea"]))
                {
                    form.IdSea = formulario["idSea"];
                }

                if (!string.IsNullOrEmpty(formulario["RegionRCA"]))
                {
                    form.RegionRCA = (formulario["RegionRCA"]).Split(',').Select(int.Parse).ToList();
                    form.RegionRCATexto = formulario["RegionRCA"];
                }

                if (!string.IsNullOrEmpty(formulario["unidadFiscalizableId"]))
                {
                    form.UfId = (formulario["unidadFiscalizableId"]).Split(',').Select(int.Parse).ToList();
                    form.UfIdTexto = formulario["unidadFiscalizableId"];
                    form.UfIdTextoCompleto = formulario["unidadFiscalizable"];
                }

                if (!string.IsNullOrEmpty(formulario["Region"]))
                {
                    form.Region = (formulario["Region"]).Split(',').Select(int.Parse).ToList();
                    form.RegionTexto = formulario["Region"];
                }

                if (!string.IsNullOrEmpty(formulario["Comuna"]))
                {
                    form.Comuna = (formulario["Comuna"]).Split(',').Select(int.Parse).ToList();
                    form.ComunaTexto = formulario["Comuna"];
                }

                if (!string.IsNullOrEmpty(formulario["Categoria"]))
                {
                    form.Categoria = (formulario["Categoria"]).Split(',').Select(int.Parse).ToList();
                    form.CategoriaTexto = formulario["Categoria"];
                }

                if (!string.IsNullOrEmpty(formulario["SubCategoria"]))
                {
                    form.SubCategoria = (formulario["SubCategoria"]).Split(',').Select(int.Parse).ToList();
                    form.SubCategoriaTexto = formulario["SubCategoria"];
                }
                TempData["fomulario"] = form;

                return RedirectToAction("RCA", "Busqueda");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult FiltrarUnidadFiscalizable(FormCollection formulario)
        {
            try
            {
                BusquedaUnidadFiscalizable form = new BusquedaUnidadFiscalizable();

                if (!string.IsNullOrEmpty(formulario["PrimeraBusqueda"]))
                {
                    form.PrimeraBusqueda = Convert.ToInt32(formulario["PrimeraBusqueda"]);
                }

                if (!string.IsNullOrEmpty(formulario["UnidadFiscalizableId"]))
                {
                    form.UnidadFiscalizableId = (formulario["UnidadFiscalizableId"]).Split(',').Select(int.Parse).ToList();
                    form.UnidadFiscalizableIdTexto = formulario["UnidadFiscalizableId"];
                }

                if (!string.IsNullOrEmpty(formulario["PalabraClave"]))
                {
                    form.PalabraClave = formulario["PalabraClave"];
                }

                if (!string.IsNullOrEmpty(formulario["RutSujetoRegulado"]))
                {
                    form.RutSujetoRegulado = formulario["RutSujetoRegulado"];
                }

                if (!string.IsNullOrEmpty(formulario["NombreRazonSocial"]))
                {
                    form.NombreRazonSocial = formulario["NombreRazonSocial"];
                }

                if (!string.IsNullOrEmpty(formulario["Region"]))
                {
                    form.Region = (formulario["Region"]).Split(',').Select(int.Parse).ToList();
                    form.RegionTexto = formulario["Region"];
                }

                if (!string.IsNullOrEmpty(formulario["Comuna"]))
                {
                    form.Comuna = (formulario["Comuna"]).Split(',').Select(int.Parse).ToList();
                    form.ComunaTexto = formulario["Comuna"];
                }

                if (!string.IsNullOrEmpty(formulario["Categoria"]))
                {
                    form.Categoria = (formulario["Categoria"]).Split(',').Select(int.Parse).ToList();
                    form.CategoriaTexto = formulario["Categoria"];
                }

                if (!string.IsNullOrEmpty(formulario["SubCategoria"]))
                {
                    form.SubCategoria = (formulario["SubCategoria"]).Split(',').Select(int.Parse).ToList();
                    form.SubCategoriaTexto = formulario["SubCategoria"];
                }

                if (!string.IsNullOrEmpty(formulario["idSea"]))
                {
                    form.IdSea = (formulario["idSea"]).Split(',').Select(long.Parse).ToList();
                    form.IdSeaTexto = formulario["idSea"];
                }

                if (!string.IsNullOrEmpty(formulario["NombreProyecto"]))
                {
                    form.NombreProyecto = formulario["NombreProyecto"];
                }

                if (!string.IsNullOrEmpty(formulario["TipoInstrumento"]))
                {
                    form.TipoInstrumento = (formulario["TipoInstrumento"]).Split(',').Select(int.Parse).ToList();
                    form.TipoInstrumentoTexto = formulario["TipoInstrumento"];
                }

                TempData["fomulario"] = form;

                return RedirectToAction("UnidadFiscalizable", "Busqueda");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult FiltrarDenuncia(FormCollection formulario)
        {
            try
            {
                BusquedaDenuncia form = new BusquedaDenuncia();

                if (!string.IsNullOrEmpty(formulario["PrimeraBusqueda"]))
                {
                    form.PrimeraBusqueda = Convert.ToInt32(formulario["PrimeraBusqueda"]);
                }

                //DENUNCIA

                if (!string.IsNullOrEmpty(formulario["ExpedienteDenuncia"]))
                {
                    form.ExpedienteDenunciaTexto = formulario["ExpedienteDenuncia"].Trim();
                }

                if (!string.IsNullOrEmpty(formulario["NombreDenuncia"]))
                {
                    form.NombreDenunciaTexto = formulario["NombreDenuncia"];
                }

                if (!string.IsNullOrEmpty(formulario["RegionDenuncia"]))
                {
                    form.RegionDenuncia = (formulario["RegionDenuncia"]).Split(',').Select(int.Parse).ToList();
                    form.RegionDenunciaTexto = formulario["RegionDenuncia"];
                }

                if (!string.IsNullOrEmpty(formulario["ComunaDenuncia"]))
                {
                    form.ComunaDenuncia = (formulario["ComunaDenuncia"]).Split(',').Select(int.Parse).ToList();
                    form.ComunaDenunciaTexto = formulario["ComunaDenuncia"];
                }

                //UNIDAD FISCALIZABLE
                if (!string.IsNullOrEmpty(formulario["unidadFiscalizableId"]))
                {
                    form.UfId = (formulario["unidadFiscalizableId"]).Split(',').Select(int.Parse).ToList();
                    form.UfIdTexto = formulario["unidadFiscalizableId"];
                    form.UfIdTextoCompleto = formulario["unidadFiscalizable"];
                }

                if (!string.IsNullOrEmpty(formulario["Region"]))
                {
                    form.Region = (formulario["Region"]).Split(',').Select(int.Parse).ToList();
                    form.RegionTexto = formulario["Region"];
                }

                if (!string.IsNullOrEmpty(formulario["Comuna"]))
                {
                    form.Comuna = (formulario["Comuna"]).Split(',').Select(int.Parse).ToList();
                    form.ComunaTexto = formulario["Comuna"];
                }

                //DENUNCIANTE
                if (!string.IsNullOrEmpty(formulario["NombreDenunciante"]))
                {
                    form.NombreDenuncianteTexto = formulario["NombreDenunciante"];
                }
                if (!string.IsNullOrEmpty(formulario["RutDenunciante"]))
                {
                    form.RutDenuncianteTexto = formulario["RutDenunciante"].Trim();
                }

                // PROCESO SANCION
                if (!string.IsNullOrEmpty(formulario["ExpedienteSancion"]))
                {
                    form.ExpedienteSancionTexto = formulario["ExpedienteSancion"].Trim();
                }

                //PROCESO FISCALIZACION
                if (!string.IsNullOrEmpty(formulario["ProcesoFiscalizacionId"]))
                {
                    form.ProcesoFiscalizacionIdTexto = formulario["ProcesoFiscalizacionId"].Trim();
                }

                if (!string.IsNullOrEmpty(formulario["ExpedienteProcesoFiscalizacion"]))
                {
                    form.ExpedienteProcesoFiscalizacionTexto = formulario["ExpedienteProcesoFiscalizacion"].Trim();
                }


                TempData["fomulario"] = form;

                return RedirectToAction("Denuncia", "Busqueda");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }
        #endregion

        #region JSON
        //[AnonimoSma, HttpPost]
        //public JsonResult ObtenerComunasPorRegion(int regionId)
        //{
        //    try
        //    {
        //        var listadoComuna = Diccionario.FetchAllComuna(regionId).OrderBy(f => f.Nombre).ToList();
        //        return Json(listadoComuna);
        //    }
        //    catch (Exception ex)
        //    {
        //        ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

        //        Response.StatusCode = (int)HttpStatusCode.BadRequest;
        //        return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
        //    }
        //}

        //[HttpPost]
        //public JsonResult BuscarRCAPorFiltros(string Numero, List<string> Agno, List<string> Region, List<string> Autoridad, int IdSea = 0)
        //{
        //    try
        //    {
        //        var a = (Agno != null) ? string.Join(",", Agno.Where(s => !string.IsNullOrWhiteSpace(s)).ToArray()) : "";
        //        var r = (Region != null) ? string.Join(",", Region.Where(s => !string.IsNullOrWhiteSpace(s)).ToArray()) : "";
        //        var au = (Autoridad != null) ? string.Join(",", Autoridad.Where(s => !string.IsNullOrWhiteSpace(s)).ToArray()) : "";

        //        var resultado = Instrumento.GetRca(IdSea, Numero, a, r, au);
        //        return Json(resultado);
        //    }
        //    catch (Exception ex)
        //    {
        //        ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

        //        Response.StatusCode = (int)HttpStatusCode.BadRequest;
        //        return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
        //    }
        //}

        [HttpPost]
        public JsonResult BuscarUnidadFiscalizablePorFiltro(string UnidadFiscalizableNombre, List<int> Region, List<int> Comuna, List<int> Categoria, string Rut, string Regulado, List<int> ListaInstrumento, string idSea, int? UnidadFiscalizableId)
        {
            try
            {
                string reg = (Region != null) ? string.Join(",", Region) : null;
                string com = (Comuna != null) ? string.Join(",", Comuna) : null;
                string cat = (Categoria != null) ? string.Join(",", Categoria) : null;
                string inst = (ListaInstrumento != null) ? string.Join(",", ListaInstrumento) : null;
                if (Rut == "") Rut = null;
                if (UnidadFiscalizableNombre == "") UnidadFiscalizableNombre = null;
                if (Regulado == "") Regulado = null;
                if (idSea == "") idSea = null;

                var resultado = LibreriaBaseSmaUF.BuscarUnidadesFiscalizables(UnidadFiscalizableId, UnidadFiscalizableNombre, reg, com, cat, Rut, Regulado, inst, idSea, 1);
                return Json(resultado);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        #endregion

        [HttpPost]
        public JsonResult ObtenerCoordenadas(int id, int tipoBusqueda)
        {
            try
            {
                var result = Busqueda.ObtenerCoordenadas(id, tipoBusqueda);
                return Json(result);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }
        
        #region ModalSAFADenuncias
        public PartialViewResult _Denuncia()
        {
            ViewBag.dListaRegion = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre");
            ViewBag.dListaComuna = new MultiSelectList(Diccionario.FetchAllComuna(), "ComunaId", "Nombre", "Region.Nombre");
            ViewBag.dListaMateriaEmisor = new MultiSelectList(Diccionario.FetchAllMateriaAmbientalEmisor(), "MateriaAmbientalEmisorId", "Nombre");
            ViewBag.dListaMateriaReceptor = new MultiSelectList(Diccionario.FetchAllMateriaAmbientalReceptor(), "MateriaAmbientalReceptorId", "Nombre");

            return PartialView();
        }

        [HttpPost]
        public JsonResult ObtenerDenuncias(
            bool activarAntecedentes,
            string antecedentes,
            int unidadFiscalizable,
            int region,
            int comuna,
            string rutTitular,
            string nombreTitular,
            string numeroDenuncia,
            string nombreDenuncia,
            int materiaEmisor,
            int materiaReceptor)
        {
            try
            {
                List<ServicioDenuncia.Denuncia> denunciaList = new List<ServicioDenuncia.Denuncia>();

                if (activarAntecedentes)
                {
                    List<int> denunciaIds = new List<int>();

                    if (antecedentes != string.Empty)
                    {
                        denunciaIds = antecedentes.ToString().Split(',').Select(int.Parse).ToList();
                    }

                    denunciaList = LibreriaBaseSma.Servicios.Denuncia.ObtenerListaDenuncia(denunciaIds);
                }
                else
                {
                    denunciaList = LibreriaBaseSma.Servicios.Denuncia.ObtenerListaDenuncia(unidadFiscalizable, region, comuna, rutTitular, nombreTitular, numeroDenuncia, nombreDenuncia, materiaEmisor, materiaReceptor);
                }

                var resultado = LibreriaBaseSma.Servicios.Denuncia.ObtenerFormateoDenuncias(denunciaList);

                return Json(resultado);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        //[HttpPost]
        //public JsonResult ObtenerComunas(int regionId)
        //{
        //    try
        //    {
        //        List<LibreriaBaseSma.DiccionarioService.Comuna> listadoComuna = Diccionario.FetchAllComuna().ToList().Where(c => c.RegionId == regionId).ToList();

        //        return Json(listadoComuna);
        //    }
        //    catch (Exception ex)
        //    {
        //        ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

        //        Response.StatusCode = (int)HttpStatusCode.BadRequest;
        //        return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
        //    }
        //}
        #endregion

        #region ModalSAFASancion
        public PartialViewResult _Sancion()
        {
            return PartialView();
        }

        [HttpPost]
        public JsonResult ObtenerSanciones(
            bool activarSanciones,
            string sanciones,
            int unidadFiscalizable,
            string rutTitular,
            string nombreTitular,
            string expedienteSancion,
            string estadoSancion)
        {
            try
            {
                List<ProcesoSancion> sancionList = new List<ProcesoSancion>();

                if (activarSanciones)
                {
                    List<int> sancionIds = new List<int>();

                    if (sanciones != string.Empty)
                    {
                        sancionIds = sanciones.ToString().Split(',').Select(int.Parse).ToList();
                    }

                    sancionList = LibreriaBaseSma.Servicios.Sancion.ObtenerListaSancion(sancionIds);
                }
                else
                {
                    sancionList = LibreriaBaseSma.Servicios.Sancion.ObtenerListaSancion(unidadFiscalizable, rutTitular, nombreTitular, expedienteSancion, estadoSancion);
                }

                if (sistemaSmaId == Sistemas.SIF)
                {
                    sancionList = sancionList.Where(s => s.Estado.EstadoId == Functions.ObtenerValorAppSettingsInt("ProcesoSancionatorioFiscalia")).ToList();
                }
                else if (sistemaSmaId == Sistemas.SIPROS)
                {

                }

                var resultado = LibreriaBaseSma.Servicios.Sancion.ObtenerFormateoSanciones(sancionList);

                return Json(resultado);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }
        #endregion

        #region ObtenerSubSelects
        [AnonimoSma, HttpPost]
        public JsonResult ObtenerComunasPorRegiones(List<int> regionesId)
        {
            try
            {
                List<Comuna> listadoRegion = new List<Comuna>();

                if (regionesId.Any())
                {
                    if (regionesId.Count == 1 && regionesId.FirstOrDefault() == 0)
                    {
                        listadoRegion = Diccionario.FetchAllComuna().ToList();
                    }
                    else
                    {
                        listadoRegion = Diccionario.FetchAllComuna().Where(c => regionesId.Contains(c.RegionId)).ToList();
                    }
                }

                return Json(listadoRegion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [AnonimoSma, HttpPost]
        public JsonResult ObtenerSubCategoriasPorCategorias(List<int> categoriasId)
        {
            try
            {
                List<SubCategoriaEconomica> listadoCategoria = new List<SubCategoriaEconomica>();

                if (categoriasId.Any())
                {
                    if (categoriasId.Count == 1 && categoriasId.FirstOrDefault() == 0)
                    {
                        listadoCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable().ToList();
                    }
                    else
                    {
                        listadoCategoria = UF.ObtenerListadoSubCategoriasUnidadFiscalizable().Where(c => categoriasId.Contains(c.CategoriaEconomicaId)).ToList();
                    }
                }

                return Json(listadoCategoria);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [AnonimoSma, HttpPost]
        public JsonResult ObtenerSubComponentesPorComponentes(List<int> componentesId)
        {
            try
            {
                List<SubcomponenteAmbientalSeguimiento> listadoComponente = new List<SubcomponenteAmbientalSeguimiento>();

                if (componentesId.Any())
                {
                    if (componentesId.Count == 1 && componentesId.FirstOrDefault() == 0)
                    {
                        listadoComponente = Diccionario.ListadoSubcomponenteAmbientalSeguimiento().ToList();
                    }
                    else
                    {
                        listadoComponente = Diccionario.ListadoSubcomponenteAmbientalSeguimiento().Where(c => componentesId.Contains(c.ComponenteAmbientalId)).ToList();
                    }
                }

                return Json(listadoComponente);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }
        #endregion
    }
}