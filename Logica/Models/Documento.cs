using System;
using System.Configuration;
using System.Runtime.Serialization;

namespace Logica.Models
{
    [DataContract]
    public class Documento
    {
        [DataMember]
        public int DocumentoId { get; set; }
        [DataMember]
        public string Nombre { get; set; }
        [DataMember]
        public string Tipo { get; set; }
        [DataMember]
        public DateTime Fecha { get; set; }
        [DataMember]
        public string Url { get; set; }
        [DataMember]
        public short? Numero { get; set; }

        public static explicit operator Documento(DataTransferObject.Model.Documento documentoDto)
        {
            return new Documento
            {
                DocumentoId = documentoDto.DocumentoId,
                Nombre = documentoDto.Nombre,
                Tipo = documentoDto.TipoDocumento,
                Fecha = documentoDto.FechaDocumento,
                //Url = String.Format("{0}/{1}", ConfigurationManager.AppSettings["UrlDescargaDocumento"], documentoDto.DocumentoId),
                Url = String.Format("{0}Documento/Descargar/{1}?t=2", ConfigurationManager.AppSettings["UrlDescargaDocumento"], documentoDto.DocumentoId),
                Numero = documentoDto.Numero
            };
        }
    }
}