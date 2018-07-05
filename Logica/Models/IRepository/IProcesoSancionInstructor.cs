using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionInstructor.
    /// </summary>
    interface IProcesoSancionInstructor
    {
        /// <summary>
        /// Retornan los registros de ProcesoSancionInstructor, de acuerdo a los filtros.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="instructorSuplenteId"></param>
        /// <param name="tecnicoId"></param>
        /// <returns></returns>
        IList<ProcesoSancionInstructorDto> FetchProcesoSancionInstructorByFiltros(int? instructorId = null, int? instructorSuplenteId = null, int? tecnicoId = null);


        /// <summary>
        /// Se obtiene el registro por Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ProcesoSancionInstructorDto GetById(int id);

        /// <summary>
        /// Se obtiene el registro por ProcesoSancionId
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ProcesoSancionInstructorDto GetByProcesoSancionId(int procesoSancionId);
    }
}