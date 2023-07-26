using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataTransferObject.General;

namespace Servicio
{
    /// <summary>
    /// Clase que implementa las funciones y/o métodos de la interface IServicioInterno.
    /// </summary>
    public class ServicioInterno : IServicioInterno
    {
        #region Métodos
        public IList<Logica.Models.EstadoProcesoFiscalizacionSancion> FetchAllEstadoProcesoFiscalizacionSancion()
        {
            return Logica.ProcesoFiscalizacion.FetchAllEstadoProcesoFiscalizacionSancion();
        }

        public void GuardarExcepcionSistema(string capaSistema, string nombreClase, string nombreMetodo, string tipoExcepcion, string primerInnerException, string segundoInnerException, string mensajeExcepcion, string trazaExcepcion, int usuarioId)
        {
            Logica.ExcepcionLog.GuardarExcepcionSistema(capaSistema, nombreClase, nombreMetodo, tipoExcepcion, primerInnerException, segundoInnerException, mensajeExcepcion, trazaExcepcion, usuarioId);
        }

        public IList<Logica.Models.ProcesoSancion> ListarProcesoSancionBuscadorSafa(IEnumerable<int> unidadFiscalizableId)
        {
            return Logica.Safa.ListarProcesoSancionBuscadorSafa(unidadFiscalizableId);
        }

        public IList<Logica.Models.ProcesoSancion> ListarProcesoSancionBuscadorSafaByProcesoSancionId(IEnumerable<int> procesoSancionId)
        {
            return Logica.Safa.ListarProcesoSancionBuscadorSafaByProcesoSancionId(procesoSancionId);
        }

        public Proceso RegistrarAntecedenteDenuncia(int denunciaPropuestaId)
        {
            return Logica.Denuncia.RegistrarAntecedenteDenuncia(denunciaPropuestaId);
        }

        public Task<RespuestaDerivacion> RegistrarAntecedenteProcesoFiscalizacion(int procesoFiscalizacionId, int usuarioId)
        {
            return Logica.ProcesoFiscalizacion.RegistrarAntecedenteProcesoFiscalizacion(procesoFiscalizacionId, usuarioId);
        }

        public RespuestaDerivacion RegistrarProgramaCumplimiento(int procesoSancionId, int procesoFiscalizacionId, int usuarioId)
        {
            return Logica.ProcesoFiscalizacion.RegistrarProgramaCumplimiento(procesoSancionId, procesoFiscalizacionId, usuarioId);
        }

        public Proceso RespuestaDevolucionFiscalizacion(int preInstruccionDevolucionId, int antecedenteProcesoFiscalizacionId, bool respuesta, string descripcion, int usuarioId)
        {
            return Logica.PreInstruccion.RespuestaDevolucionFiscalizacion(preInstruccionDevolucionId, antecedenteProcesoFiscalizacionId, respuesta, descripcion, usuarioId);
        }

        public Proceso ValidarExistenciaDenuncia(int denunciaId)
        {
            return Logica.Denuncia.ValidarExistenciaDenuncia(denunciaId);
        }

        public Proceso ValidarUtilizacionDenuncia(int denunciaId)
        {
            return Logica.Denuncia.ValidarUtilizacionDenuncia(denunciaId);
        }
        #endregion
    }
}