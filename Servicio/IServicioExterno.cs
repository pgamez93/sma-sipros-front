using Logica.Models;
using System.ServiceModel;
using System.Collections.Generic;
using DataTransferObject.Dto;
namespace Servicio
{
    [ServiceContract]
    public interface IServicioExterno
    {
        /// <summary>
        /// Retornan los registros de ProcesoSancionInstructor, de acuerdo a los filtros.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="instructorSuplenteId"></param>
        /// <param name="tecnicoId"></param>
        /// <returns></returns>
        [OperationContract]
        IList<Logica.Models.ProcesoSancionInstructor> FetchProcesoSancionInstructorByFiltros(int? instructorId = null, int? instructorSuplenteId = null, int? tecnicoId = null);

        /// <summary>
        /// Función que retorna un objeto ProcesosSancion, adecuado para ser utilizado por el sistema PdC.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        [OperationContract]
        ProcesoSancion GetProcesoSancionByIdForPdC(int procesoSancionId);

        /// <summary>
        /// Función que obtiene los registros de la tabla ProcesoSancion, asociados a la persona. Si el id de la persona es nulo, no se filtra por ese dato.
        /// </summary>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <returns></returns>
        [OperationContract]
        IList<SPS_ProcesoSancionPdCByPersonaId_ResultDto> ProcesoSancionPdCByPersonaId(int? personaId = null);

        /// <summary>
        /// Obtiene el hecho por su id 
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        [OperationContract]
        Logica.Models.ProcesoSancionHecho GetProcesoSancionHechoById(int procesoSancionHechoId);


        /// <summary>
        /// Obtiene todos los hechos por procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionId"></param>
        /// <returns></returns>
        [OperationContract]
        IList<Logica.Models.ProcesoSancionHecho> FetchProcesoSancionHechoByProcesoSancionId(int procesoSancionId);

        /// <summary>
        /// Obtiene todos los registros asociados al hecho procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        [OperationContract]
        IList<Logica.Models.ProcesoSancionHechoInstrumento> FetchProcesoSancionHechoInstrumentoByProcesoSancionHechoId(int procesoSancionHechoId);
        
        /// <summary>
        /// Se obtiene el registro por Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [OperationContract]
        Logica.Models.ProcesoSancionInstructor GetProcesoSancionInstructorById(int id);

        /// <summary>
        /// Se obtiene el registro por ProcesoSancionId
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        [OperationContract]
        Logica.Models.ProcesoSancionInstructor GetByProcesoSancionId(int procesoSancionId);

        /// <summary>
        /// Obtiene los registros por procesoSancionId
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        [OperationContract]
        IList<Logica.Models.ProcesoSancionPersona> FetchProcesoSancionPersonaByProcesoSancionId(int procesoSancionId);

        /// <summary>
        /// Función que permite actualizar el identificador del instrumento asociado a un programa de cumplimiento de un sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        [OperationContract]
        DataTransferObject.General.Proceso ActualizarInstrumentoSmaIdProgramaCumplimiento(int procesoSancionId, int instrumentoSmaId, int usuarioId);
    }
}