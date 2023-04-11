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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancion.
    /// </summary>
    public class ModeloSancionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro activo en la tabla ModeloSancion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionId, int procesoSancionVersionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancion.Any(m => m.ProcesoSancionId == procesoSancionId && m.ProcesoSancionVersionId == procesoSancionVersionId && m.Vigente && m.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de validar si se encuentra disponible para edición el modelo sancionatorio de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="estadoEdicionId">Identificador del estado de edición del modelo sancionatorio.</param>
        /// <returns></returns>
        public Boolean AvailableForEditing(int procesoSancionId, int procesoSancionVersionId, byte estadoEdicionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancion.Any(m => m.ProcesoSancionId == procesoSancionId && m.ProcesoSancionVersionId == procesoSancionVersionId && m.ModeloSancionEstadoId == estadoEdicionId && m.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el modelo sancionatorio disponible para edición de un proceso sancionatorio determinado
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="estadoEdicionId">Identificador del estado de edición del modelo sancionatorio.</param>
        /// <returns></returns>
        public ModeloSancionDto GetAvailableForEditing(int procesoSancionId, int procesoSancionVersionId, byte estadoEdicionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancion.FirstOrDefault(m => m.ProcesoSancionId == procesoSancionId && m.ProcesoSancionVersionId == procesoSancionVersionId && m.ModeloSancionEstadoId == estadoEdicionId && m.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        public ModeloSancionDto Get(int procesoSancionId, int procesoSancionVersionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancion.SingleOrDefault(m => m.ProcesoSancionId == procesoSancionId && m.ProcesoSancionVersionId == procesoSancionVersionId && m.Vigente && m.EstadoRegistroId).ToDTO();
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