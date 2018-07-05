using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Logica.Models.Repository;
using Logica.Models.IRepository;
using DataTransferObject.General;

namespace Logica
{
    /// <summary>
    /// Clase que contiene las funciones asociadas al programa de cumplimiento.
    /// </summary>
    public class ProcesoSancionProgramaCumplimiento
    {
        #region Métodos
        public static Proceso ActualizarInstrumentoSmaIdProgramaCumplimiento(int procesoSancionId, int instrumentoSmaId, int usuarioId)
        {
            var proceso = new Proceso { Mensaje = string.Empty };
            try
            {
                proceso = ValidarActualizarInstrumentoSmaIdProgramaCumplimiento(procesoSancionId, instrumentoSmaId, usuarioId); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                    return proceso; // Se retorna la respuesta con el error indicado.
                ActualizarInstrumentoSmaId(procesoSancionId, instrumentoSmaId, usuarioId); // Se actualiza el instrumentoSmaId asociado al programa de cumplimiento del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                proceso = new Proceso { Respuesta = false, Mensaje = "Ha ocurrido un error no manejable en el webservice. El detalle es el siguiente " + ex.Message + "." };
            }
            return proceso;
        }
        #endregion

        #region Métodos Privados
        /// <summary>
        /// Función que se encarga de validar los campos necesarios para registrar correctamente el instrumento asociado al programa de cumplimiento a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        private static Proceso ValidarActualizarInstrumentoSmaIdProgramaCumplimiento(int procesoSancionId, int instrumentoSmaId, int usuarioId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (procesoSancionId == 0) // Se valida el identificador del proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El identificador del proceso sancionatorio no puede ser cero.";
                    return proceso;
                }
                IProcesoSancion procesoSancionRepository = new RProcesoSancion(); // Se crea una instancia al repositorio de la tabla ProcesoSancion.
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el registro.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existe registro alguno del proceso sancionatorio.";
                    return proceso;
                }
                // TODO: Revisar porque no funciona el servicio con instrumentos recién creados.
                //if (LibreriaBaseSma.Servicios.Instrumento.GetInstrumentoByInstrumentoSmaId(instrumentoSmaId) == null) // No existe el registro.
                //{
                //    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                //    proceso.Mensaje = "No existe registro alguno del instrumento asociado al programa de cumplimiento.";
                //    return proceso;
                //}
                if (usuarioId == 0) // Se valida el identificador del usuario.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El identificador del usuario no puede ser cero.";
                    return proceso;
                }
                return proceso;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que actualiza el InstrumentoSmaId asociado al programa de cumplimiento de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento SMA.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        private static void ActualizarInstrumentoSmaId(int procesoSancionId, int instrumentoSmaId, int usuarioId)
        {
            try
            {
                IProcesoSancionProgramaCumplimiento procesoSancionProgramaCumplimientoRepository = new RProcesoSancionProgramaCumplimiento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionProgramaCumplimiento.
                var procesoSancionProgramaCumplimiento = procesoSancionProgramaCumplimientoRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionProgramaCumplimiento.
                procesoSancionProgramaCumplimiento.InstrumentoSmaId = instrumentoSmaId; // Se asocia el identificador del instrumento SMA.
                procesoSancionProgramaCumplimiento.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                procesoSancionProgramaCumplimiento.ProcesoPublico = true; // Se cambia el flag de registro público.
                procesoSancionProgramaCumplimiento.UsuarioId = usuarioId; // Se asocia el identificador del usuario que realizó la acción.
                procesoSancionProgramaCumplimientoRepository.Update(procesoSancionProgramaCumplimiento); // Se actualiza un registro de la tabla ProcesoSancionProgramaCumplimiento.
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}