using System;
using System.Linq;
using System.Text;
using AutenticacionSma;
using System.Diagnostics;
using Logica.Models.Enum;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Logica.Models.Repository;
using DataTransferObject.Model;
using Logica.Models.IRepository;
using DataTransferObject.General;
using System.Collections.Generic;

namespace Logica
{
    /// <summary>
    /// Clase que contiene todas las funcionalidades de una Pre-Instrucción.
    /// </summary>
    public class PreInstruccion
    {
        #region Métodos
        /// <summary>
        /// Función que retorna la respuesta de una devolución de un proceso de fiscalización determinado.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="antecedenteProcesoFiscalizacionId">Identificador de la tabla AntecedenteProcesoFiscalizacion.</param>
        /// <param name="respuesta">Respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="descripcion">Descripción de la respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        public static Proceso RespuestaDevolucionFiscalizacion(int preInstruccionDevolucionId, int antecedenteProcesoFiscalizacionId, bool respuesta, string descripcion, int usuarioId)
        {
            var proceso = new Proceso();
            try
            {
                proceso = ValidarRespuestaDerivacionFiscalizacion(preInstruccionDevolucionId, antecedenteProcesoFiscalizacionId, respuesta, descripcion, usuarioId); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                    return proceso; // Se retorna la respuesta con el error indicado.
                var fechaRegistro = DateTime.Now; // Se obtiene la fecha y hora actual del sistema.
                IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                var antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.GetById(antecedenteProcesoFiscalizacionId); // Se obtiene un registro de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                ActualizarPreInstruccionDevolucionProcesoFiscalizacion(preInstruccionDevolucionId, antecedenteProcesoFiscalizacion.ProcesoFiscalizacionId, respuesta, descripcion, fechaRegistro, usuarioId); // Se actualiza un registro de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                IPreInstruccionDevolucion preInstruccionDevolucionRepository = new RPreInstruccionDevolucion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucion.
                var tipoDevolucionMotivoId = preInstruccionDevolucionRepository.ObtenerTipoDevolucionMotivoId(preInstruccionDevolucionId);                
                var tipoDevolucionMotivo = LibreriaBaseSma.Servicios.Diccionario.GetTipoDevolucionMotivoById(tipoDevolucionMotivoId); // Se obtiene el tipo de devolución realizada.
                switch (tipoDevolucionMotivo.TipoDevolucion.TipoDevolucionId) // Se valida el tipo de devolución.
                {
                    case (int)EnumTipoDevolucion.Derivacion: // Derivación.
                        CambiarEstadoPreInstruccionPorDevolucionParcial(preInstruccionDevolucionId, fechaRegistro, usuarioId); // Se actualiza el estado de la pre-instrucción a través de la recepción de la devolución.
                        break;
                    case (int)EnumTipoDevolucion.Publicacion: // Publicación en SNIFA.
                        ReversaDevolucionAntecedenteProcesoFiscalizacion(antecedenteProcesoFiscalizacion, fechaRegistro, usuarioId); // Se reactivan los procesos de fiscalización.
                        ReactivarPreInstruccion(antecedenteProcesoFiscalizacion.ProcesoFiscalizacionId, fechaRegistro, usuarioId); // Se reactivan las pre-instrucciones asociadas al proceso de fiscalización.
                        break;
                }
                EnviarCorreoNotificacionDevolucion(antecedenteProcesoFiscalizacion.ProcesoFiscalizacionId, preInstruccionDevolucionId, respuesta, descripcion, fechaRegistro, usuarioId, tipoDevolucionMotivo); // Se genera notificaciones y correo electrónico informando lo realizado.
                proceso.Mensaje = "Acción realizada satisfactoriamente."; // Se asocia el mensaje de la respuesta.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name, usuarioId);
                proceso = new Proceso { Respuesta = false, Mensaje = "Ha ocurrido un error no manejable en el webservice. El detalle es el siguiente " + ex.Message + "." };
            }
            return proceso;
        }
        #endregion

