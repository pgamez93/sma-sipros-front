using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla RequerimientoInformacionDestinatario.
    /// </summary>
    public class RequerimientoInformacionDestinatarioDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla RequerimientoInformacionDestinatario.
        /// </summary>
        /// <param name="id">Identificador de la tabla RequerimientoInformacionDestinatario.</param>
        /// <returns></returns>
        public RequerimientoInformacionDestinatarioDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RequerimientoInformacionDestinatario.SingleOrDefault(p => p.RequerimientoInformacionDestinatarioId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los destinatarios de un requerimiento de información.
        /// </summary>
        /// <returns></returns>
        public IList<RequerimientoInformacionDestinatarioDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RequerimientoInformacionDestinatario.Where(e => e.EstadoRegistroId).OrderBy(e => e.GlosaDestinatario).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        #endregion
    }
}