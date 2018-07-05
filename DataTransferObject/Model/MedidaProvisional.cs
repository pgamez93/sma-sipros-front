using System;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class DatoMedidaProvisional
    {
        public MedidaProvisional MedidaProvisional { get; set; }
        public List<Estado> Estado { get; set; }
        public string Expediente { get; set; }

        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaTermino { get; set; }
        public DateTime? FechaRenovacion { get; set; }

        public string Sancionatorio { get; set; }
        public int? SancionatorioId { get; set; }
        public string SancionatorioEstado { get; set; }
        public List<MPOrigen> MPOrigen { get; set; }
        public List<Encargado> Encargados { get; set; }
        public Encargado EncargadoSancion { get; set; }
        public List<UnidadFiscalizable> UnidadesFiscalizables { get; set; }
        public List<Persona> Personas { get; set; }
        public List<Documento> Documentos { get; set; }
        public List<Bitacora> Bitacoras { get; set; }

        public int? ResolucionTA { get; set; }
        public int? UsuarioId { get; set; }
        public string Usuario { get; set; }
        public bool ProcesoPublico { get; set; }

    }

    public class MedidaProvisional
    {
        public int MedidaProvisionalId { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaTermino { get; set; }
        public DateTime? FechaRenovacion { get; set; }
        public string Estado { get; set; }
        public string Expediente { get; set; }
        public int UsuarioId { get; set; }
        public bool ProcesoPublico { get; set; }
    }

    public class MPOrigen
    {
        public int MPOrigenId { get; set; }
        public string Nombre { get; set; }
    }

    public class DatoMedidaProvisionalFechaCalendario
    {
        public int MedidaProvisionalId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string FechaTipo { get; set; }
        public int MedidaProvisionalFechaId { get; set; }
        public string Titulo { get; set; }
        public string Detalle { get; set; }
        public string Usuario { get; set; }
        public int UsuarioId { get; set; }
    }
}