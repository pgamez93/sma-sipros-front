namespace DataTransferObject.Model
{
    public class InformeResultadoRuido
    {
        public int InformeId { get; set; }
        public int CantidadReceptor { get; set; }
        public int CantidadMedicion { get; set; }
        public bool MedicionNula { get; set; }
        public bool? SuperacionNorma { get; set; }
        public bool? SuperacionNormaHomologado { get; set; }
        public int? MaximaSuperacion { get; set; }
        public int? ProcesoFiscalizacionId { get; set; }
    }
}