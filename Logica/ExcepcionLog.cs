using System;
using DataTransferObject.Dto;
using Logica.Models.Repository;
using Logica.Models.IRepository;

namespace Logica
{
    /// <summary>
    /// Clase que contiene todas las funcionalidades de ExcepcionLog.
    /// </summary>
    public class ExcepcionLog
    {
        #region Métodos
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
        public static void GuardarExcepcionSistema(string capaSistema, string nombreClase, string nombreMetodo, string tipoExcepcion, string primerInnerException, string segundoInnerException, string mensajeExcepcion, string trazaExcepcion, int usuarioId)
        {
            try
            {
                IExcepcionLog excepcionLogRepository = new RExcepcionLog(); // Se crea una instancia al repositorio de la tabla ExcepcionLog.
                var excepcionLog = new ExcepcionLogDto // Se crea una instancia del objeto ExcepcionLog.
                {
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora del sistema.
                    Clase = nombreClase, // Se asocia el nombre de la clase donde se generó el error.
                    Metodo = nombreMetodo, // Se asocia el nombre del método donde se generó el error.
                    Excepcion = tipoExcepcion, // Se asocia el tipo de la excepción.
                    InnerException = !string.IsNullOrEmpty(primerInnerException) ? primerInnerException : null, // Se asocia la excepción interna.
                    InnerException2 = !string.IsNullOrEmpty(segundoInnerException) ? segundoInnerException : null, // Se asocia la segunda excepción interna.
                    Mensaje = mensajeExcepcion, // Se asocia el mensaje de la excepción.
                    Trace = trazaExcepcion, // Se asocia la traza de la excepción.
                    UsuarioId = usuarioId // Se asocia el id del usuario.
                };
                excepcionLogRepository.Add(excepcionLog); // Se ingresa un registro en la tabla ExcepcionLog.
            }
            catch (Exception)
            {
                // No hacer nada
            }
        }
        #endregion
    }
}