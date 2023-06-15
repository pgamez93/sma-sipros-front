using System;
using System.Web;
using System.Web.Mvc;
using DataTransferObject.Dto;
using System.Threading.Tasks;
using System.Collections.Generic;
using Sipros.Models.ApiRest.Sipros;
using Sipros.Models;

namespace Sipros.Services
{
    public interface IPreInstruccionService
    {
        /// <summary>
        /// Función que se encarga de actualizar el estado, fecha y flag de publicación en SNIFA de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        /// <param name="preInstruccionEstadoId">Identificador del estado de la pre-instrucción</param>
        /// <param name="fechaUltimoEstado">Fecha del último estado</param>
        /// <param name="usuarioId">Identificador del usuario</param>
        /// <param name="procesoPublico">Indica si la pre-instrucción se publicará en SNIFA</param>
        /// <returns></returns>
        Boolean ActualizarPreInstruccion(int preInstruccionId, byte preInstruccionEstadoId, DateTime fechaUltimoEstado, int usuarioId, bool procesoPublico = false);

        /// <summary>
        /// Función que se encarga de actualizar el estado, fecha y flag de publicación en SNIFA de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionDto">DTO de la entidad PreInstruccion</param>
        /// <param name="preInstruccionEstadoId">Identificador del estado de la pre-instrucción</param>
        /// <param name="fechaUltimoEstado">Fecha del último estado</param>
        /// <param name="usuarioId">Identificador del usuario</param>
        /// <param name="procesoPublico">Indica si la pre-instrucción se publicará en SNIFA</param>
        /// <returns></returns>
        Boolean ActualizarPreInstruccion(PreInstruccionDto preInstruccionDto, byte preInstruccionEstadoId, DateTime fechaUltimoEstado, int usuarioId, bool procesoPublico = false);

        /// <summary>
        /// Función que se encarga de archivar un listado de denuncias desde pre-instrucción.
        /// </summary>
        /// <param name="denuncias">Listado de identificadores de denuncias</param>
        /// <param name="tipoArchivoId">Identificador del tipo de archivo</param>
        /// <param name="preInstruccionDocumentoDto">Objeto PreInstruccionDocumentoDto</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <returns></returns>
        Task<Boolean> ArchivarDenuncia(List<int> denuncias, int tipoArchivoId, PreInstruccionDocumentoDto preInstruccionDocumentoDto, int usuarioId);

        /// <summary>
        /// Función que cambia el estado de una pre-instrucción en base al estado de las denuncias en curso o proceso de fiscalización derivados a dsc.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        /// <param name="fecha">Fecha del cambio de estado</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <returns></returns>
        Boolean CambiarEstadoPreInstruccionEnBaseAntecedente(int preInstruccionId, DateTime fecha, int usuarioId);

        /// <summary>
        /// Función que obtiene los procesos de fiscalización asociadas a un listado de denuncias que están asociadas a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        /// <param name="denuncias">Listado de denuncias</param>
        /// <returns></returns>
        Task<List<int>> ObtenerProcesoFiscalizacionDenuncia(int preInstruccionId, List<int> denuncias);

        /// <summary>
        /// Función que se encarga de publicar documentos de pre-instrucción en SNIFA.
        /// </summary>
        /// <param name="preInstruccionDocumentoId">Listado de identificadores de documentos de pre-instrucción</param>
        /// <param name="usuarioId">Identificador del usuario</param>
        /// <returns></returns>
        Boolean PublicarDocumentosPreInstruccion(List<int> preInstruccionDocumentoId, int usuarioId);

        /// <summary>
        /// función que se encarga de ingresar un nuevo registro en la tabla PreInstruccionAccion, PreInstruccionDevolucion y PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        /// <param name="tipoDevolucionMotivo">Listado que contiene los motivos de la publicación.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <returns></returns>
        PreInstruccionDocumentoDto PublicarEnSnifaConDenuncia(int preInstruccionId, List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> tipoDevolucionMotivo, FormCollection formCollection, HttpPostedFileBase flDocumento, int usuarioId);

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionAccion.
        /// </summary>
        /// <param name="preInstruccionTipoAccionId">Identificador del tipo de acción de la pre-instrucción</param>
        /// <param name="relPropuestaPreInstruccionId">Identificador de la relación de la propuesta de la pre-instrucción</param>
        /// <param name="fecha">Fecha de la acción</param>
        /// <param name="detalle">Detalle de la acción</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <returns></returns>
        PreInstruccionAccionDto RegistrarPreInstruccionAccion(byte preInstruccionTipoAccionId, int relPropuestaPreInstruccionId, DateTime fecha, string detalle, int usuarioId);

