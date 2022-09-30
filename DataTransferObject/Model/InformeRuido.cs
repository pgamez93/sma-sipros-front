using System;

namespace DataTransferObject.Model
{
    public class InformeRuido
    {
        public int InformeId { get; set; }
        public DateTime FechaEmision { get; set; }
        public FuenteEmisora FuenteEmisora { get; set; }
    }
}