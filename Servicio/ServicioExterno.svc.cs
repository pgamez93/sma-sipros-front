using System;
using Logica.Models;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Servicio
{
    /// <summary>
    /// Clase que implementa las funciones y/o métodos de la interfaz IServicioExterno.
    /// </summary>
    public class ServicioExterno : IServicioExterno
    {
        #region Métodos
        /// <summary>
        /// Retornan los registros de ProcesoSancionInstructor, de acuerdo a los filtros.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="instructorSuplenteId"></param>
        /// <param name="tecnicoId"></param>
        /// <returns></returns>
        public IList<Logica.Models.ProcesoSancionInstructor> FetchProcesoSancionInstructorByFiltros(int? instructorId = null, int? instructorSuplenteId = null, int? tecnicoId = null)
        {
            return Logica.ProcesoSancionInstructor.FetchProcesoSancionInstructorByFiltros(instructorId, instructorSuplenteId, tecnicoId);
        }

        /// <summary>
        /// Función que retorna un objeto ProcesosSancion, adecuado para ser utilizado por el sistema PdC.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public ProcesoSancion GetProcesoSancionByIdForPdC(int procesoSancionId)
        {
            return Logica.ProcesoSancion.GetProcesoSancionByIdForPdC(procesoSancionId);
        }

        /// <summary>
        /// Función que obtiene los registros de la tabla ProcesoSancion, asociados a la persona. Si el id de la persona es nulo, no se filtra por ese dato.
        /// </summary>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <returns></returns>
        public IList<SPS_ProcesoSancionPdCByPersonaId_ResultDto> ProcesoSancionPdCByPersonaId(int? personaId = null)
        {
            return Logica.ProcesoSancion.ProcesoSancionPdCByPersonaId(personaId);
        }

        /// <summary>
        /// Obtiene el hecho por su id 
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        public Logica.Models.ProcesoSancionHecho GetProcesoSancionHechoById(int procesoSancionHechoId)
        {
            return Logica.ProcesoSancionHecho.GetById(procesoSancionHechoId);
        }

        /// <summary>
        /// Obtiene todos los hechos por procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public IList<Logica.Models.ProcesoSancionHecho> FetchProcesoSancionHechoByProcesoSancionId(int procesoSancionId)
        {
            return Logica.ProcesoSancionHecho.FetchAllByProcesoSancionId(procesoSancionId);
        }

        /// <summary>
        /// Obtiene todos los registros asociados al hecho procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        public IList<Logica.Models.ProcesoSancionHechoInstrumento> FetchProcesoSancionHechoInstrumentoByProcesoSancionHechoId(int procesoSancionHechoId)
        {
            return Logica.ProcesoSancionHechoInstrumento.FetchAllByProcesoSancionHechoId(procesoSancionHechoId);
        }

        /// <summary>
        /// Se obtiene el registro por Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Logica.Models.ProcesoSancionInstructor GetProcesoSancionInstructorById(int id)
        {

            return Logica.ProcesoSancionInstructor.GetById(id);
        }

        /// <summary>
        /// Se obtiene el registro por ProcesoSancionId
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public Logica.Models.ProcesoSancionInstructor GetByProcesoSancionId(int procesoSancionId)
        {
            return Logica.ProcesoSancionInstructor.GetByProcesoSancionId(procesoSancionId);                  
        }

        /// <summary>
        /// Obtiene los registros por procesoSancionId
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public IList<Logica.Models.ProcesoSancionPersona> FetchProcesoSancionPersonaByProcesoSancionId(int procesoSancionId)
        {
            return Logica.ProcesoSancionPersona.FetchAllByProcesoSancionId(procesoSancionId);
        }

        public DataTransferObject.General.Proceso ActualizarInstrumentoSmaIdProgramaCumplimiento(int procesoSancionId, int instrumentoSmaId, int usuarioId)
        {
            return Logica.ProcesoSancionProgramaCumplimiento.ActualizarInstrumentoSmaIdProgramaCumplimiento(procesoSancionId, instrumentoSmaId, usuarioId);
        }
        #endregion
    }
}