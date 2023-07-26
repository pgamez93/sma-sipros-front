using System;
using System.Linq;
using System.Text;
using Logica.Models;
using AutenticacionSma;
using Logica.Models.Enum;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Logica.Models.Repository;
using Logica.Models.IRepository;
using System.Collections.Generic;
using DataTransferObject.General;
using DataTransferObject.Dto.ExternalDto;
using System.Threading.Tasks;

namespace Logica
{
    /// <summary>
    /// Clase que contiene todas las funcionalidades de un Proceso de Fiscalización.
    /// </summary>
    public class ProcesoFiscalizacion
    {
        #region Métodos
        /// <summary>
        /// Función que retorna una lista de los estados de los procesos de fiscalización en DSC.
        /// </summary>
        /// <returns></returns>
        public static IList<EstadoProcesoFiscalizacionSancion> FetchAllEstadoProcesoFiscalizacionSancion()
        {
            var listadoEstadoProcesoFiscalizacionSancion = new List<EstadoProcesoFiscalizacionSancion>();
            try
            {
                IEstadoProcesoFiscalizacionSancion estadoProcesoFiscalizacionSancionRepository = new REstadoProcesoFiscalizacionSancion(); // Se crea una instancia al repositorio de la tabla EstadoProcesoFiscalizacionSancion.
                var listadoEstadoProcesoFiscalizacionSancionDto = estadoProcesoFiscalizacionSancionRepository.FetchAll(); // Se obtiene un listado de los estados.
                if (listadoEstadoProcesoFiscalizacionSancionDto != null) // Existe el registro.
                    foreach (var estadoProcesoFiscalizacionSancion in listadoEstadoProcesoFiscalizacionSancionDto) // Se recorre el listado.
                        listadoEstadoProcesoFiscalizacionSancion.Add((EstadoProcesoFiscalizacionSancion)estadoProcesoFiscalizacionSancion); // Se hace un Cast al objeto EstadoProcesoFiscalizacionSancion.
                else
                    listadoEstadoProcesoFiscalizacionSancion = null;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                listadoEstadoProcesoFiscalizacionSancion = null;
            }
            return listadoEstadoProcesoFiscalizacionSancion;
        }

        /// <summary>
        /// Función que permite ingresar un proceso de fiscalización al saco de antecedentes.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        public static async Task<RespuestaDerivacion> RegistrarAntecedenteProcesoFiscalizacion(int procesoFiscalizacionId, int usuarioId)
        {
            var respuestaDerivacion = new RespuestaDerivacion(); // Se crea una instancia del objeto RespuestaDerivacion.
            try
            {
                respuestaDerivacion = ValidarRegistrarAntecedenteProcesoFiscalizacion(procesoFiscalizacionId, usuarioId); // Se validan las condiciones mínimas para realizar la acción.
                if (!respuestaDerivacion.Respuesta) // Existe algún error de validación.
                    return respuestaDerivacion; // Se retorna la respuesta con el error indicado.
                var fechaRegistro = DateTime.Now; // Se obtiene la fecha y hora actual del sistema.
                IProcesoSancionProgramaCumplimiento procesoSancionProgramaCumplimientoRepository = new RProcesoSancionProgramaCumplimiento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionProgramaCumplimiento.
                var procesoFiscalizacion = procesoSancionProgramaCumplimientoRepository.GetProgramaCumplimientoByProcesoFiscalizacionId(procesoFiscalizacionId); // Se obtiene el proceso de fiscalización asociado al programa de cumplimiento.
                if (procesoFiscalizacion != null) // Existe el registro
                {
                    respuestaDerivacion.RespuestaDerivacionId = RegistrarAntecedenteProcesoFiscalizacionPdC(procesoFiscalizacionId, fechaRegistro, usuarioId); // Se ingresa la recepción del proceso de fiscalización en Sipros.
                    RegistrarProcesoSancionAntecedente(procesoFiscalizacion.ProcesoSancionId, procesoFiscalizacionId, fechaRegistro, usuarioId); // Se asocia el proceso de fiscalización al proceso sancionatorio.
                    ActualizarProcesoSancionProgramaCumplimiento(procesoFiscalizacion.ProcesoSancionId, procesoFiscalizacionId, fechaRegistro, usuarioId); // Se asocia el proceso de fiscalización al programa de cumplimiento.
                    EnviarCorreoRecepcionProgramaCumplimiento(procesoFiscalizacion.ProcesoSancionId, procesoFiscalizacionId); // Se envía un correo electrónico a los encargados del proceso sancionatorio y a jefatura.
                }
                else // Caso contrario.
                    respuestaDerivacion.RespuestaDerivacionId = RegistrarAntecedenteProcesoFiscalizacion(procesoFiscalizacionId, fechaRegistro, usuarioId); // Se ingresa la recepción del proceso de fiscalización en Sipros.
                respuestaDerivacion.Mensaje = "Acción realizada satisfactoriamente."; // Se asocia el mensaje de la respuesta.

                NotificarRegistroAntecedente(procesoFiscalizacionId, (byte)EnumProcesoSancionTipoAntecedente.ProcesoFiscalización);// ??? Tipo a considerar en esta parte del flujo
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                respuestaDerivacion = new RespuestaDerivacion { Respuesta = false, Mensaje = "Ha ocurrido un error no manejable en el webservice. El detalle es el siguiente " + ex.Message + "." };
            }
            return respuestaDerivacion;
        }

