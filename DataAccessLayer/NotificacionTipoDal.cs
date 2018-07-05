using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla NotificacionTipo.
    /// </summary>
    public class NotificacionTipoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla NotificacionTipo.
        /// </summary>
        /// <param name="id">Identificador de la tabla NotificacionTipo.</param>
        /// <returns></returns>
        public NotificacionTipoDto GetById(byte id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.NotificacionTipo.SingleOrDefault(i => i.NotificacionTipoId == id && i.EstadoRegistroId).ToDTO();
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