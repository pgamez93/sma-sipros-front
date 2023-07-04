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

    public class ProcesoFiscalizacionDerivado
    {
        public int ProcesoFiscalizacionId { get; set; }
        public string Expediente { get; set; }
        public int UnidadFiscalizableId { get; set; }
        public string UnidadFiscalizableNombre { get; set; }
        public int? RegionId { get; set; }
        public string RegionNombre { get; set; }
        public List<Titular> Titulares { get; set; }
        public DateTime FechaDerivacion { get; set; }
        public int? ComunaId { get; set; }
        public string ComunaNombre { get; set; }
    }

    public class Titular
    {
        public int PersonaId { get; set; }
        public string RutOriginal { get; set; }
        public string NombreRazonSocial { get; set; }
    }

    public class Participante
    {
        public int Elaborador { get; set; }
        public int Aprobador { get; set; }
    }
}