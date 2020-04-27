using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    [XmlRoot("ModelosSancionatorios")]
    public class ModelosSancionatorios
    {
        [XmlElement("ModeloSancion")]
        public List<ModeloSancion> ModeloSancion { get; set; }
    }

    [XmlRoot("ModeloSancion")]
    public class ModeloSancion
    {
        [XmlElement("ModeloSancionId")]
        public int ModeloSancionId { get; set; }

        [XmlElement("Version")]
        public byte Version { get; set; }

        [XmlElement("FechaRegistro")]
        public DateTime FechaRegistro { get; set; }

        [XmlElement("FechaTermino")]
        public DateTime? FechaTermino { get; set; }

        [XmlElement("MontoUta")]
        public double? MontoUta { get; set; }

        [XmlElement("UsuarioId")]
        public int UsuarioId { get; set; }

        [XmlElement("NombreUsuario")]
        public string NombreUsuario { get; set; }

        [XmlElement("Estado")]
        public Estado Estado { get; set; }

        [XmlElement("ProcesoSancion")]
        public ProcesoSancion ProcesoSancion { get; set; }

        [XmlElement("Personas")]
        public Personas Personas { get; set; }

        [XmlElement("Infracciones")]
        public HechosInfraccionales Infracciones { get; set; }

        public static explicit operator ModeloSancion(DatoProcesoSancion datoProcesoSancion)
        {
            var modeloSancion = new ModeloSancion
            {
                ModeloSancionId = 0,
                Version = 1,
                MontoUta = 0,
                FechaRegistro = DateTime.Now,
                Estado = new Estado() {EstadoId = 1, Nombre = "Nuevo"},
                ProcesoSancion = datoProcesoSancion.ProcesoSancion,
                Infracciones = new HechosInfraccionales() {Hecho = new List<Hecho>()},
                Personas = new Personas() {Persona = new List<Persona>()}
            };
            modeloSancion.Personas.Persona.AddRange(datoProcesoSancion.Personas);
            modeloSancion.Infracciones.Hecho.AddRange(datoProcesoSancion.Hechos);
            modeloSancion.ProcesoSancion.UnidadesFiscalizables = new UnidadesFiscalizables()
            {
                UnidadFiscalizable = new List<UnidadFiscalizable>()
            };
            modeloSancion.ProcesoSancion.UnidadesFiscalizables.UnidadFiscalizable.AddRange(
                datoProcesoSancion.UnidadesFiscalizables);
            foreach (var hecho in modeloSancion.Infracciones.Hecho)
            {
                hecho.ComponenteAfectacion = new ComponenteAfectacion
                {
                    FactorDisminucion = new FactorDisminucion
                    {
                        FactorDisminucionId = 0,
                        CooperacionEficaz = 0,
                        MedidaCorrectiva = 0,
                        Autodenuncia = 0,
                        IrrepConductaAnterior = 0,
                        GradoParticipacion = 0,
                        OtrosDisminucion = 0,
                        Total = 0
                    },
                    FactorIncremento = new FactorIncremento
                    {
                        FactorIncrementoId = 0,
                        ConductaAnteriorNegativa = 0,
                        ObstaculizacionProcedimiento = 0,
                        Intencionalidad = 0,
                        OtrosIncremento = 0,
                        Total = 0
                    }
                };
            }
            return modeloSancion;
        }
    }

    public class ComponenteAfectacion
    {
        [XmlElement("ComponenteAfectacionId")]
        public int ComponenteAfectacionId { get; set; }

        [XmlElement("CategoriaAfectacion")]
        public CategoriaAfectacion CategoriaAfectacion { get; set; }

        [XmlElement("PuntajeSeriedad")]
        public double? PuntajeSeriedad { get; set; }

        [XmlElement("ValorSeriedad")]
        public double? ValorSeriedad { get; set; }

        [XmlElement("Fundamentacion")]
        public string Fundamentacion { get; set; }

        [XmlElement("MontoUta")]
        public double? MontoUta { get; set; }

        [XmlElement("CircunstanciasValorSeriedad")]
        public CircunstanciasValorSeriedad CircunstanciasValorSeriedad { get; set; }

        [XmlElement("FactorDisminucion")]
        public FactorDisminucion FactorDisminucion { get; set; }

        [XmlElement("FactorIncremento")]
        public FactorIncremento FactorIncremento { get; set; }
    }

    public class CategoriaAfectacion
    {
        [XmlElement("CategoriaAfectacionId")]
        public byte CategoriaAfectacionId { get; set; }

        [XmlElement("GlosaCategoria")]
        public string Nombre { get; set; }
    }

    public class FactorDisminucion
    {
        [XmlElement("FactorDisminucionId")]
        public int FactorDisminucionId { get; set; }

        [XmlElement("PctCooperacionEficaz")]
        public decimal? CooperacionEficaz { get; set; }

        [XmlElement("PctMedidaCorrectiva")]
        public decimal? MedidaCorrectiva { get; set; }

        [XmlElement("PctAutodenuncia")]
        public decimal? Autodenuncia { get; set; }

        [XmlElement("PctIrrepConductaAnterior")]
        public decimal? IrrepConductaAnterior { get; set; }

        [XmlElement("PctGradoParticipacion")]
        public decimal? GradoParticipacion { get; set; }

        [XmlElement("PctOtrosDisminucion")]
        public decimal? OtrosDisminucion { get; set; }

        [XmlElement("PctTotal")]
        public decimal? Total { get; set; }
    }

    public class FactorIncremento
    {
        [XmlElement("FactorIncrementoId")]
        public int FactorIncrementoId { get; set; }

        [XmlElement("PctConductaAnteriorNegativa")]
        public decimal? ConductaAnteriorNegativa { get; set; }

        [XmlElement("PctObstaculizacionProcedimiento")]
        public decimal? ObstaculizacionProcedimiento { get; set; }

        [XmlElement("PctIntencionalidad")]
        public decimal? Intencionalidad { get; set; }

        [XmlElement("PctOtrosIncremento")]
        public decimal? OtrosIncremento { get; set; }

        [XmlElement("PctTotal")]
        public decimal? Total { get; set; }
    }

    public class BeneficioEconomico
    {
        [XmlElement("BeneficioEconomicoId")]
        public int BeneficioEconomicoId { get; set; }

        [XmlElement("BeneficioEconomicoCategoria")]
        public BeneficioEconomicoCategoria BeneficioEconomicoCategoria { get; set; }

        [XmlElement("MontoUta")]
        public double? MontoUta { get; set; }

        [XmlElement("BeneficioEconomicoDetalle")]
        public BeneficioEconomicoDetalles BeneficioEconomicoDetalles { get; set; }
    }

    public class BeneficioEconomicoCategoria
    {
        [XmlElement("BeneficioEconomicoCategoriaId")]
        public byte BeneficioEconomicoCategoriaId { get; set; }

        [XmlElement("GlosaCategoria")]
        public string Nombre { get; set; }
    }

    public class BeneficioEconomicoDetalle
    {
        [XmlElement("BeneficioEconomicoDetalleId")]
        public int BeneficioEconomicoDetalleId { get; set; }

        [XmlElement("BeneficioEconomicoTipo")]
        public BeneficioEconomicoTipo BeneficioEconomicoTipo { get; set; }

        [XmlElement("Motivo")]
        public string Motivo { get; set; }

        [XmlElement("MontoUta")]
        public double? MontoUta { get; set; }
    }

    public class BeneficioEconomicoTipo
    {
        [XmlElement("BeneficioEconomicoTipoId")]
        public byte BeneficioEconomicoTipoId { get; set; }

        [XmlElement("GlosaTipo")]
        public string Nombre { get; set; }
    }

    public class BeneficioEconomicoDetalles
    {
        [XmlElement("Item")]
        public List<BeneficioEconomicoDetalle> BeneficioEconomicoDetalle { get; set; }
    }

    public class ProgramaCumplimiento
    {
        [XmlElement("ProgramaCumplimientoId")]
        public int ProgramaCumplimientoId { get; set; }

        [XmlElement("TipoIncumplimientoPdc")]
        public TipoIncumplimientoPdc TipoIncumplimientoPdc { get; set; }

        [XmlElement("PctNivelCumplimiento")]
        public decimal PctNivelCumplimiento { get; set; }

        [XmlElement("AccionMetaPdc")]
        public AccionesMetas AccionesMetas { get; set; }
    }

    public class TipoIncumplimientoPdc
    {
        [XmlElement("TipoIncumplimientoPdcId")]
        public byte TipoIncumplimientoPdcId { get; set; }

        [XmlElement("GlosaTipoIncumplimientoPdc")]
        public string Nombre { get; set; }
    }

    public class AccionesMetas
    {
        [XmlElement("Item")]
        public List<AccionMetaPdc> AccionMetaPdc { get; set; }
    }
    
    public class AccionMetaPdc
    {
        [XmlElement("AccionMetaPdcId")]
        public int AccionMetaPdcId { get; set; }

        [XmlElement("AccionMetaId")]
        public int AccionMetaId { get; set; }

        [XmlElement("PctCumplimientoAccion")]
        public decimal PctCumplimientoAccion { get; set; }

        [XmlElement("PesoRelativo")]
        public decimal PesoRelativo { get; set; }
    }
}