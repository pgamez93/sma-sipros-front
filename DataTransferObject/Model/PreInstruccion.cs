using System;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class DatoPreInstruccion
    {
        public PreInstruccion PreInstruccion { get; set; }
        public Estado Estado { get; set; }
        public ProcesoSancion ProcesoSancion { get; set; }
        public Encargado Encargado { get; set; }
        public List<Documento> Documentos { get; set; }
        public List<Hecho> Hechos { get; set; }
        public List<UnidadFiscalizable> UnidadesFiscalizables { get; set; }
        public List<Persona> Personas { get; set; }
        public List<Bitacora> Bitacoras { get; set; }
        public List<Antecedente> Antecedentes { get; set; }
    }

    public class PreInstruccion
    {
        public int PreInstruccionId { get; set; }
        public bool FlujoRuido { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool ProcesoPublico { get; set; }
        public int UsuarioId { get; set; }
    }

    public class PreInstruccionPropuesta
    {
        public int PropuestaId { get; set; }
        public DateTime Fecha { get; set; }
        public int TipoPropuestaId { get; set; }
        public string TipoPropuesta { get; set; }
        public List<string> SubtipoPropuesta { get; set; }
        public int ResponsableId { get; set; }
        public string Detalle { get; set; }
        public DateTime? FechaResolucion { get; set; }
        public int? ResolutorId { get; set; }
        public string DetalleResolucion { get; set; }
        public bool? Resolucion { get; set; }
    }

    public class RequerimientoInformacion
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Destinatario { get; set; }
        public string Detalle { get; set; }
        public int DocumentoId { get; set; }
    }

    public class PreInstruccionAccion
    {
        public int DocumentoId { get; set; }
        public DateTime Fecha { get; set; }
        public string Detalle { get; set; }
    }

    public class DevolucionDefinitiva
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public List<string> Subtipo { get; set; }
        public string Detalle { get; set; }
        public int DocumentoId { get; set; }
    }
}