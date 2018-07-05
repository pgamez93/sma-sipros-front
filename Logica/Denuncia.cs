using System;
using System.Diagnostics;
using Logica.Models.Enum;
using LibreriaBaseSma.Base;
using Logica.Models.Repository;
using Logica.Models.IRepository;
using DataTransferObject.General;

namespace Logica
{
    /// <summary>
    /// Clase que contiene todas las funcionalidades de una Denuncia.
    /// </summary>
    public class Denuncia
    {
        #region Métodos
        /// <summary>
        /// Función que permite ingresar denuncias asociadas a una propuesta al saco de antecedentes.
        /// </summary>
        /// <param name="denunciaPropuestaId">Identificador de la propuesta.</param>
        /// <returns></returns>
        public static Proceso RegistrarAntecedenteDenuncia(int denunciaPropuestaId)
        {
            try
            {
                IAntecedenteDenuncia antecedenteDenunciaRepository = new RAntecedenteDenuncia(); // Se crea una instancia al repositorio de la tabla AntecedenteDenuncia.
                return antecedenteDenunciaRepository.RegistrarAntecedenteDenuncia(denunciaPropuestaId); // Se ingresan las denuncias asociadas a la propuesta al saco de antecedentes disponibles.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return new Proceso { Respuesta = false, Mensaje = "Ha ocurrido un error no manejable en el webservice. El detalle es el siguiente " + ex.Message + "." };
            }
        }

        /// <summary>
        /// Función que se encarga de validar si existe una denuncia derivada como antecedente.
        /// </summary>
        /// <param name="denunciaId">Identificador de la denuncia.</param>
        /// <returns></returns>
        public static Proceso ValidarExistenciaDenuncia(int denunciaId)
        {
            var proceso = new Proceso { Mensaje = string.Empty };
            try
            {
                IAntecedenteDenuncia antecedenteDenunciaRepository = new RAntecedenteDenuncia(); // Se crea una instancia al repositorio de la tabla AntecedenteDenuncia.
                proceso.Respuesta = antecedenteDenunciaRepository.ValidarExistenciaDenuncia(denunciaId); // Se valida la existencia de una denuncia en el saco de antecedentes.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                proceso = new Proceso { Respuesta = false, Mensaje = "Ha ocurrido un error no manejable en el webservice. El detalle es el siguiente " + ex.Message + "." };
            }
            return proceso;
        }

        /// <summary>
        /// Función que valida si una denuncia ha sido utilizada como antecedente de una pre-instrucción.
        /// </summary>
        /// <param name="denunciaId">Identificador de la denuncia.</param>
        /// <returns></returns>
        public static Proceso ValidarUtilizacionDenuncia(int denunciaId)
        {
            var proceso = new Proceso { Mensaje = string.Empty };
            try
            {
                IPreInstruccionAntecedente preInstruccionAntecedenteRepository = new RPreInstruccionAntecedente(); // Se crea una instancia al repositorio de la tabla PreInstruccionAntecedente.
                proceso.Respuesta = preInstruccionAntecedenteRepository.Exists((byte) EnumPreInstruccionAntecedenteTipo.Denuncia, denunciaId); // Se valida si la denuncia se encuentra asociada a una pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                proceso = new Proceso { Respuesta = false, Mensaje = "Ha ocurrido un error no manejable en el webservice. El detalle es el siguiente " + ex.Message + "." };
            }
            return proceso;
        }
        #endregion
    }
}