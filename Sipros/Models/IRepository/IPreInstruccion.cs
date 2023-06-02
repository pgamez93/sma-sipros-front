using System;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccion.
    /// </summary>
    public interface IPreInstruccion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        PreInstruccionDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccion.
        /// </summary>
        /// <param name="preInstruccionDto">Objeto PreInstruccionDto.</param>
        /// <returns></returns>
        PreInstruccionDto Add(PreInstruccionDto preInstruccionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccion.
        /// </summary>
        /// <param name="preInstruccionDto">Objeto PreInstruccionDto.</param>
        /// <returns></returns>
        PreInstruccionDto Update(PreInstruccionDto preInstruccionDto);

        /// <summary>
        /// Función que se encarga de crear una pre-instruccionón asociada un listado de unidades fiscalizables y antecedentes determinao.
        /// </summary>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identificador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        /// <param name="denuncia">Listado de denuncias.</param>
        /// <param name="procesoFiscalizacion">Listado de procesos de fiscalización.</param>
        /// <param name="medidaProvisional">Listado de medidas provisionales.</param>
        /// <param name="requerimientoIngreso">Listado de requerimientos de ingreso</param>
        /// <param name="reporteSeguimiento">Listado de reportes de seguimiento.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        DataTransferObject.General.Proceso CrearPreInstruccion(int? instructorId, int? suplenteId, int? tecnicoId, int[] denuncia, int[] procesoFiscalizacion, int[] medidaProvisional, int[] requerimientoIngreso, int[] reporteSeguimiento, int usuarioId);

        /// <summary>
        /// Función que se encarga de generar pre-instrucciones de un listado determinado de procesos de fiscalización.
        /// </summary>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identificador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        /// <param name="procesoFiscalizacion">Listado de procesos de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        DataTransferObject.General.Proceso GenerarPreInstruccionMasivo(int? instructorId, int? suplenteId, int? tecnicoId, int[] procesoFiscalizacion, int usuarioId);

        /// <summary>
        /// Función que retorna un resumen de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        DatoPreInstruccion Resumen(int id);

        /// <summary>
        /// Función que retorna un resumen de un listado de pre-instrucciones.
        /// </summary>
        /// <param name="preInstruccionId">Listado que contiene identificadores de varias pre-instrucciones.</param>
        /// <returns></returns>
        IList<DatoPreInstruccion> Resumen(IEnumerable<int> preInstruccionId);

        /// <summary>
        /// Función que retorna el resumen completo de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        DatoPreInstruccion ResumenCompleto(int id);

        /// <summary>
        /// Función que retorna un listado de registros de pre-instrucción filtrados a través de un buscador.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="unidadFiscalizableId">Identificador de la unidad fiscalizable.</param>
        /// <param name="nombreUnidadFiscalizable">Nombre de la unidad fiscalizable.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="listadoEstado">Listado de estados filtrados.</param>
        /// <param name="listadoInstrumento">Listado de instrumentos filtrados.</param>
        /// <param name="expediente">Expediente de Fiscalización.</param>
        /// <returns></returns>
        IList<DatoPreInstruccion> BuscarPreInstruccion(int? preInstruccionId, int? unidadFiscalizableId, string nombreUnidadFiscalizable, int[] listadoRegion, int[] listadoComuna, int[] listadoEstado, int[] listadoInstrumento, string expediente);

        /// <summary>
        /// Función que retorna un listado histórico de estados de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        IList<SPS_PreInstruccionHistorialEstado_ResultDto> ListadoHistoricoEstado(int id);

        /// <summary>
        /// Función que retorna un listado de pre-instrucciones que se pueden agrupar a través de una palabra clave que se puedan agrupar.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <param name="preinstruccionId">Identificadores de pre-instrucción que no serán considerados en la búsqueda.</param>
        /// <returns></returns>
        IList<DatoPreInstruccion> ListadoBuscadorAgrupacion(string textoBuscador, string preinstruccionId);

        /// <summary>
        /// Función que retorna un listado de pre-instrucciones a través de una palabra clave para poder realizar acciones masivas.
        /// </summary>
        /// <param name="busquedaPorId">Booleano que indica si se busca por identificador o por palabra clave.</param>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <param name="preinstruccionId">Identificadores de pre-instrucción que no serán considerados en la búsqueda.</param>
        /// <returns></returns>
        IList<DatoPreInstruccion> ListadoBuscadorPropuestaMasiva(bool busquedaPorId, string textoBuscador, string preinstruccionId);

        /// <summary>
        /// Función que retorna un listado de pre-instrucciones asociadas a un usuario determinado.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        IList<SPS_PreInstruccionAsignado_ResultDto> ListadoPreInstruccionAsignado(int usuarioId);

        /// <summary>
        /// Función que retorna un listado de los procesos de fiscalización que han sido devueltos a DFZ.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de una pre-instrucción.</param>
        /// <returns></returns>
        IList<SPS_PreInstruccionDevolucion_ResultDto> ListadoDevolucionProcesoFiscalizacion(int preInstruccionId);

        /// <summary>
        /// Función que retorna un listado de procesos de fiscalización asociadas a un listado de pre-instrucciones.
        /// </summary>
        /// <param name="preInstruccionId">Identificadores de pre-instrucción.</param>
        /// <returns></returns>
        IList<SPS_ProcesoFiscalizacionUnidadFiscalizable_ResultDto> ListadoProcesoFiscalizacionUnidadFiscalizable(IEnumerable<int> preInstruccionId);
    }
}