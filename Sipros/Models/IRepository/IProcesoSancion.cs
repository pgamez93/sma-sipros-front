using System;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancion.
    /// </summary>
    interface IProcesoSancion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="id">Identificador de una pre-instrucción.</param>
        /// <returns></returns>
        Boolean ExistsByPreInstruccionId(int id);

        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="expediente">Expediente de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        Boolean ExistsByExpediente(string expediente);

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        ProcesoSancionDto GetById(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancion.
        /// </summary>
        /// <param name="expediente">Expediente de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        ProcesoSancionDto GetByExpediente(string expediente);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <returns></returns>
        ProcesoSancionDto Add(ProcesoSancionDto procesoSancionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancion.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <returns></returns>
        ProcesoSancionDto Update(ProcesoSancionDto procesoSancionDto);

        /// <summary>
        /// Función que retorna un listado de un resumen de procedimientos sancionatorios asociados a un instructor o técnico determinado.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <param name="opcion">Tipo de listado a obtener.</param>
        /// <returns></returns>
        IList<SPS_PanelControlSancionatorio_ResultDto> FetchAllByUsuarioId(int usuarioId, byte opcion);

        /// <summary>
        /// Función que retorna un listado de procedimientos sancionatorios por dilación.
        /// </summary>
        /// <param name="opcion">1) 3 años en curso y aún no se han terminado; 2) PDC en ejecución más de 1 año; 3) Sin movimiento en 6 meses</param>
        /// <param name="usuarioId">Identificador del encargado. Nulo si es jefatura para listar todos los casos</param>
        /// <returns></returns>
        IList<SPS_PanelControlDilacion_ResultDto> ProcesosSancionatoriosPorDilacion(byte opcion, int? usuarioId);

        /// <summary>
        /// Función que retorna un resumen liviano de un procedimiento sancionatorio determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        DatoProcesoSancion Resumen(int id);

        /// <summary>
        /// Función que retorna el resumen completo de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        DatoProcesoSancion ResumenCompleto(int id);

        /// <summary>
        /// Función que retorna un listado de registros de procedimientos sancionatorios filtrados a través de un buscador.
        /// </summary>
        /// <param name="unidadFiscalizableId">Identificador de la unidad fiscalizable.</param>
        /// <param name="nombre">Nombre del titular o de la unidad fiscalizable.</param>
        /// <param name="listadoInstrumento">Listado de instrumentos filtrados.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="listadoCategoria">Listado de las categorías filtradas.</param>
        /// <param name="listadoEstado">Listado de estados filtrados.</param>
        /// <param name="expedienteFiscalizacion">Expediente de fiscalización.</param>
        /// <param name="expediente">Expediente del sancionatorio.</param>
        /// <returns></returns>
        IList<DatoProcesoSancion> BuscarProcesoSancion(int? unidadFiscalizableId, string nombre, int[] listadoInstrumento, int[] listadoRegion, int[] listadoComuna, int[] listadoCategoria, int[] listadoEstado, string expedienteFiscalizacion, string expediente);

        /// <summary>
        /// Función que retorna el penúltimo estado de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        Byte ObtenerPenultimoEstado(int id);

        /// <summary>
        /// Función que se encarga de bifurcar un procedimiento sancionatorio y generar uno nuevo de tipo de programa de cumplimiento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="expediente">Expediente del nuevo proceso sancionatorio.</param>
        /// <param name="hechos">Listado de hechos.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        DataTransferObject.General.Proceso BifurcarProcesoSancionatorio(int procesoSancionId, string expediente, string hechos, int usuarioId);
    }
}