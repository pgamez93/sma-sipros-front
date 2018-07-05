using System.Runtime.Serialization;

namespace Logica.Models
{
    [DataContract]
    public class Persona
    {
        [DataMember]
        public int PersonaId { get; set; }
        [DataMember]
        public string Rut { get; set; }
        [DataMember]
        public string Nombre { get; set; }

        public static explicit operator Persona(DataTransferObject.Model.Persona personaDto)
        {
            return new Persona
            {
                PersonaId = personaDto.PersonaId,
                Rut = personaDto.Rut,
                Nombre = personaDto.Nombre
            };
        }
    }
}