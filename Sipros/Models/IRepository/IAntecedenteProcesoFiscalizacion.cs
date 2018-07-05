using System;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla AntecedenteProcesoFiscalizacion.
    /// </summary>
    interface IAntecedenteProcesoFiscalizacion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        AntecedenteProcesoFiscalizacionDto GetByProcesoFiscalizacionId(int id);

        /// <summary>
        /// Función que permite modificar un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="antecedenteProcesoFiscalizacionDto">Objeto AntecedenteProcesoFiscalizacionDto.</param>
        /// <returns></returns>
        AntecedenteProcesoFiscalizacionDto Update(AntecedenteProcesoFiscalizacionDto antecedenteProcesoFiscalizacionDto);

        /// <summary>
        /// Función que retorna un listado de registros de procesos de fiscalización derivados a DSC filtrados a través de un buscador.
        /// </summary>
        /// <param name="nombreUnidadFiscalizable">Nombre de la unidad fiscalizable.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="fechaInicio">Fecha de inicio de derivación del informe de fiscalización.</param>
        /// <param name="fechaTermino">Fecha de término de derivación del informe de fiscalización.</param>
        /// <param name="listadoEstado">Listado de estados filtrados.</param>
        /// <param name="expediente">Expediente de Fiscalización.</param>
        /// <returns></returns>
        IList<DatoProcesoFiscalizacion> BuscarProcesoFiscalizacion(string nombreUnidadFiscalizable, int[] listadoRegion, int[] listadoComuna, DateTime? fechaInicio, DateTime? fechaTermino, int[] listadoEstado, string expediente);
        
        /// <summary>
        /// Función que se encarga de retorna uno o más procesos de fiscalización coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <returns></returns>
        IList<SPS_AntecedenteProcesoFiscalizacion_ResultDto> ListarProcesoFiscalizacionDisponible(string textoBuscador);

        /// <summary>
        /// Función que se encarga de retorna uno o más procesos de fiscalización coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="id">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        IList<SPS_AntecedenteProcesoFiscalizacionByUnidadFiscalizableId_ResultDto> ListarProcesoFiscalizacionByUnidadFiscalizableId(int id);

        /// <summary>
        /// Función que se encarga de retorna un listado de procesos de fiscalización que no han sido considerados como antecedentes de un caso.
        /// </summary>
        /// <returns></returns>
        IList<SPS_ProcesoFiscalizacionNoAsignado_ResultDto> ListarProcesoFiscalizacionNoAsignado();
    }
}