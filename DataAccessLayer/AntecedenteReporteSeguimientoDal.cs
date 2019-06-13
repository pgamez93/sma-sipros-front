using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using System.Data.Entity;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla AntecedenteReporteSeguimiento.
    /// </summary>
    public class AntecedenteReporteSeguimientoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro activo en la tabla Antecedente ReporteSeguimiento.
        /// </summary>
        /// <param name="id">Identificador de la medida provisional.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.AntecedenteReporteSeguimiento.Any(m => m.ReporteSeguimientoId == id && m.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla AntecedenteReporteSeguimiento.
        /// </summary>
        /// <param name="id">Identificador de la medida provisional.</param>
        /// <returns></returns>
        public AntecedenteReporteSeguimientoDto GetByReporteSeguimientoId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.AntecedenteReporteSeguimiento.SingleOrDefault(m => m.ReporteSeguimientoId == id && m.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla AntecedenteReporteSeguimiento.
        /// </summary>
        /// <param name="antecedenteReporteSeguimientoDto">Objeto AntecedenteReporteSeguimientoDto.</param>
        /// <returns></returns>
        public AntecedenteReporteSeguimientoDto Update(AntecedenteReporteSeguimientoDto antecedenteReporteSeguimientoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(antecedenteReporteSeguimientoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return antecedenteReporteSeguimientoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que desactiva un registro asociada a una medida provisional determinada.
        /// </summary>
        /// <param name="ReporteSeguimientoId">Identificador de la medida provisional.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int ReporteSeguimientoId, int usuarioId)
        {
            try
            {
                if (Exists(ReporteSeguimientoId)) // Si existe el registro.
                {
                    var antecedenteReporteSeguimiento = GetByReporteSeguimientoId(ReporteSeguimientoId); // Se obtiene un registro de la tabla AntecedenteReporteSeguimiento.
                    antecedenteReporteSeguimiento.EstadoRegistroId = false; // Se inhabilita el registro.
                    antecedenteReporteSeguimiento.FechaRegistro = DateTime.Now; // Se registra la fecha y hora actual del sistema.
                    antecedenteReporteSeguimiento.UsuarioId = usuarioId; // Se actualiza el identificador del usuario que realizó la acción.
                    Update(antecedenteReporteSeguimiento); // Se actualiza un registro de la tabla AntecedenteReporteSeguimiento.
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retorna una o más  reporte de seguimiento coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <returns></returns>
        public IList<SPS_AntecedenteReporteSeguimiento_ResultDto> ListarReporteSeguimientoDisponible(string textoBuscador)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_AntecedenteReporteSeguimiento(textoBuscador).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        ///// <summary>
        ///// Función que se encarga de retorna una o más  reporte de seguimiento asociadas a una unidad fiscalizable determinada.
        ///// </summary>
        ///// <param name="id">Identificador de una unidad fiscalizable.</param>
        ///// <returns></returns>
        //public IList<SPS_AntecedenteReporteSeguimientoByUnidadFiscalizableId_ResultDto> ListarReporteSeguimientoByUnidadFiscalizableId(int id)
        //{
        //    try
        //    {
        //        using (var ctx = new SiprosEntities())
        //        {
        //            return ctx.SPS_AntecedenteReporteSeguimientoByUnidadFiscalizableId(id).ToList().ToDTOs();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
        //        throw;
        //    }
        //}
        #endregion
    }
}