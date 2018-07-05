using System;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionInstructorFiscalia.
    /// </summary>
    public class ProcesoSancionInstructorFiscaliaDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionInstructorFiscalia.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public ProcesoSancionInstructorFiscaliaDto GetByProcesoSancionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionInstructorFiscalia.SingleOrDefault(p => p.ProcesoSancionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionInstructorFiscalia.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int procesoSancionId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var procesoSancionInstructorFiscalia = GetByProcesoSancionId(procesoSancionId);
                    if (procesoSancionInstructorFiscalia != null) // Existen registros.
                    {
                        procesoSancionInstructorFiscalia.FechaRegistro = DateTime.Now;
                        procesoSancionInstructorFiscalia.EstadoRegistroId = false;
                        procesoSancionInstructorFiscalia.UsuarioId = usuarioId;
                        ctx.Entry(procesoSancionInstructorFiscalia).State = EntityState.Modified;
                        ctx.SaveChanges();
                    }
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