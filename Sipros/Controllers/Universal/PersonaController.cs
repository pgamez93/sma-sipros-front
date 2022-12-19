using System;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;

namespace Sipros.Controllers.Universal
{
    [AnonimoSma]
    public class PersonaController : Controller
    {
        #region PartialViewResult
        public PartialViewResult _Buscar(int tabla = 0)
        {
            ViewBag.ResultadoTabla = tabla;
            return PartialView();
        }

        public PartialViewResult _Ingresar()
        {
            ViewBag.ddlComuna = new SelectList(Diccionario.FetchAllComuna(), "ComunaId", "Nombre"); // Se genera un dropdownlist con las comunas de Chile.
            ViewBag.ddlGenero = new SelectList(Diccionario.FetchAllGenero(), "GeneroId", "Nombre"); // Se genera un dropdownlist con los tipos de genero.
            ViewBag.ddlTipoPersona = new SelectList(Diccionario.FetchAllTipoPersona(), "TipoPersonaId", "Nombre"); // Se genera un dropdownlist de los tipos de persona.
            ViewBag.ddlTipoDireccion = new SelectList(Diccionario.FetchAllTipoDireccion(), "TipoDireccionId", "Nombre"); // Se genera un dropdownlist de los tipos de dirección.
            ViewBag.ddlTipoTelefono = new SelectList(Diccionario.FetchAllTipoTelefono(), "TipoTelefonoId", "Nombre"); // Se genera un dropdownlist de los tipos de teléfono.
            return PartialView();
        }
        #endregion

