using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Logica.Models
{
    [DataContract()]
    public class ProcesoSancionInstructor
    {
        [DataMember()]
        public int ProcesoSancionInstructorId { get; set; }

        [DataMember()]
        public int ProcesoSancionId { get; set; }

        [DataMember()]
        public DateTime FechaRegistro { get; set; }

        [DataMember()]
        public int InstructorId { get; set; }

        [DataMember()]
        public int InstructorSuplenteId { get; set; }

        [DataMember()]
        public int TecnicoId { get; set; }

        [DataMember()]
        public bool EstadoRegistroId { get; set; }

        [DataMember()]
        public int UsuarioId { get; set; }


        /// <summary>
        /// Se transforma un objeto DataTransferObject.Dto.ProcesoSancionHechoDto en Logica.Models.ProcesoSancionHecho
        /// </summary>
        /// <param name="datos"></param>
        public static explicit operator ProcesoSancionInstructor(DataTransferObject.Dto.ProcesoSancionInstructorDto datos)
        {
            // Datos a retornar
            ProcesoSancionInstructor procesoSancionInstructor = null;

            // Se transforman los datos 
            if (datos != null) // No deben ser nulos.
            {
                procesoSancionInstructor = new ProcesoSancionInstructor()
                {
                    ProcesoSancionInstructorId = datos.ProcesoSancionInstructorId,
                    ProcesoSancionId = datos.ProcesoSancionId,
                    FechaRegistro = datos.FechaRegistro,
                    InstructorId = datos.InstructorId,
                    InstructorSuplenteId = datos.InstructorSuplenteId,
                    TecnicoId = datos.TecnicoId,
                    EstadoRegistroId = datos.EstadoRegistroId,
                    UsuarioId = datos.UsuarioId
                };
            }

            // Se retornan los datos obtenidos.
            return procesoSancionInstructor;
        }
    }
}
