using System.Runtime.Serialization;

namespace DataTransferObject.Dto
{
    /// <summary>
    /// Contiene los datos de un archivo a adjuntar en el correo.
    /// </summary>
    [DataContract]
    public class AdjuntoCorreoDTO
    {

        /// <summary>
        /// Nombre del archivo que se mostrará al usuario cuando lo descargue.
        /// </summary>
        [DataMember]
        public string Nombre { get; set; }

        /// <summary>
        /// Ubicación completa donde se encuentra el archivo (ej: "c:\directorio\archivo.doc")
        /// </summary>
        [DataMember]
        public string Ruta { get; set; }
    }
}
