using System;
using Sipros.SidenService;
using System.Collections.Generic;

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
        SidenService.Proceso AsociarDenunciadoPorFormulacionCargos(int[] denunciaId, int[] personaId, int usuarioId);

        /// <summary>
        /// Función que se encarga de cambiar el estado de las denuncias a "Términado" y copia el documento de formulación de cargos en sus respectivo repositorio de documentos.
        /// </summary>
        /// <param name="denunciaId">Listado de identificadores de denuncias.</param>
        /// <param name="documento">Objeto Documento.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        SidenService.Proceso FinalizarDenunciaPorFormulacionCargos(int[] denunciaId, Documento documento, int usuarioId);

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
        IList<Propuesta> ListarPropuestaPendientePreInstruccion();

        /// <summary>
        /// Función que retorna un listado de propuestas respondidas de un año determinado.
        /// </summary>
        /// <param name="añoPropuesta">Año a visualizar.</param>
        /// <returns></returns>
        IList<PropuestaRespondida> ListarPropuestaPreInstruccion(int añoPropuesta);

        /// <summary>
        /// Función que se encarga de responder una propuesta de derivación de denuncias a pre-instrucción.
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta.</param>
        /// <param name="respuesta">Respuesta de la propuesta.</param>
        /// <param name="detalle">Detalle de la propuesta.</param>
        /// <param name="usuarioId">Identificador del usuario que realizó la acción.</param>
        /// <returns></returns>
        SidenService.Proceso RespuestaPropuestaPreInstruccion(int propuestaId, bool respuesta, string detalle, int usuarioId);
    }
}