        public static async void NotificarRegistroAntecedente(int antecedenteId, byte antecedenteTipoId)
        {
            try
            {
                if (antecedenteTipoId == (byte)EnumPreInstruccionAntecedenteTipo.ProcesoFiscalización || antecedenteTipoId == (byte)EnumProcesoSancionTipoAntecedente.ProcesoFiscalización)
                {
                    IProcesoFiscalizacion procesoFiscalizacionRepository = new RProcesoFiscalizacion();
                    ProcesoFiscalizacionDto procesoFiscalizacionDto = await procesoFiscalizacionRepository.GetProcesoFiscalizacionAsync(antecedenteId);
                    if (procesoFiscalizacionDto != null)
                    {
                        IPreInstruccion preInstruccionRepository = new RPreInstruccion();
                        IProcesoSancion procesoSancionRepository = new RProcesoSancion();
                        var estadosPreInstruccionExcluir = new List<byte>()
                        {
                            (byte)EnumPreInstruccionEstado.PublicadoEnSnifa,
                            (byte)EnumPreInstruccionEstado.DerivadoFiscalía,
                            (byte)EnumPreInstruccionEstado.DerivadoFiscalizacion,
                            (byte)EnumPreInstruccionEstado.PerteneceSancionatorio,
                            (byte)EnumPreInstruccionEstado.CorreccionPreProcedimientalTerminado
                        };
                        var estadosProcesoExcluir = new List<byte>()
                        {
                            (byte)EnumProcesoSancionEstado.TerminadoPdc,
                            (byte)EnumProcesoSancionEstado.TerminadoSanción,
                            (byte)EnumProcesoSancionEstado.TerminadoArchivado,
                            (byte)EnumProcesoSancionEstado.TerminadoAbsolución
                        };
                        var preInstrucciones = preInstruccionRepository.GetPreInstruccionesByUnidadFiscalizable(procesoFiscalizacionDto.UnidadFiscalizable.Id, estadosPreInstruccionExcluir);
                        var procesosSancion = procesoSancionRepository.GetProcesoSancionByUnidadFiscalizable(procesoFiscalizacionDto.UnidadFiscalizable.Id, estadosProcesoExcluir);
                        if (preInstrucciones.Any() || procesosSancion.Any())
                        {
                            List<int> lstUsuariosEncargados = new List<int>();
                            if (preInstrucciones.Count > 0)
                            {
                                foreach (var pre in preInstrucciones)
                                {
                                    if (pre.Encargado.TitularId != null)
                                        lstUsuariosEncargados.Add((int)pre.Encargado.TitularId);
                                    if (pre.Encargado.SuplenteId != null)
                                        lstUsuariosEncargados.Add((int)pre.Encargado.SuplenteId);
                                    if (pre.Encargado.TecnicoId != null)
                                        lstUsuariosEncargados.Add((int)pre.Encargado.TecnicoId);
                                }
                            }
                            if (procesosSancion.Count > 0)
                            {
                                foreach (var pre in procesosSancion)
                                {
                                    if (pre.EncargadoSancion.TitularId != null)
                                        lstUsuariosEncargados.Add((int)pre.EncargadoSancion.TitularId);
                                    if (pre.EncargadoSancion.SuplenteId != null)
                                        lstUsuariosEncargados.Add((int)pre.EncargadoSancion.SuplenteId);
                                    if (pre.EncargadoSancion.TecnicoId != null)
                                        lstUsuariosEncargados.Add((int)pre.EncargadoSancion.TecnicoId);
                                }
                            }
                            SmaHelper.EnviarEmailRegistroAntecedente(procesoFiscalizacionDto.Expediente, antecedenteTipoId, procesoFiscalizacionDto.UnidadFiscalizable.Nombre, lstUsuariosEncargados.Distinct());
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
        /// Función que permite asociar un programa de cumplimiento a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        public static RespuestaDerivacion RegistrarProgramaCumplimiento(int procesoSancionId, int procesoFiscalizacionId, int usuarioId)
        {
            var respuestaDerivacion = new RespuestaDerivacion(); // Se crea una instancia del objeto Proceso.
            try
            {
                respuestaDerivacion = ValidarRegistrarProgramaCumplimiento(procesoSancionId, procesoFiscalizacionId, usuarioId); // Se validan las condiciones mínimas para realizar la acción.
                if (!respuestaDerivacion.Respuesta) // Existe algún error de validación.
                    return respuestaDerivacion; // Se retorna la respuesta con el error indicado.
                var fechaRegistro = DateTime.Now; // Se obtiene la fecha y hora actual del sistema.
                respuestaDerivacion.RespuestaDerivacionId = RegistrarAntecedenteProcesoFiscalizacionPdC(procesoFiscalizacionId, fechaRegistro, usuarioId); // Se ingresa la recepción del proceso de fiscalización en Sipros.
                RegistrarProcesoSancionAntecedente(procesoSancionId, procesoFiscalizacionId, fechaRegistro, usuarioId); // Se asocia el proceso de fiscalización al proceso sancionatorio.
                ActualizarProcesoSancionProgramaCumplimiento(procesoSancionId, procesoFiscalizacionId, fechaRegistro, usuarioId); // Se asocia el proceso de fiscalización al programa de cumplimiento.
                EnviarCorreoRecepcionProgramaCumplimiento(procesoSancionId, procesoFiscalizacionId); // Se envía un correo electrónico a los encargados del proceso sancionatorio y a jefatura.
                respuestaDerivacion.Mensaje = "Acción realizada satisfactoriamente."; // Se asocia el mensaje de la respuesta.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name, usuarioId);
                respuestaDerivacion = new RespuestaDerivacion { Respuesta = false, Mensaje = "Ha ocurrido un error no manejable en el webservice. El detalle es el siguiente " + ex.Message + "." };
            }
            return respuestaDerivacion;
        }
        #endregion

        #region Métodos Privados
        private static RespuestaDerivacion ValidarRegistrarAntecedenteProcesoFiscalizacion(int procesoFiscalizacionId, int usuarioId)
        {
            try
            {
                var respuestaDerivacion = new RespuestaDerivacion { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (procesoFiscalizacionId == 0) // Se valida el identificador del proceso de fiscalización.
                {
                    respuestaDerivacion.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    respuestaDerivacion.Mensaje = "El identificador del proceso de fiscalización no puede ser cero.";
                    return respuestaDerivacion;
                }
                if (usuarioId == 0) // Se valida el identificador del usuario.
                {
                    respuestaDerivacion.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    respuestaDerivacion.Mensaje = "El identificador del usuario no puede ser cero.";
                    return respuestaDerivacion;
                }
                return respuestaDerivacion;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de validar los campos necesarios para registrar correctamente el proceso de fiscalización correspondiente al programa de cumplimiento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        private static RespuestaDerivacion ValidarRegistrarProgramaCumplimiento(int procesoSancionId, int procesoFiscalizacionId, int usuarioId)
        {
            try
            {
                var respuestaDerivacion = new RespuestaDerivacion { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (procesoSancionId == 0) // Se valida el identificador del proceso sancionatorio.
                {
                    respuestaDerivacion.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    respuestaDerivacion.Mensaje = "El identificador del proceso sancionatorio no puede ser cero.";
                    return respuestaDerivacion;
                }
                IProcesoSancion procesoSancionRepository = new RProcesoSancion();
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el proceso sancionatorio.
                {
                    respuestaDerivacion.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    respuestaDerivacion.Mensaje = "No existe registro alguno del proceso sancionatorio.";
                    return respuestaDerivacion;
                }
                if (procesoFiscalizacionId == 0) // Se valida el identificador del proceso de fiscalización.
                {
                    respuestaDerivacion.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    respuestaDerivacion.Mensaje = "El identificador del proceso de fiscalización no puede ser cero.";
                    return respuestaDerivacion;
                }
                if (usuarioId == 0) // Se valida el identificador del usuario.
                {
                    respuestaDerivacion.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    respuestaDerivacion.Mensaje = "El identificador del usuario no puede ser cero.";
                    return respuestaDerivacion;
                }
                return respuestaDerivacion;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="fechaRegistro">Fecha asociada a la modificación del registro.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static Int32 RegistrarAntecedenteProcesoFiscalizacion(int procesoFiscalizacionId, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                int antecedenteProcesoFiscalizacionId = 0; // Se declara la variable asociada al identificador de la tabla AntecedenteProcesoFiscalizacion.
                IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla AntecedenteProcesoFiscalizacion.
                if (!antecedenteProcesoFiscalizacionRepository.Exists(procesoFiscalizacionId)) // No existe el registro.
                {
                    var antecedenteProcesoFiscalizacion = new AntecedenteProcesoFiscalizacionDto // Se crea una instancia del objeto AntecedenteProcesoFiscalizacion.
                    {
                        ProcesoFiscalizacionId = procesoFiscalizacionId, // Se asocia el identificador del proceso de fiscalización.
                        AntecedenteProcesoFiscalizacionTipoId = (byte)EnumAntecedenteProcesoFiscalizacionTipo.Programa, // Se asocia el tipo asociado al proceso de fiscalización.
                        AntecedenteEstadoId = (byte)EnumAntecedenteEstado.Disponible, // Se asocia el estado disponible al registro.
                        FechaRegistro = fechaRegistro, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = usuarioId // Se asocia el identificador del usuario que realizó la acción.
                    };
                    antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.Add(antecedenteProcesoFiscalizacion); // Se ingresa un nuevo registro en la tabla AntecedenteProcesoFiscalizacion.
                    antecedenteProcesoFiscalizacionId = antecedenteProcesoFiscalizacion.AntecedenteProcesoFiscalizacionId; // Se asocia el identificador de la tabla AntecedenteProcesoFiscalizacion.
                }
                else // Caso contrario.
                {
                    var antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.GetByProcesoFiscalizacionId(procesoFiscalizacionId); // Se obtiene un registro de la AntecedenteProcesoFiscalizacion.
                    antecedenteProcesoFiscalizacionId = antecedenteProcesoFiscalizacion.AntecedenteProcesoFiscalizacionId; // Se asocia el identificador de la tabla AntecedenteProcesoFiscalizacion.
                }
                return antecedenteProcesoFiscalizacionId;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="fechaRegistro">Fecha asociada a la modificación del registro.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static Int32 RegistrarAntecedenteProcesoFiscalizacionPdC(int procesoFiscalizacionId, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                int antecedenteProcesoFiscalizacionId = 0; // Se declara la variable asociada al identificador de la tabla AntecedenteProcesoFiscalizacion.
                IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla AntecedenteProcesoFiscalizacion.
                if (!antecedenteProcesoFiscalizacionRepository.Exists(procesoFiscalizacionId)) // No existe el registro.
                {
                    var antecedenteProcesoFiscalizacion = new AntecedenteProcesoFiscalizacionDto // Se crea una instancia del objeto AntecedenteProcesoFiscalizacion.
                    {
                        ProcesoFiscalizacionId = procesoFiscalizacionId, // Se asocia el identificador del proceso de fiscalización.
                        AntecedenteProcesoFiscalizacionTipoId = (byte)EnumAntecedenteProcesoFiscalizacionTipo.ProgramaCumplimiento, // Se asocia el tipo asociado al proceso de fiscalización.
                        AntecedenteEstadoId = (byte)EnumAntecedenteEstado.NoDisponible, // Se asocia el estado no disponible al registro.
                        FechaRegistro = fechaRegistro, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro inactivo.
                        UsuarioId = usuarioId // Se asocia el identificador del usuario que realizó la acción.
                    };
                    antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.Add(antecedenteProcesoFiscalizacion); // Se ingresa un nuevo registro en la tabla AntecedenteProcesoFiscalizacion.
                    antecedenteProcesoFiscalizacionId = antecedenteProcesoFiscalizacion.AntecedenteProcesoFiscalizacionId; // Se asocia el identificador de la tabla AntecedenteProcesoFiscalizacion.
                }
                else // Caso contrario.
                {
                    var antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.GetByProcesoFiscalizacionId(procesoFiscalizacionId); // Se obtiene un registro de la AntecedenteProcesoFiscalizacion.
                    antecedenteProcesoFiscalizacion.AntecedenteEstadoId = 4; // Se asocia el estado no disponible al registro.
                    antecedenteProcesoFiscalizacion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                    antecedenteProcesoFiscalizacion.UsuarioId = usuarioId; // Se asocia el identificador del usuario que realizó la acción.
                    antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.Update(antecedenteProcesoFiscalizacion); // Se actualiza un registro de la tabla AntecedenteProcesoFiscalizacion.
                    antecedenteProcesoFiscalizacionId = antecedenteProcesoFiscalizacion.AntecedenteProcesoFiscalizacionId; // Se asocia el identificador de la tabla AntecedenteProcesoFiscalizacion.
                }
                return antecedenteProcesoFiscalizacionId;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar un registro de la tabla ProcesoSancionAntecedente.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="fechaRegistro">Fecha asociada a la modificación del registro.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static void RegistrarProcesoSancionAntecedente(int procesoSancionId, int procesoFiscalizacionId, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                IProcesoSancionAntecedente procesoSancionAntecedenteRepository = new RProcesoSancionAntecedente(); // Se crea una instancia al repositorio de la tabla ProcesoSancionAntecedente.
                if (!procesoSancionAntecedenteRepository.Exists(procesoSancionId, (byte)EnumProcesoSancionTipoAntecedente.ProcesoFiscalización, procesoFiscalizacionId)) // No existe el registro.
                {
                    var procesoSancionAntecedente = new ProcesoSancionAntecedenteDto // Se crea una instancia del objeto ProcesoSancionAntecedenteDto.
                    {
                        ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                        ProcesoSancionTipoAntecedenteId = (byte)EnumProcesoSancionTipoAntecedente.ProcesoFiscalización, // Se asocia el identificador del tipo de antecedente.
                        AntecedenteId = procesoFiscalizacionId, // Se asocia el identificador del antecedente.
                        FechaRegistro = fechaRegistro, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = usuarioId // Se asocia el identificador del usuario que realizó la acción.
                    };
                    procesoSancionAntecedenteRepository.Add(procesoSancionAntecedente); // Se ingresa un registro en la tabla ProcesoSancionAntecedente.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar un registro de la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <param name="fechaRegistro">Fecha asociada a la modificación del registro.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private static void ActualizarProcesoSancionProgramaCumplimiento(int procesoSancionId, int procesoFiscalizacionId, DateTime fechaRegistro, int usuarioId)
        {
            try
            {
                IProcesoSancionProgramaCumplimiento procesoSancionProgramaCumplimientoRepository = new RProcesoSancionProgramaCumplimiento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionProgramaCumplimiento.
                var procesoSancionProgramaCumplimiento = procesoSancionProgramaCumplimientoRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionProgramaCumplimiento.
                procesoSancionProgramaCumplimiento.ProcesoFiscalizacionId = procesoFiscalizacionId; // Se asocia el identificador del proceso de fiscalización.
                procesoSancionProgramaCumplimiento.FechaRegistro = fechaRegistro; // Se asocia la fecha y hora actual del sistema.
                procesoSancionProgramaCumplimiento.UsuarioId = usuarioId; // Se asocia el identificador del usuario que realizó la acción.
                procesoSancionProgramaCumplimientoRepository.Update(procesoSancionProgramaCumplimiento); // Se actualiza un registro de la tabla ProcesoSancionProgramaCumplimiento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando que se ha recibido un proceso de fiscalización asociado a un programa de cumplimiento determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalizacion </param>
        public static void EnviarCorreoRecepcionProgramaCumplimiento(int procesoSancionId, int procesoFiscalizacionId)
        {
            const string subject = "Aviso de recepción de Programa de Cumplimiento - SIPROS";
            var sb = new StringBuilder();
            IProcesoSancion procesoSancionRepository = new RProcesoSancion(); // Se crea una instancia al repositorio de la tabla ProcesoSancion.
            var procesoSancion = procesoSancionRepository.Resumen(procesoSancionId); // Se obtiene un resumen de un proceso sancionatorio.

            var informe = procesoSancion.Antecedentes.FirstOrDefault(a => a.AntecedenteId == procesoFiscalizacionId && a.Tipo == "DFZ");
            var expediente = informe?.Expediente ?? string.Empty;

            var listadoUsuario = SmaSeguridad.ObtenerUsuario(SmaHelper.ObtenerListaEncargado(procesoSancion.EncargadoSancion.TitularId, procesoSancion.EncargadoSancion.SuplenteId, procesoSancion.EncargadoSancion.TecnicoId)); // Se obtiene una listado de encargados con su respectiva información.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS se comunica que ha se ha recibido un proceso de fiscalización de origen programa de cumplimiento <strong>"+ expediente +"</strong>, el cual ha sido incorporado al procedimiento sancionatorio:</p>");
            sb.Append(String.Format("<p>Expediente: {0}</p>", procesoSancion.ProcesoSancion.Expediente));
            sb.Append("<ul>");
            if (procesoSancion.Personas.Any()) // Existen personas asociadas.
            {
                sb.Append("<li>Titular(es)<ul>");
                foreach (var persona in procesoSancion.Personas) // Se recorre el listado de titulares.
                    sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
            {
                sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                foreach (var unidadFiscalizable in procesoSancion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                    sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                sb.Append("</ul></li>");
            }
            sb.Append("</ul>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = string.Join(",", listadoUsuario.Where(u => u.Email != null).Select(u => u.Email).Distinct()); // Se obtienen los destinatarios del correo electrónico.
            var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }
        #endregion
    }
}