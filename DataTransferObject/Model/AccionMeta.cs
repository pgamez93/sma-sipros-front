using System;

namespace DataTransferObject.Model
{
    public class AccionMeta
    {
        public int? accionMetaId { get; set; }
        public int? tipoAccionMetaId { get; set; }
        public int? programaDeCumplimientoId { get; set; }
        public int? accionMetaEstadoId { get; set; }
        public int? numeroIdentificador { get; set; }
        public string accionYmeta { get; set; }
        public string formaImplementacion { get; set; }
        public long? costosEstimados { get; set; }
        public string indicadorCumplimiento { get; set; }
        public string mediosVerificacionReporteInicial { get; set; }
        public int? cantidadMediosVerificacion { get; set; }
        public string frecuenciaReporte { get; set; }
        public int? frecuenciaReporteAccionMetaUnidadId { get; set; }
        public int? hechoId { get; set; }
        public Boolean? estadoRegistroId { get; set; }
        public string mediosVerificacionReporteAvance { get; set; }
        public string mediosVerificacionReporteFinal { get; set; }
        public DateTime? fechaRegistro { get; set; }
        public int? usuarioId { get; set; }
        public string accionMetaEstado { get; set; }
        public string frecuenciaReporteAccionMetaUnidad { get; set; }
        public string programaDeCumplimiento { get; set; }
        public string tipoAccionMeta { get; set; }
        public string accionMetaAlternativaAccionMeta { get; set; }
        public string accionMetaAlternativaPrincipalAccionMeta { get; set; }
        public string accionMetaEjecucionEjecutar { get; set; }
        public string accionMetaEjecutada { get; set; }
        public string accionMetaObservacion { get; set; }
        public string categoriaAccionMeta { get; set; }
        public string log { get; set; }
        public string reporteAccionMeta { get; set; }
        public string reporteAccionMetaFinal { get; set; }
        public string reporteAccionMetaSeleccionadaPeriodoAnterior { get; set; }
        public string scdAccionMeta { get; set; }
        public string subcategoriaAccionMeta { get; set; }
    }
}