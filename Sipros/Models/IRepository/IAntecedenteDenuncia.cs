using System;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla AntecedenteDenuncia.
    /// </summary>
    interface IAntecedenteDenuncia
    {
        /// <summary>
        /// Función que se encarga de retorna una o más denuncias asociadas a una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="id">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        IList<Int32?> GetDenunciaByUnidadFiscalizableId(int id);

        /// <summary>
        /// Función que se encarga de retorna una o más denuncias coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <returns></returns>
        IList<VWS_ListadoAntecedenteDenunciaDto> ListarDenunciaDisponible(string textoBuscador);

        /// <summary>
        /// Función que retorna un listado de registros de denuncias derivadas a DSC filtrados a través de un buscador.
        /// </summary>
        /// <param name="nombreUnidadFiscalizable">Nombre de la unidad fiscalizable.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="fechaInicio">Fecha de inicio de derivación de la denuncia.</param>
        /// <param name="fechaTermino">Fecha de término de derivación de la denuncia.</param>
        /// <param name="expediente">Expediente de una denuncia.</param>
        /// <returns></returns>
        IList<Denuncia> BuscarDenuncia(string nombreUnidadFiscalizable, int[] listadoRegion, int[] listadoComuna, DateTime? fechaInicio, DateTime? fechaTermino, string expediente);
    }
}