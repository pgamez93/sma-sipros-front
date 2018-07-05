using System;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using iTextSharp.text;
using AutenticacionSma;
using Sipros.Models.Enum;
using System.Diagnostics;
using System.Configuration;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.Repository;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones básicas de reportería del sistema.
    /// </summary>
    [AccesoSma]
    public class ReporteriaController : Controller
    {
        #region ActionResult
        public ActionResult Index()
        {
            return View();
        }
        #endregion

        #region Métodos
        #endregion
    }
}