        #region JsonResult
        /// <summary>
        /// Función que se encarga de retorna uno o más titulares coincidentes al rut o nombre enviado por un formulario.
        /// </summary>
        /// <param name="txtBuscador">Texto del buscador que corresponde al rut o al nombre del titular.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult BuscarPersona(string txtBuscador)
        {
            try
            {
                var result = new { Success = "True", listadoPersona = Persona.GetPersonaConFiltro(txtBuscador.Trim()) };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que permite ingresar un registro en la tabla Persona y sus dependencias.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult IngresarPersona(FormCollection formCollection)
        {
            try
            {
                var txtRut = formCollection["txtRut"].Trim().Replace(".", ""); // Se obtiene el rut de la persona.
                var persona = Persona.GetPersonaByRut(txtRut); // Se obtiene un registro de Persona.
                if (persona != null) // Existe el registro.
                    return Json(new { Success = "False", Mensaje = "La persona ya existe en el sistema, por lo que es imposible volver a ingresarla. Favor de buscarla nuevamente." }, JsonRequestBehavior.AllowGet);
                var personaId = IngresarPersona(txtRut, formCollection); // Se ingresa la persona.
                IngresarPersonaEmail(personaId, formCollection); // Se ingresa el correo de la persona.
                IngresarPersonaTelefono(personaId, formCollection); // Se ingresa el teléfono de la persona.
                IngresarPersonaDireccion(personaId, formCollection); // Se ingresa la dirección de la persona.
                var result = new { Success = "True", Persona = Persona.GetPersonaById(personaId) };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que asocia un listado de representantes a un titular determinado
        /// </summary>
        /// <param name="representantePersonaIds">Listado de identificadores de persona de represenantes</param>
        /// <param name="titularPersonaId">Identificador del titular</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult ActualizarPersonaRelacion(List<int> representantePersonaIds, int titularPersonaId)
        {
            try
            {
                var response = new List<bool>();
                using (var ws = new LibreriaBaseSma.UnidadFiscalizableService.ServiceClient("EndPointTcpUnidadFiscalizable"))
                {
                    foreach (var representantePersonaId in representantePersonaIds)
                    {
                        var respuesta = ws.ActualizarPersonaRelacion(representantePersonaId, titularPersonaId, Functions.ObtenerSistemaId(), 1 , SmaSeguridad.UserId);
                        response.Add(respuesta.Estado == 1);
                    }
                }
                return Json(response.All(i => i), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Métodos
        /// <summary>
        /// Función que se encarga de ingresar una persona al sistema.
        /// </summary>
        /// <param name="rutPersona">Rut de la persona.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private Int32 IngresarPersona(string rutPersona, FormCollection formCollection)
        {
            try
            {
                var ddlTipoPersona = Convert.ToInt32(formCollection["ddlTipoPersona"].Trim()); // Se obtiene el tipo de persona.
                var ddlGenero = Convert.ToInt16(formCollection["ddlGenero"].Trim()); // Se obtiene el genero de persona.
                var txtNombre = formCollection["txtNombreRazonSocial"].Trim(); // Se obtiene el nombre de la persona.
                var txtPaterno = formCollection["txtPaterno"].Trim(); // Se obtiene el apellido paterno de la persona.
                var txtMaterno = formCollection["txtMaterno"].Trim(); // Se obtiene el apellido paterno de la persona.
                var respuesta = Persona.IngresarPersona(ddlTipoPersona, ddlGenero, rutPersona, txtNombre, txtPaterno, txtMaterno, Functions.ObtenerSistemaId(), SmaSeguridad.UserId); // Se ingresa un registro en la tabla Persona.
                if (respuesta) // Se ingreso correctamente la persona.
                    return Persona.GetPersonaByRut(rutPersona).PersonaId;
                else
                    throw new Exception("Error al ingresar la persona. Favor de volver a intentarlo.");
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar un email a una persona determinada.
        /// </summary>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void IngresarPersonaEmail(int personaId, FormCollection formCollection)
        {
            try
            {
                var txtEmail = !string.IsNullOrEmpty(formCollection["txtEmail"]) ? (string[])formCollection.GetValue("txtEmail").ConvertTo(typeof(string[])) : null; // Se genera una lista de string de los correos de la persona.
                if (txtEmail != null) // Existen correos electrónicos.
                {
                    foreach (var email in txtEmail) // Se recorre el arreglo.
                        Persona.IngresarPersonaEmail(personaId, email, Functions.ObtenerSistemaId(), SmaSeguridad.UserId, false); // Se ingresa un registro en la tabla PersonaEmail.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar un teléfono a una persona determinada.
        /// </summary>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void IngresarPersonaTelefono(int personaId, FormCollection formCollection)
        {
            try
            {
                var ddlTipoTelefono = !string.IsNullOrEmpty(formCollection["ddlTipoTelefono"]) ? (byte[])formCollection.GetValue("ddlTipoTelefono").ConvertTo(typeof(byte[])) : null; // Se genera una lista de byte con los tipos de teléfonos.
                var txtCodigoArea = (byte[])formCollection.GetValue("txtCodigoArea").ConvertTo(typeof(byte[])); // Se genera una lista de byte con los códigos de area.
                var txtTelefono = (string[])formCollection.GetValue("txtTelefono").ConvertTo(typeof(string[])); // Se genera una lista de string con los teléfonos.
                var txtExtension = (int[])formCollection.GetValue("txtExtension").ConvertTo(typeof(int[])); // Se genera una lista de entero con la extensión de los teléfonos.
                if (ddlTipoTelefono != null) // Existen teléfonos.
                {
                    for (var i = 0; i < ddlTipoTelefono.Length; i++) // Se recorre el arreglo.
                        Persona.IngresarPersonaTelefono(personaId, ddlTipoTelefono[i], txtCodigoArea[i], txtTelefono[i], txtExtension[i], Functions.ObtenerSistemaId(), SmaSeguridad.UserId); // Se ingresa un registro en la tabla PersonaTelefono.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar una dirección a una persona determinada.
        /// </summary>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void IngresarPersonaDireccion(int personaId, FormCollection formCollection)
        {
            try
            {
                var ddlTipoDireccion = !string.IsNullOrEmpty(formCollection["ddlTipoDireccion"]) ? (int[])formCollection.GetValue("ddlTipoDireccion").ConvertTo(typeof(int[])) : null; // Se genera una lista de byte con los tipos de dirección.
                var txtCalle = (string[])formCollection.GetValue("txtCalle").ConvertTo(typeof(string[])); // Se genera una lista de string con la información de la calle de la dirección.
                var txtNumeroDireccion = (string[])formCollection.GetValue("txtNumeroDireccion").ConvertTo(typeof(string[])); // Se genera una lista de string con la información del número de la dirección.
                var txtComplemento = (string[])formCollection.GetValue("txtComplemento").ConvertTo(typeof(string[])); // Se genera una lista de string con la información del complemento de la dirección.
                var ddlComuna = (int[])formCollection.GetValue("ddlComuna").ConvertTo(typeof(int[])); // Se genera una lista de entero con las comunas.
                var txtCodigoPostal = (string[])formCollection.GetValue("txtCodigoPostal").ConvertTo(typeof(string[])); // Se genera una lista de string con la información del código postal.
                if (ddlTipoDireccion != null) // Existen direcciones.
                {
                    for (var i = 0; i < ddlTipoDireccion.Length; i++) // Se recorre el arreglo.
                        Persona.IngresarPersonaDireccion(personaId, ddlTipoDireccion[i], txtCalle[i], txtNumeroDireccion[i], txtComplemento[i], ddlComuna[i], txtCodigoPostal[i], Functions.ObtenerSistemaId(), SmaSeguridad.UserId); // Se ingresa un registro en la tabla PersonaDireccion.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}