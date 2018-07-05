using System;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class DatoProcesoFiscalizacion
    {
        public Estado Estado { get; set; }
        public ProcesoFiscalizacion ProcesoFiscalizacion { get; set; }
        public List<UnidadFiscalizable> UnidadesFiscalizables { get; set; }
        public List<Persona> Personas { get; set; }
        public List<ExpedienteFiscalizacion> ExpedienteFiscalizacion { get; set; }
    }

    public class ProcesoFiscalizacion
    {
        public int ProcesoFiscalizacionId { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool ProcesoPublico { get; set; }
        public int UsuarioId { get; set; }
    }

    public class ExpedienteFiscalizacion
    {
        public int ExpedienteFiscalizacionId { get; set; }
        public string Expediente { get; set; }
    }
}