        /// <summary>
        /// Función que ingresa un nuevo registro en la tabla PreInstruccionFecha.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        /// <param name="preInstruccionTipoFechaId">Identificador del tipo de fecha de la pre-instrucción</param>
        /// <param name="fecha">Fecha a registrar</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <returns></returns>
        PreInstruccionFechaDto RegistrarPreInstruccionFecha(int preInstruccionId, byte preInstruccionTipoFechaId, DateTime fecha, int usuarioId);

        /// <summary>
        /// Función que se encarga de ingresar un registro en la tabla PreInstruccionDevolucion.
        /// </summary>
        /// <param name="preInstruccionAccionDto">Objeto PreInstruccionAccionDto</param>
        /// <param name="tipoDevolucionMotivo">Listado que contiene los motivos de la publicación.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <returns></returns>
        Int32 RegistrarPreInstruccionDevolucion(PreInstruccionAccionDto preInstruccionAccionDto, List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> tipoDevolucionMotivo, int usuarioId);

        /// <summary>
        /// Función que ingresa un nuevo registro en la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        /// <param name="preInstruccionTipoDocumentoId">Identificador del tipo de documento</param>
        /// <param name="preInstruccionAccionId">Identificador de la acción de la pre-instrucción</param>
        /// <param name="fechaDocumento">Fecha del documento</param>
        /// <param name="numeroDocumento">Número del documento</param>
        /// <param name="anioDocumento">Año del documento</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <param name="procesoPublico">Indica si el documento se encuentra público en SNIFA</param>
        /// <returns></returns>
        PreInstruccionDocumentoDto RegistrarPreInstruccionAccionDocumento(int preInstruccionId, byte preInstruccionTipoDocumentoId, int preInstruccionAccionId, DateTime fechaDocumento, int? numeroDocumento, short? anioDocumento, HttpPostedFileBase flDocumento, int usuarioId, bool procesoPublico = false);

        /// <summary>
        /// Función que ingresa un nuevo registro en la tabla PreInstruccionBitacora
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        /// <param name="detalle">Detalle de la bitácora</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <returns></returns>
        PreInstruccionBitacoraDto RegistrarPreInstruccionBitacora(int preInstruccionId, string detalle, int usuarioId);

        /// <summary>
        /// Función que valida si una pre-instrucción tiene antecedentes en curso
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        /// <returns></returns>
        Boolean ValidarAntecedentePreInstruccionEnCurso(int preInstruccionId);

        /// <summary>
        /// Genera el memorándum que designa fiscal instructor de una pre-instrucción y lo añade a su expediente
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción</param>
        /// <param name="fechaMemo">Fecha del memorándum</param>
        /// <param name="usuarioId">Identificador del usuario revisor del documento</param>
        /// <returns></returns>
        Task<Boolean> GuardarMemoDesignaFiscalInstructorAsync(int preInstruccionId, DateTime fechaMemo, int usuarioId);

        /// <summary>
        /// Retorna pre-instrucciones bajo ciertos criterios de búsqueda
        /// </summary>
        /// <param name="estadoId">Estados de la preinstruccion</param>
        /// <param name="unidadFiscalizableId">Identificador de la unidad fiscalizable</param>
        /// <param name="personaId">Identificador del titular</param>
        /// <param name="antecedenteId">Identificador del antecedente asociado a la preinstruccion</param>
        /// <param name="tipoAntecenteId">Identificador del Tipo de Antecedente</param>
        /// <param name="page">Número de página</param>
        /// <param name="pageSize">Resultados por página</param>
        /// <returns></returns>
        Task<PagedResult<PreInstruccionBaseDTO>> BuscarPreInstruccionAsync(IEnumerable<byte> estadoId, int? unidadFiscalizableId, int? personaId, int? antecedenteId, byte? tipoAntecenteId, int page = 1, int pageSize = 25);
    }
}