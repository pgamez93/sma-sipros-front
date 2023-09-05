using System.ServiceModel;
using DataTransferObject.General;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicio
{
    [ServiceContract]
    public interface IServicioInterno
    {
        /// <summary>
        /// Función que retorna una lista de los estados de los procesos de fiscalización en DSC.
        /// </summary>
        /// <returns></returns>
        [OperationContract]
        IList<Logica.Models.EstadoProcesoFiscalizacionSancion> FetchAllEstadoProcesoFiscalizacionSancion();

        /// <summary>
        /// Método que se encarga de guardar una excepción ocurrida en el sistema.
        /// </summary>
        /// <param name="capaSistema">Nombre de la capa de sistema de la excepción.</param>
        /// <param name="nombreClase">Nombre de la clase donde se materializó la excepción.</param> 
        /// <param name="nombreMetodo">Nombre de la función o método.</param>
        /// <param name="tipoExcepcion">Nombre del tipo de excepción..</param>
        /// <param name="primerInnerException">Primera excepción interna.</param>
        /// <param name="segundoInnerException">Segunda excepción interna.</param>
        /// <param name="mensajeExcepcion">Mensaje de la excepción.</param>
        /// <param name="trazaExcepcion">Traza de la excepción.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        [OperationContract]
        void GuardarExcepcionSistema(string capaSistema, string nombreClase, string nombreMetodo, string tipoExcepcion, string primerInnerException, string segundoInnerException, string mensajeExcepcion, string trazaExcepcion, int usuarioId);

        /// <summary>
        /// Función que retorna un listado de procesos sancionatorios asociados a un listado de unidades fiscalizables para desplegarlos en el buscador de SAFA.
        /// </summary>
        /// <param name="unidadFiscalizableId">Listado de unidades fiscalizables.</param>
        /// <returns></returns>
        [OperationContract]
        IList<Logica.Models.ProcesoSancion> ListarProcesoSancionBuscadorSafa(IEnumerable<int> unidadFiscalizableId);

        /// <summary>
        /// Función que retorna un listado de procesos sancionatorios para desplegarlos en el buscador de SAFA.
        /// </summary>
        /// <param name="procesoSancionId">Listado de procesos sancionatorios.</param>
        /// <returns></returns>
        [OperationContract]
        IList<Logica.Models.ProcesoSancion> ListarProcesoSancionBuscadorSafaByProcesoSancionId(IEnumerable<int> procesoSancionId);

        /// <summary>
        /// Función que permite ingresar denuncias asociadas a una propuesta al saco de antecedentes.
        /// </summary>
        /// <param name="denunciaPropuestaId">Identificador de la propuesta.</param>
        /// <returns></returns>
        [OperationContract]
        Proceso RegistrarAntecedenteDenuncia(int denunciaPropuestaId);

        /// <summary>
        /// Función que permite ingresar un proceso de fiscalización al saco de antecedentes.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        [OperationContract]
        Task<RespuestaDerivacion> RegistrarAntecedenteProcesoFiscalizacion(int procesoFiscalizacionId, int usuarioId);

        /// <summary>
        /// Función que permite asociar un programa de cumplimiento a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        [OperationContract]
        RespuestaDerivacion RegistrarProgramaCumplimiento(int procesoSancionId, int procesoFiscalizacionId, int usuarioId);

        /// <summary>
        /// Función que retorna la respuesta de una devolución de un proceso de fiscalización determinado.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="antecedenteProcesoFiscalizacionId">Identificador de la tabla AntecedenteProcesoFiscalizacion.</param>
        /// <param name="respuesta">Respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="descripcion">Descripción de la respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        [OperationContract]
        Proceso RespuestaDevolucionFiscalizacion(int preInstruccionDevolucionId, int antecedenteProcesoFiscalizacionId, bool respuesta, string descripcion, int usuarioId);

        /// <summary>
        /// Función que se encarga de validar si existe una denuncia derivada como antecedente de una pre-instrucción.
        /// </summary>
        /// <param name="denunciaId">Identificador de la denuncia.</param>
        /// <returns></returns>
        [OperationContract]
        Proceso ValidarExistenciaDenuncia(int denunciaId);

        /// <summary>
        /// Función que valida si una denuncia ha sido utilizada como antecedente de una pre-instrucción.
        /// </summary>
        /// <param name="denunciaId">Identificador de la denuncia.</param>
        /// <returns></returns>
        [OperationContract]
        Proceso ValidarUtilizacionDenuncia(int denunciaId);
    }
}