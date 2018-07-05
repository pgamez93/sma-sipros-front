using System.Runtime.Serialization;

namespace Logica.Models
{
    [DataContract]
    public class Estado
    {
        [DataMember]
        public byte EstadoId { get; set; }
        [DataMember]
        public string Nombre { get; set; }

        public static explicit operator Estado(DataTransferObject.Model.Estado estado)
        {
            return new Estado
            {
                EstadoId = estado.EstadoId,
                Nombre = estado.Nombre
            };
        }
    }
}