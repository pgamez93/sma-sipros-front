namespace DataTransferObject.Model
{
    public class ProcesoFiscalizacionRuido : ProcesoFiscalizacionDerivado
    {
        public InformeResultadoRuido InformeResultado { get; set; }

        public bool PreInstruccionEnCurso { get; set; }

        public bool SancionatorioEnCurso { get; set; }
    }
}