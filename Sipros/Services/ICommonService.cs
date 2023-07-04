using System;
using DataTransferObject.Dto;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Sipros.Services
{
    /// <summary>
    /// Interfaz que contiene las funciones génericas del sistema.
    /// </summary>
    public interface ICommonService
    {
        /// <summary>
        /// Función que retorna una lista de las categorías de las clasificaciones de las infracciones.
        /// </summary>
        /// <returns></returns>
        Task<List<CategoriaClasificacionInfraccionDto>> CategoriaClasificacionInfraccionFetchAll();

        /// <summary>
        /// Función que retorna un listado de las clasificaciones de las infracciones.
        /// </summary>
        /// <returns></returns>
        Task<List<ClasificacionInfraccionDto>> ClasificacionInfraccionFetchAll();

        /// <summary>
        /// Función que se encarga de copiar un documento de un bucket de minio a otro.
        /// </summary>
        /// <param name="objBucket">Objeto que contiene el bucket de origen y el bucket de destino.</param>
        /// <returns></returns>
        Task<Boolean> CopiarArchivoMinio(dynamic objBucket);

        /// <summary>
        /// Función que retorna una lista de las infracciones de competencias de la SMA.
        /// </summary>
        /// <returns></returns>
        Task<List<InfraccionDto>> InfraccionFetchAll();

        /// <summary>
        /// Función que retorna un listado de las sanciones de la SMA.
        /// </summary>
        /// <returns></returns>
        Task<List<SancionDto>> SancionFetchAll();

        /// <summary>
        /// Función que obtiene otros antecedentes asociados a las unidades fiscalizables y separa de los antecedentes ya asociados.
        /// </summary>
        /// <param name="unidadFiscalizableId">Colección de identificadores de unidades fiscalizables</param>
        /// <param name="antecedentesAsociados">Colección de antecedentes ya asociados para descartar del listado de retorno</param>
        /// <returns></returns>
        List<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto> ObtenerOtrosAntecedentes(IEnumerable<int> unidadFiscalizableId, IEnumerable<DataTransferObject.Model.Antecedente> antecedentesAsociados);

    }
}