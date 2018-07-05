using System;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;

namespace Sipros.Controllers.General
{
    [AnonimoSma]
    public class AccountController : Controller
    {
        #region ActionResult
        /// <summary>
        /// Función que redireccioná en caso de ser necesarios al formulario de autenticación o al index del sistema.
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            if (SmaSeguridad.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            else
                return RedirectToAction("Login");
        }

        /// <summary>
        /// Retorna un formulario para poder logearse en el sistema.
        /// </summary>
        /// <param name="returnUrl">Url de la página que redireccionará al momento de logearse.</param>
        /// <returns></returns>
        public ActionResult Login(string returnUrl)
        {
            if (SmaSeguridad.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Se validan las credenciales del usuario para logearse en el sistema.
        /// </summary>
        /// <param name="txtNombre">Nombre de usuario.</param>
        /// <param name="txtPassword">Clave del usuario.</param>
        /// <param name="hdnReturnUrl">Url de la página que redireccionará al momento de logearse.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Login(string txtNombre, string txtPassword, string hdnReturnUrl)
        {
            try
            {
                if (SmaSeguridad.IniciarSesion(txtNombre, txtPassword)) // Se validan las credenciales de acceso de un usuario en el sistema.
                {
                    if (!string.IsNullOrEmpty(hdnReturnUrl))
                        return Redirect(hdnReturnUrl);
                    else
                        return RedirectToAction("Index", "Home");
                }
                else
                    ViewBag.Error = "El nombre de usuario y/o la contraseña especificados son incorrectos.";
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
            }
            return View();
        }

        /// <summary>
        /// Retorna un formulario para que el usuario cambie su propia clave.
        /// </summary>
        /// <returns></returns>
        [AccesoSma]
        public ActionResult CambiarClave()
        {
            return View();
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Se comprueba la contraseña actual y si coincide se procede a realizar el cambio de contraseña.
        /// </summary>
        /// <param name="txtClaveActual">Contraseña actual del usuario.</param>
        /// <param name="txtClave">Contraseña nueva del usuario.</param>
        /// <param name="txtClave2">Confirmación de la nueva contraseña.</param>
        /// <returns></returns>
        [AccesoSma, HttpPost]
        public ActionResult CambiarClave(string txtClaveActual, string txtClave, string txtClave2)
        {
            try
            {
                if (!txtClave.Equals(txtClave2)) // Contraseña no es la misma.
                    return View("Error"); // Se redirecciona a la pagina de error.
                if (!SmaSeguridad.CambiarContraseña(SmaSeguridad.UserId, txtClaveActual.Trim(), txtClave.Trim())) // Se cambia la contraseña del usuario.
                {
                    TempData["Error"] = "Ha ocurrido un error al intentar cambiar la contraseña. Favor de volver a intentarlo.";
                    return View("Error");
                }
                else // Caso contrario.
                    return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que se encarga de eliminar todos los datos de la sesión.
        /// </summary>
        /// <returns></returns>
        public ActionResult LogOff()
        {
            SmaSeguridad.CerrarSesion();
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Retorna una vista que comunica al usuario que no posee los perfiles necesarios para acceder.
        /// </summary>
        /// <returns></returns>
        public ActionResult AccesoDenegado()
        {
            return View();
        }
        #endregion
    }
}