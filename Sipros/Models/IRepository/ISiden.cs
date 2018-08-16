using System;
using System.Collections.Generic;
using LibreriaBaseSma.SidenService;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso al webservice del sistema de denuncias.
    /// </summary>
    interface ISiden
    {
        /// <summary>
        /// Función que se encarga de registrar correctamente los denunciados a un listado de denuncias al momento de formular cargos.
        /// </summary>
        /// <param name="denunciaId">Arreglo que contiene identificadores de denuncias.</param>
        /// <param name="personaId">Arreglo que contiene identificadores de personas.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        Proceso AsociarDenunciadoPorFormulacionCargos(List<int> denunciaId, List<int> personaId, int usuarioId);

        /// <summary>
        /// Función que se encarga de cambiar el estado de las denuncias a "Términado" y copia el documento de formulación de cargos en sus respectivo repositorio de documentos.
        /// </summary>
        /// <param name="denunciaId">Listado de identificadores de denuncias.</param>
        /// <param name="documento">Objeto Documento.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        Proceso FinalizarDenunciaPorFormulacionCargos(List<int> denunciaId, Documento documento, int usuarioId);

        /// <summary>
        /// Función que retorna un objeto de una denuncia determinada.
        /// </summary>
        /// <param name="id">Identificador de la denuncia.</param>
        /// <returns></returns>
        Denuncia GetDenunciaById(int id);

        /// <summary>
        /// Función que retorna un listado de denuncias.
        /// </summary>
        /// <param name="id">Listado de identificadores de denuncias.</param>
        /// <returns></returns>
        IList<Denuncia> GetDenunciaById(IEnumerable<int> id);

        /// <summary>
        /// Función que retorna un listado de denuncias filtradas por unidades fiscalizables y/o regiones.
        /// </summary>
        /// <param name="unidadFiscalizableId">Listado de identificadores de unidades fiscalizables.</param>
        /// <param name="regionId">Listado de identificadores de región.</param>
        /// <returns></returns>
        IList<Denuncia> GetDenunciaByUnidadFiscalizableIdRegionId(IList<int> unidadFiscalizableId, IList<int> regionId);

        /// <summary>
        /// Función que retorna un objeto de una propuesta de denuncia determinada.
        /// </summary>
        /// <param name="id">Identificador de la propuesta.</param>
        /// <returns></returns>
        DenunciaPropuesta GetPropuestaById(int id);

        /// <summary>
        /// Función que retorna un listado de propuestas pendientes de derivación de denuncias a pre-instrucción.
        /// </summary>
        /// <returns></returns>
        IList<DenunciaPropuesta> ListarPropuestaPendientePreInstruccion();

        /// <summary>
        /// Función que retorna un listado de propuestas respondidas de un año determinado.
        /// </summary>
        /// <param name="añoPropuesta">Año a visualizar.</param>
        /// <returns></returns>
        IList<DenunciaPropuesta> ListarPropuestaPreInstruccion(int añoPropuesta);

        /// <summary>
        /// Función que se encarga de responder una propuesta de derivación de denuncias a pre-instrucción.
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta.</param>
        /// <param name="respuesta">Respuesta de la propuesta.</param>
        /// <param name="detalle">Detalle de la propuesta.</param>
        /// <param name="usuarioId">Identificador del usuario que realizó la acción.</param>
        /// <returns></returns>
        Proceso RespuestaPropuestaPreInstruccion(int propuestaId, bool respuesta, string detalle, int usuarioId);

        /// <summary>
        /// Función que se encarga de validar si existe una denuncia de tipo Autodenuncia de un listado de denuncias determinado.
        /// </summary>
        /// <param name="id">Listado de identificadores de denuncias.</param>
        /// <returns></returns>
        Boolean ExisteAutodenuncia(List<int> id);
    }
}