        #region Métodos Privados
        /// <summary>
        /// Función que se encarga de validar los campos necesarios para registrar correctamente la respuesta de una derivación de un proceso de fiscalización determinado.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="antecedenteProcesoFiscalizacionId">Identificador de la tabla AntecedenteProcesoFiscalizacion.</param>
        /// <param name="respuesta">Respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="descripcion">Descripción de la respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        private static Proceso ValidarRespuestaDerivacionFiscalizacion(int preInstruccionDevolucionId, int antecedenteProcesoFiscalizacionId, bool respuesta, string descripcion, int usuarioId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (preInstruccionDevolucionId == 0) // Se valida el identificador del proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El identificador de la devolución de la pre-instrucción no puede ser cero.";
                    return proceso;
                }
                IPreInstruccionDevolucion preInstruccionDevolucionRepository = new RPreInstruccionDevolucion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucion.
                if (preInstruccionDevolucionRepository.GetById(preInstruccionDevolucionId) == null) // No existe el registro.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existe registro alguno de la devolución de la pre-instrucción.";
                    return proceso;
                }
                if (antecedenteProcesoFiscalizacionId == 0) // Se valida el identificador del proceso de fiscalización.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El identificador del antecedente del proceso de fiscalización no puede ser cero.";
                    return proceso;
                }
                IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                if (antecedenteProcesoFiscalizacionRepository.GetById(antecedenteProcesoFiscalizacionId) == null) // No existe el registro.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existe registro alguno del antecedente del proceso de fiscalización.";
                    return proceso;
                }
                if (respuesta == false && string.IsNullOrEmpty(descripcion)) // Se valida la descripción de la devolución.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "La descripción de la respuesta de la devolución del proceso de fiscalización es obligatoria.";
                    return proceso;
                }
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
        /// Método que se encarga de actualizar un registro de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="respuesta">Respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="descripcion">Descripción de la respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="fechaRegistro">Fecha y hora actual de la acción.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static void ActualizarPreInstruccionDevolucionProcesoFiscalizacion(int preInstruccionDevolucionId, int procesoFiscalizacionId, bool respuesta, string descripcion, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                IPreInstruccionDevolucionProcesoFiscalizacion preInstruccionDevolucionProcesoFiscalizacionRepository = new RPreInstruccionDevolucionProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                var preInstruccionDerivacionProcesoFiscalizacion = preInstruccionDevolucionProcesoFiscalizacionRepository.Get(preInstruccionDevolucionId, procesoFiscalizacionId); // Se obtiene un registro de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                preInstruccionDerivacionProcesoFiscalizacion.Respuesta = respuesta; // Se asocia la respuesta de la derivación del proceso de fiscalización.
                preInstruccionDerivacionProcesoFiscalizacion.Detalle = !string.IsNullOrEmpty(descripcion) ? descripcion.Trim() : null; // Se asocia la descripción de la devolución.
                preInstruccionDerivacionProcesoFiscalizacion.FechaRegistro = fechaRegistro; // Se asocia la fecha y hora actual del sistema.
                preInstruccionDerivacionProcesoFiscalizacion.UsuarioId = usuarioId; // Se asocia el identificador del usuario que realizó la acción.
                preInstruccionDevolucionProcesoFiscalizacionRepository.Update(preInstruccionDerivacionProcesoFiscalizacion); // Se actualiza un registro de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar el estado de una pre-instrucción al ser responda una devolcución parcial de un proceso de fiscalización.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="fechaRegistro">Fecha y hora actual de la acción.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static void CambiarEstadoPreInstruccionPorDevolucionParcial(int preInstruccionDevolucionId, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                IPreInstruccion preInstruccionRepository = new RPreInstruccion(); // Se crea una instancia al repositorio de la tabla PreInstruccion.
                IPreInstruccionDevolucion preInstruccionDevolucionRepository = new RPreInstruccionDevolucion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucion.
                IPreInstruccionAgrupacion preInstruccionAgrupacionRepository = new RPreInstruccionAgrupacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionAgrupacion.
                var preInstruccionId = preInstruccionDevolucionRepository.GetPreInstruccionIdByPreInstruccionDevolucionId(preInstruccionDevolucionId); // Se obtiene el identificador de la pre-instrucción.
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                    {
                        var preInstruccion = preInstruccionRepository.GetById(item.PreInstruccionId); // Se obtiene un registro de la tabla PreInstruccion.
                        preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.InformeRevisado; // Se cambia el estado de la pre-instrucción.
                        preInstruccion.FechaRegistro = fechaRegistro; // Se actualiza la fecha y hora actual de sistema.
                        preInstruccion.UsuarioId = usuarioId; // Se actualiza el usuario que realizó la acción.
                        preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                    }
                }
                else // Caso contrario.
                {
                    var preInstruccion = preInstruccionRepository.GetById(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccion.
                    preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.InformeRevisado; // Se cambia el estado de la pre-instrucción.
                    preInstruccion.FechaRegistro = fechaRegistro; // Se actualiza la fecha y hora actual de sistema.
                    preInstruccion.UsuarioId = usuarioId; // Se actualiza el usuario que realizó la acción.
                    preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar el estado de una pre-instrucción al no ser acogida la devolución de al menos un proceso de fiscalización asociado a éste.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="fechaRegistro">Fecha y hora actual de la acción.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static void CambiarEstadoPreInstruccionPorDevolucionParcialAceptada(int preInstruccionDevolucionId, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                IPreInstruccion preInstruccionRepository = new RPreInstruccion(); // Se crea una instancia al repositorio de la tabla PreInstruccion.
                IPreInstruccionDevolucion preInstruccionDevolucionRepository = new RPreInstruccionDevolucion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucion.
                IPreInstruccionAgrupacion preInstruccionAgrupacionRepository = new RPreInstruccionAgrupacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionAgrupacion.
                IPreInstruccionDevolucionProcesoFiscalizacion preInstruccionDevolucionProcesoFiscalizacionRepository = new RPreInstruccionDevolucionProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                var listadoDevolucionProcesoFiscalizacion = preInstruccionDevolucionProcesoFiscalizacionRepository.FetchAll(preInstruccionDevolucionId); // Se obtiene un listado de registros de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                if (listadoDevolucionProcesoFiscalizacion.Any(l => l.Respuesta == null) == false && listadoDevolucionProcesoFiscalizacion.Any(l => l.Respuesta == false) == false) // Se valida que se hayan respondido todas las devoluciones satisfactoriamente.
                {
                    var preInstruccionId = preInstruccionDevolucionRepository.GetPreInstruccionIdByPreInstruccionDevolucionId(preInstruccionDevolucionId); // Se obtiene el identificador de la pre-instrucción.
                    if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                    {
                        var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                        var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                        foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        {
                            var preInstruccion = preInstruccionRepository.GetById(item.PreInstruccionId); // Se obtiene un registro de la tabla PreInstruccion.
                            preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.InformeRevisado; // Se cambia el estado de la pre-instrucción.
                            preInstruccion.FechaRegistro = fechaRegistro; // Se actualiza la fecha y hora actual de sistema.
                            preInstruccion.UsuarioId = usuarioId; // Se actualiza el usuario que realizó la acción.
                            preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                        }
                    }
                    else // Caso contrario.
                    {
                        var preInstruccion = preInstruccionRepository.GetById(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccion.
                        preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.InformeRevisado; // Se cambia el estado de la pre-instrucción.
                        preInstruccion.FechaRegistro = fechaRegistro; // Se actualiza la fecha y hora actual de sistema.
                        preInstruccion.UsuarioId = usuarioId; // Se actualiza el usuario que realizó la acción.
                        preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que actualiza el estado a "Devolución Definitiva" a un proceso de fiscalización determinado.
        /// </summary>
        /// <param name="antecedenteProcesoFiscalizacionDto">Objeto AntecedenteProcesoFiscalizacionDto.</param>
        /// <param name="fechaRegistro">Fecha y hora actual de la acción.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static void ReversaDevolucionAntecedenteProcesoFiscalizacion(AntecedenteProcesoFiscalizacionDto antecedenteProcesoFiscalizacionDto, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                antecedenteProcesoFiscalizacionDto.AntecedenteEstadoId = (byte)EnumAntecedenteEstado.Disponible; // Se cambia el estado del antecedente.
                antecedenteProcesoFiscalizacionDto.FechaRegistro = fechaRegistro; // Se asocia la fecha y hora actual del sistema.
                antecedenteProcesoFiscalizacionDto.UsuarioId = usuarioId; // Se asocia el id del usuario que realizó la acción.
                antecedenteProcesoFiscalizacionRepository.Update(antecedenteProcesoFiscalizacionDto); // Se actualiza un registro de la tabla AntecedenteProcesoFiscalizacion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de reactivar una pre-instrucción por una derivación de un proceso de fiscalización ya devuelto.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="fechaRegistro">Fecha asociada a la modificación del registro.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static void ReactivarPreInstruccion(int procesoFiscalizacionId, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                var listadoPreInstruccionEstadoId = new List<byte> { (byte)EnumPreInstruccionEstado.DevueltoFiscalizacion, (byte)EnumPreInstruccionEstado.DerivadoFiscalizacion };
                IPreInstruccionAntecedente preInstruccionAntecedenteRepository = new RPreInstruccionAntecedente(); // Se crea una instancia al repositorio de la tabla PreInstruccionAntecedente.
                var listadoPreInstruccionId = preInstruccionAntecedenteRepository.GetPreInstruccionIdByProcesoFiscalizacionId(new[] { procesoFiscalizacionId }); // Se obtiene un listado de pre-instrucciones que tienen asociado el proceso de fiscalización.
                if (listadoPreInstruccionId != null && listadoPreInstruccionId.Any()) // Existen pre-instrucciones.
                {
                    IPreInstruccion preInstruccionRepository = new RPreInstruccion(); // Se crea una instancia al repositorio de la tabla PreInstrucción.
                    foreach (var preInstruccionId in listadoPreInstruccionId) // Se recorre el listado.
                    {
                        var preInstruccion = preInstruccionRepository.GetById(preInstruccionId); // Se obtiene un registro de la tabla PreInstrucción.
                        if (listadoPreInstruccionEstadoId.Contains(preInstruccion.PreInstruccionEstadoId)) // Estado Devuelto o Derivado a DFZ.
                        {
                            preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso; // Se asocia el nuevo estado de la pre-instrucción.
                            preInstruccion.FechaRegistro = fechaRegistro; // Se asocia la fecha y hora actual del sistema.
                            preInstruccion.UsuarioId = usuarioId; // Se asocia el identificador del usuario que realizó la acción.
                            preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la PreInstrucción.
                            EnviarCorreoReactivarPreInstruccion(preInstruccionId, procesoFiscalizacionId, usuarioId); // Se envía un correo electrónico a los encargados de la pre-instrucción.
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando que se ha reactivado una pre-instrucción ya que se ha vuelto a derivar a DSC un proceso de fiscalización devuelto definitivamente.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de una pre-instrucción.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        public static void EnviarCorreoReactivarPreInstruccion(int preInstruccionId, int procesoFiscalizacionId, int usuarioId)
        {
            const string subject = "Cambio de estado de Pre-Instrucción por derivación de Proceso de Fiscalización - SIPROS";
            var sb = new StringBuilder();
            try
            {
                IProcesoFiscalizacion procesoFiscalizacionRepository = new RProcesoFiscalizacion(); // Se crea una instancia al repositorio de ProcesoFiscalización.
                IPreInstruccion preInstruccionRepository = new RPreInstruccion(); // Se crea una instancia al repositorio de la tabla PreInstrucción.
                var preInstruccion = preInstruccionRepository.Resumen(preInstruccionId); // Se obtiene el resumen de una pre-instrucción.
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Se informa que desde SISFA se ha realizado una derivación del proceso de fiscalización <b>" + procesoFiscalizacionRepository.GetById(procesoFiscalizacionId).Expediente + "</b>, el cual se encontraba devuelto definitivamente por sistema, por lo que el estado de la pre-instrucción ha cambiado a <b>En Curso</b>. El detalle de la pre-instrucción es el siguiente:</p>");
                sb.Append(String.Format("<b>Pre-Instrucción Id: {0}</b><ul>", preInstruccion.PreInstruccion.PreInstruccionId));
                if (preInstruccion.Personas.Any()) // Existen personas asociadas.
                {
                    sb.Append("<li>Titular(es)<ul>");
                    foreach (var persona in preInstruccion.Personas) // Se recorre el listado de titulares.
                        sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                    sb.Append("</ul></li>");
                }
                if (preInstruccion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
                {
                    sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                    foreach (var unidadFiscalizable in preInstruccion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                        sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                    sb.Append("</ul></li>");
                }
                if (preInstruccion.Antecedentes.Any()) // Existen antecedentes asociados.
                {
                    sb.Append("<li>Antecedente(s)<ul>");
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                    {
                        sb.Append("<li>Informes de Fiscalización<ul>");
                        foreach (var informe in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                            sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                    {
                        sb.Append("<li>Denuncias<ul>");
                        foreach (var denuncia in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                            sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                    {
                        sb.Append("<li>Medidas Provisionales<ul>");
                        foreach (var medidaProvisional in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                            sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                    {
                        sb.Append("<li>Reportes de Seguimiento<ul>");
                        foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
                            sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul>");
                sb.Append("<p>El usuario que ha realizado la derivación del proceso de fiscalización es: <b>" + Functions.ObtenerInformacionUsuario(usuarioId).NombreCompleto + "</b></p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = SmaHelper.ObtenerCorreoJefatura(); // Se obtiene una lista de los correos que las personas con perfil jefe.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, null, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar el estado de una pre-instrucción al no ser acogida la devolución de al menos un proceso de fiscalización asociado a éste.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="fechaRegistro">Fecha y hora actual de la acción.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static void CambiarEstadoPreInstruccionPorDevolucionNoAceptada(int preInstruccionDevolucionId, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                IPreInstruccion preInstruccionRepository = new RPreInstruccion(); // Se crea una instancia al repositorio de la tabla PreInstruccion.
                IPreInstruccionDevolucion preInstruccionDevolucionRepository = new RPreInstruccionDevolucion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucion.
                IPreInstruccionAgrupacion preInstruccionAgrupacionRepository = new RPreInstruccionAgrupacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionAgrupacion.
                var preInstruccionId = preInstruccionDevolucionRepository.GetPreInstruccionIdByPreInstruccionDevolucionId(preInstruccionDevolucionId); // Se obtiene el identificador de la pre-instrucción.
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                    {
                        var preInstruccion = preInstruccionRepository.GetById(item.PreInstruccionId); // Se obtiene un registro de la tabla PreInstruccion.
                        if (preInstruccion.PreInstruccionEstadoId != (byte)EnumPreInstruccionEstado.EnCurso) // Se valida el estado de la pre-instrucción.
                        {
                            preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso; // Se cambia el estado de la pre-instrucción.
                            preInstruccion.FechaRegistro = fechaRegistro; // Se actualiza la fecha y hora actual de sistema.
                            preInstruccion.UsuarioId = usuarioId; // Se actualiza el usuario que realizó la acción.
                            preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                        }
                    }
                }
                else // Caso contrario.
                {
                    var preInstruccion = preInstruccionRepository.GetById(preInstruccionDevolucionRepository.GetPreInstruccionIdByPreInstruccionDevolucionId(preInstruccionDevolucionId)); // Se obtiene un registro de la tabla PreInstruccion.
                    if (preInstruccion.PreInstruccionEstadoId != (byte)EnumPreInstruccionEstado.EnCurso) // Se valida el estado de la pre-instrucción.
                    {
                        preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso; // Se cambia el estado de la pre-instrucción.
                        preInstruccion.FechaRegistro = fechaRegistro; // Se actualiza la fecha y hora actual de sistema.
                        preInstruccion.UsuarioId = usuarioId; // Se actualiza el usuario que realizó la acción.
                        preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de generar una notificación y envíar un correo electrónico de la devolución de un proceso de fiscalización determinado.
        /// </summary>
        private static void EnviarCorreoNotificacionDevolucion(int procesoFiscalizacionId, int preInstruccionDevolucionId, bool respuesta, string descripcion, DateTime fechaRegistro, int usuarioId, LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo tipoDevolucionMotivo)
        {
            try
            {
                IPreInstruccion preInstruccionRepository = new RPreInstruccion(); // Se crea una instancia al repositorio de la tabla PreInstruccion.
                IPreInstruccionDevolucion preInstruccionDevolucionRepository = new RPreInstruccionDevolucion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucion.
                var preInstruccion = preInstruccionRepository.Resumen(preInstruccionDevolucionRepository.GetPreInstruccionIdByPreInstruccionDevolucionId(preInstruccionDevolucionId)); // Se obtiene el resumen de una pre-instrucción determinada.
                var procesoFiscalizacion = preInstruccion.Antecedentes.SingleOrDefault(a => a.Tipo.Equals("DFZ") && a.AntecedenteId == procesoFiscalizacionId); // Se obtiene el proceso de fiscalización asociado como antecedente de la pre-instrucción.
                GenerarNotificacionRespuestaDevolucion(preInstruccion, procesoFiscalizacion, respuesta, descripcion, fechaRegistro, usuarioId, tipoDevolucionMotivo); // Se genera una notificación informando lo realizado.
                EnviarCorreoRespuestaDevolucion(preInstruccion, procesoFiscalizacion, respuesta, descripcion, fechaRegistro, usuarioId, tipoDevolucionMotivo); // Se envía un correo electrónico informando lo realizado.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al responder una propuesta de acción de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccion">Objeto DatoPreInstruccion.</param>
        /// <param name="antecedente">Objeto Antecedente.</param> 
        /// <param name="respuesta">Respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="descripcion">Descripción de la respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="fechaRegistro">Fecha y hora actual de la acción.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <param name="tipoDevolucionMotivo">Objeto TipoDevolucionMotivo.</param>
        private static void GenerarNotificacionRespuestaDevolucion(DatoPreInstruccion preInstruccion, DataTransferObject.Model.Antecedente antecedente, bool respuesta, string descripcion, DateTime fechaRegistro, int usuarioId, LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo tipoDevolucionMotivo)
        {
            string titulo = "Pre-Instrucción - Respuesta de " + tipoDevolucionMotivo.TipoDevolucion.Nombre + " de Proceso de Fiscalización"; // Se define el título de la notificación.
            var detalle = new StringBuilder();
            try
            {
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(SmaHelper.ObtenerListaEncargado(preInstruccion.Encargado.TitularId, preInstruccion.Encargado.SuplenteId, preInstruccion.Encargado.TecnicoId)).ToList(); // Se obtiene una listado de encargados con su respectiva información.
                listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
                detalle.Append("Se ha " + (respuesta ? "aprobado" : "rechazado") + " la derivación asociada al proceso de fiscalización <b>" + antecedente.Expediente + "</b> de la pre-instrucción #" + preInstruccion.PreInstruccion.PreInstruccionId + ".");
                var notificacion = GenerarNotificacion((byte)EnumNotificacionTipo.RespuestaDevoluciónProcesoFiscalización, titulo, detalle.ToString(), preInstruccion.PreInstruccion.PreInstruccionId, fechaRegistro, usuarioId); // Se genera la notificación de la asignación de encargados.
                foreach (var item in listadoUsuario.Distinct()) // Se recorre el listado.
                    GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        /// <summary>
        /// Función que genera un objeto con la información de una notificación determinada.
        /// </summary>
        /// <param name="notificaciontipoId">Identificador del tipo de notificación.</param>
        /// <param name="titulo">Título de la notificación.</param>
        /// <param name="descripcion">Detalle de la notificación.</param>
        /// <param name="origenId">Identificador del origen de la notificación.</param>
        /// <param name="fechaRegistro">Fecha y hora actual de la acción.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        private static NotificacionDto GenerarNotificacion(byte notificaciontipoId, string titulo, string descripcion, int origenId, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                INotificacion notificacionRepository = new RNotificacion(); // Se crea una instancia al repositorio de la tabla Notificacion.
                var notificacion = new NotificacionDto // Se crea una instancia del objeto NotificacionDto.
                {
                    NotificacionTipoId = notificaciontipoId, // Se asocia el tipo de notificación.
                    FechaRegistro = fechaRegistro, // Se asocia la fecha y hora actual.
                    Titulo = titulo, // Se asocia el título de la notificación.
                    Descripcion = descripcion, // Se asocia la descripción de la notificación.
                    OrigenId = origenId, // Se asocia el identificador del origen de la notificación.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = usuarioId // Se asocia el id del usuario que realizó la creación.
                };
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                return notificacion;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que genera un objeto con la información de la persona a quién se le asigna una notificación determinada.
        /// </summary>
        /// <param name="notificacionId">Identificador de la notificación.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        private static void GenerarNotificacionPersona(int notificacionId, int usuarioId)
        {
            try
            {
                INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona(); // Se crea una instancia al repositorio de la tabla Notificacion.
                notificacionPersonaRepository.Add(new NotificacionPersonaDto // Se crea una instancia del objeto NotificacionPersonaDto.
                {
                    NotificacionId = notificacionId, // Se asocia el identificador de la notificación.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = usuarioId // Se asocia el identificador del usuario.
                }); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de la propuesta de agrupación de dos o más pre-instrucciones.
        /// </summary>
        /// <param name="preInstruccion">Objeto DatoPreInstruccion.</param>
        /// <param name="antecedente">Objeto Antecedente.</param> 
        /// <param name="respuesta">Respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="descripcion">Descripción de la respuesta de la devolución del proceso de fiscalización.</param>
        /// <param name="fechaRegistro">Fecha y hora actual de la acción.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <param name="tipoDevolucionMotivo">Objeto TipoDevolucionMotivo.</param>
        private static void EnviarCorreoRespuestaDevolucion(DatoPreInstruccion preInstruccion, DataTransferObject.Model.Antecedente antecedente, bool respuesta, string descripcion, DateTime fechaRegistro, int usuarioId, LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo tipoDevolucionMotivo)
        {
            var sb = new StringBuilder();
            try
            {
                string subject = "Respuesta de " + tipoDevolucionMotivo.TipoDevolucion.Nombre + " de Proceso de Fiscalización - SIPROS";
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(SmaHelper.ObtenerListaEncargado(preInstruccion.Encargado.TitularId, preInstruccion.Encargado.SuplenteId, preInstruccion.Encargado.TecnicoId)); // Se obtiene una listado de encargados con su respectiva información.
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido recibida la respuesta de la derivación asociada al proceso de fiscalización <b>" + antecedente.Expediente + "</b>. El detalle es el siguiente:</p>");
                sb.Append("<p>Tipo de Devolución: <b>" + tipoDevolucionMotivo.TipoDevolucion.Nombre + "</b><br />");
                sb.Append("Motivo: <b>" + tipoDevolucionMotivo.DevolucionMotivo.Nombre + "</b><br />");
                sb.Append("Fecha Respuesta: <b>" + fechaRegistro.ToShortDateString() + "</b><br />");
                sb.Append("Respuesta: <b>" + (respuesta ? "Aprobada" : "Rechazada") + "</b><br />");
                if (!string.IsNullOrEmpty(descripcion)) // Detalle de la respuesta.
                    sb.Append("Detalle Respuesta: <b>" + descripcion.Trim() + "</b><br />");
                sb.Append("La respuesta fue realizada por: <b>" + Functions.ObtenerInformacionUsuario(usuarioId).NombreCompleto + "</b>.</p>");
                sb.Append("<p>Para visualizar los detalles de la pre-instrucción y/o del proceso de fiscalización, ir al SIPROS.</p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = string.Join(",", listadoUsuario.Where(u => u.Email != null).Select(u => u.Email).Distinct()); // Se obtienen los destinatarios del correo electrónico.
                var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}