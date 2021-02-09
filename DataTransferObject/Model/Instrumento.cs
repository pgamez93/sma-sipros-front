using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace DataTransferObject.Model
{
    public class Instrumento
    {
        [XmlElement("InstrumentoSmaId")]
        public int InstrumentoSmaId { get; set; }
        [XmlElement("SiglaInstrumento")]
        public string SiglaInstrumento { get; set; }
        [XmlElement("TipoInstrumentoId")]
        public int TipoInstrumentoId { get; set; }
        [XmlElement("TipoInstrumento")]
        public string TipoInstrumento { get; set; }
        [XmlElement("IdSea")]
        public long? IdSea { get; set; }
        [XmlElement("Numero")]
        public string Numero { get; set; }
        [XmlElement("Año")]
        public int? Año { get; set; }
        [XmlElement("Nombre")]
        public string Nombre { get; set; }
        public string GlosaCompletaInstrumento
        {
            get
            {
                switch (TipoInstrumentoId)
                {
                    case 1:
                        return String.Format("{0}/{1} - {2}", Numero, Año, Nombre);
                    case 2:
                    case 3:
                    case 4:
                        return String.Format("D. S. N° {0}/{1} {2}", Numero, Año, Nombre);
                    case 9:
                        return String.Format("{0} {1}", Numero, Nombre);
                    case 14:
                        return String.Format("R.E. N° {0}/{1} {2}", Numero, Año, Nombre);
                    default:
                        return Nombre;
                }
            }
        }
    }

    public class InstrumentosSma
    {
        [XmlElement("Item")]
        public List<Instrumento> Instrumento { get; set; }
    }
}