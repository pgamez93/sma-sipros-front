using System.Collections.Generic;

namespace Sipros.Models.ApiRest.Sipros
{
    public class PreInstruccionBaseDTO
    {
        public PreInstruccionBaseDTO()
        {
            Fechas = new List<FechaDTO>();
            Antecedentes = new List<AntecedenteDTO>();
            UnidadesFiscalizables = new List<UnidadFiscalizableDTO>();

        }
        public int Id { get; set; }
        public BaseDTO Estado { get; set; }
        public bool ProcesoPublico { get; set; }
        public EncargadosDTO Encargados { get; set; }
        public List<FechaDTO> Fechas { get; set; }
        public List<AntecedenteDTO> Antecedentes { get; set; }
        public List<UnidadFiscalizableDTO> UnidadesFiscalizables { get; set; }
    }
}