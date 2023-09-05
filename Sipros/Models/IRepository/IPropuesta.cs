using Sipros.Models.Xml;
using DataTransferObject.Dto;
using System.Threading.Tasks;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla Propuesta.
    /// </summary>
    interface IPropuesta
    {
        /// <summary>
        /// Función que retorna un registro de la tabla Propuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        PropuestaDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla Propuesta.
        /// </summary>
        /// <param name="propuestaDto">Objeto PropuestaDto.</param>
        /// <returns></returns>
        PropuestaDto Add(PropuestaDto propuestaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla Propuesta.
        /// </summary>
        /// <param name="propuestaDto">Objeto PropuestaDto.</param>
        /// <returns></returns>
        PropuestaDto Update(PropuestaDto propuestaDto);

        /// <summary>
        /// Función que retorna un listado de propuestas.
        /// </summary>
        /// <returns></returns>
        IList<Propuesta> ObtenerPropuestas(int antecedenteTipoId = 0, int antecedenteId = 0);

        /// <summary>
        /// Función que retorna un listado de propuestas pendientes.
        /// </summary>
        /// <returns></returns>
        IList<Propuesta> ObtenerPropuestasPendientes(int antecedenteTipoId = 0, int antecedenteId = 0, bool incluirResolucion = true);

        /// <summary>
        /// Función que obtiene una collección de propuestas por tipo de propuesta
        /// </summary>
        /// <param name="propuestaTipoId">Identificador del tipo de propuesta</param>
        /// <param name="resolucionesRespondidas">Si las propuestas están pendientes (false) o respondidas (true)</param>
        /// <returns></returns>
        IList<Propuesta> ObtenerPropuestasByPropuestaTipoId(int propuestaTipoId, bool resolucionesRespondidas, int? usuarioId = null);

        /// <summary>
        /// Función que obntiene un objeto PropuestaTipo
        /// </summary>
        /// <param name="propuestaTipoId">Identificador de PropuestaTipo</param>
        /// <returns></returns>
        PropuestaTipoDto ObtenerPropuestasTipoById(int propuestaTipoId);

        /// <summary>
        /// Función que retorna un resumen de una propuesta determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        Propuesta Resumen(int id);

        /// <summary>
        /// Función que retorna el número correlativo disponible de un memorándum determinado
        /// </summary>
        /// <param name="tipoId">Tipo de memorándum</param>
        /// <param name="anio">Año del memorándum</param>
        /// <returns></returns>
        Task<int> ObtenerNumeroMemorandum(int tipoId, int anio);

        /// <summary>
        /// Función que ingresa el número de memorándum utilizado en un documento
        /// </summary>
        /// <param name="numeroMemorandum">Número del memorándum</param>
        /// <param name="anio">Año del memorándum</param>
        /// <param name="procesoId">Identificador de la pre-instrucción o proceso sancionatorio</param>
        /// <param name="memorandumOrigenId">Identificador del origen del memorándum</param>
        /// <param name="memorandumTipoId">Identificador del tipo de memorándum</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <returns></returns>
        Task<int> SumarNumeroMemorandum(int numeroMemorandum, int anio, int procesoId, int memorandumOrigenId, int memorandumTipoId, int usuarioId);

        /// <summary>
        /// Funcion que permite enviar la propuesta aprobada al servicio que genera los documentos
        /// </summary>
        /// <param name="propuesta"></param>
        /// <param name="encabezado"></param>
        /// <param name="parrafos"></param>
        /// <param name="numeroMemorandum"></param>
        /// <param name="usuarioId"></param>
        /// <returns></returns>
        Task<bool> EnviarPropuesta(Propuesta propuesta, EncabezadoMemorandum encabezado, IList<ParrafoMemorandum> parrafos, int numeroMemorandum, int usuarioId);

        /// <summary>
        /// Función que retorna un listado de propuestas bajo ciertos filtros
        /// </summary>
        /// <param name="propuestaOrigenId">Identificador del origen de la propuesta</param>
        /// <param name="propuestaTipoId">Identificador del tipos de propuesta</param>
        /// <param name="antecedenteId">Identificador del antecedente que origina la propuesta</param>
        /// <returns></returns>
        IList<Propuesta> GetPropuestasByFilters(int propuestaOrigenId, int propuestaTipoId, int antecedenteId);

        /// <summary>
        /// Obtiene el proceso sancion asociado a la propuesta
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta</param>
        /// <param name="antecedenteTipoId">Tipo de antecedente</param>
        /// <param name="antecedenteId">Identificador del antecedente</param>
        /// <returns></returns>
        int GetProcesoSancionByPropuestaPlanificacion(int propuestaId, int antecedenteTipoId);
    }
}