using System;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class ModelosSancionatorios
    {
        public List<ModeloSancion> ModeloSancion { get; set; }
    }

    public class ModeloSancion
    {
        public int ModeloSancionId { get; set; }
        public byte Version { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaTermino { get; set; }
        public double? MontoUta { get; set; }
        public bool FactorCrisis { get; set; }
        public int UsuarioId { get; set; }
        public string NombreUsuario { get; set; }
        public Estado Estado { get; set; }
        public ProcesoSancion ProcesoSancion { get; set; }
        public Personas Personas { get; set; }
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
        public int ComponenteAfectacionId { get; set; }
        public CategoriaAfectacion CategoriaAfectacion { get; set; }
        public double? PuntajeSeriedad { get; set; }
        public double? ValorSeriedad { get; set; }
        public string Fundamentacion { get; set; }
        public double? MontoUta { get; set; }
        public CircunstanciasValorSeriedad CircunstanciasValorSeriedad { get; set; }
        public FactorDisminucion FactorDisminucion { get; set; }
        public FactorIncremento FactorIncremento { get; set; }
    }

    public class CategoriaAfectacion
    {
        public byte CategoriaAfectacionId { get; set; }
        public string Nombre { get; set; }
    }

    public class FactorDisminucion
    {
        public int FactorDisminucionId { get; set; }
        public decimal? CooperacionEficaz { get; set; }
        public decimal? MedidaCorrectiva { get; set; }
        public decimal? Autodenuncia { get; set; }
        public decimal? IrrepConductaAnterior { get; set; }
        public decimal? GradoParticipacion { get; set; }
        public decimal? OtrosDisminucion { get; set; }
        public decimal? Total { get; set; }
    }

    public class FactorIncremento
    {
        public int FactorIncrementoId { get; set; }
        public decimal? ConductaAnteriorNegativa { get; set; }
        public decimal? ObstaculizacionProcedimiento { get; set; }
        public decimal? Intencionalidad { get; set; }
        public decimal? OtrosIncremento { get; set; }
        public decimal? Total { get; set; }
    }

    public class BeneficioEconomico
    {
        public int BeneficioEconomicoId { get; set; }
        public BeneficioEconomicoCategoria BeneficioEconomicoCategoria { get; set; }
        public double? MontoUta { get; set; }
        public BeneficioEconomicoDetalles BeneficioEconomicoDetalles { get; set; }
    }

    public class BeneficioEconomicoCategoria
    {
        public byte BeneficioEconomicoCategoriaId { get; set; }
        public string Nombre { get; set; }
    }

    public class BeneficioEconomicoDetalle
    {
        public int BeneficioEconomicoDetalleId { get; set; }
        public BeneficioEconomicoTipo BeneficioEconomicoTipo { get; set; }
        public string Motivo { get; set; }
        public double? MontoUta { get; set; }
    }

    public class BeneficioEconomicoTipo
    {
        public byte BeneficioEconomicoTipoId { get; set; }
        public string Nombre { get; set; }
    }

    public class BeneficioEconomicoDetalles
    {
        public List<BeneficioEconomicoDetalle> BeneficioEconomicoDetalle { get; set; }
    }

    public class ProgramaCumplimiento
    {
        public int ProgramaCumplimientoId { get; set; }
        public TipoIncumplimientoPdc TipoIncumplimientoPdc { get; set; }
        public decimal PctNivelCumplimiento { get; set; }
        public AccionesMetas AccionesMetas { get; set; }
    }

    public class TipoIncumplimientoPdc
    {
        public byte TipoIncumplimientoPdcId { get; set; }
        public string Nombre { get; set; }
    }

    public class AccionesMetas
    {
        public List<AccionMetaPdc> AccionMetaPdc { get; set; }
    }
    
    public class AccionMetaPdc
    {
        public int AccionMetaPdcId { get; set; }
        public int AccionMetaId { get; set; }
        public decimal PctCumplimientoAccion { get; set; }
        public decimal PesoRelativo { get; set; }
    }
}