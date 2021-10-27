using System;
using System.Collections.Generic;
using Sipros.Models.ApiRest.Ruido;

namespace Sipros.Models.ApiRest.Sipros
{
    public class ProcesoFiscalizacionRuidoNoAsignado
    {
        public int ProcesoFiscalizacionId { get; set; }
        public string Expediente { get; set; }
        public int UnidadFiscalizableId { get; set; }
        public string UnidadFiscalizableNombre { get; set; }
        public int? RegionId { get; set; }
        public string RegionNombre { get; set; }
        public int? ComunaId { get; set; }
        public string ComunaNombre { get; set; }
        public DateTime FechaActa { get; set; }
        public int Dias { get; set; }
        public DateTime FechaDerivacion { get; set; }
        public string Titulares { get; set; }
        public string PreInstruccionEnCurso { get; set; }
        public string SancionatorioEnCurso { get; set; }
        public List<InformeResultado> ResultadoNormaRuido { get; set; }
    }
}