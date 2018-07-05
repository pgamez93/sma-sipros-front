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
    /// Clase que contiene las funciones de acceso a la tabla RelProcesoSancionPreInstruccion.
    /// </summary>
    public class RelProcesoSancionPreInstruccionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla RelProcesoSancionPreInstruccion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionId, int preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RelProcesoSancionPreInstruccion.Any(r => r.ProcesoSancionId == procesoSancionId && r.PreInstruccionId == preInstruccionId && r.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un identificador de pre-instrucción asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public Int32 GetPreInstruccionId(int procesoSancionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RelProcesoSancionPreInstruccion.Where(p => p.ProcesoSancionId == procesoSancionId && p.EstadoRegistroId).Select(r => r.PreInstruccionId).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla RelProcesoSancionPreInstruccion.
        /// </summary>
        /// <param name="relProcesoSancionPreInstruccionDto">Objeto RelProcesoSancionPreInstruccionDto.</param>
        /// <returns></returns>
        public RelProcesoSancionPreInstruccionDto Add(RelProcesoSancionPreInstruccionDto relProcesoSancionPreInstruccionDto)
        {
            try
            {
                var relProcesoSancionPreInstruccion = relProcesoSancionPreInstruccionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.RelProcesoSancionPreInstruccion.Add(relProcesoSancionPreInstruccion);
                    ctx.SaveChanges();
                }
                return relProcesoSancionPreInstruccion.ToDTO();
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