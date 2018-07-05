using System.Runtime.Serialization;

namespace Logica.Models
{
    [DataContract]
    public class UnidadFiscalizable
    {
        [DataMember]
        public int UnidadFiscalizableId { get; set; }
        [DataMember]
        public string Nombre { get; set; }

        public static explicit operator UnidadFiscalizable(DataTransferObject.Model.UnidadFiscalizable unidadFiscalizableDto)
        {
            return new UnidadFiscalizable
            {
                UnidadFiscalizableId = unidadFiscalizableDto.UnidadFiscalizableId,
                Nombre = unidadFiscalizableDto.Nombre,
            };
        }
    }
}