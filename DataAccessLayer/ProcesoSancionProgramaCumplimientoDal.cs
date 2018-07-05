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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionProgramaCumplimiento.
    /// </summary>
    public class ProcesoSancionProgramaCumplimientoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public Boolean ExistsByProcesoSancionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionProgramaCumplimiento.Any(p => p.ProcesoSancionId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        ///// <summary>
        ///// Función que retorna un registro de la tabla ProcesoSancionProgramaCumplimiento.
        ///// </summary>
        ///// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        ///// <returns></returns>
        public ProcesoSancionProgramaCumplimientoDto GetByProcesoSancionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionProgramaCumplimiento.SingleOrDefault(p => p.ProcesoSancionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionProgramaCumplimientoDto">Objeto ProcesoSancionProgramaCumplimientoDto.</param>
        /// <returns></returns>
        public ProcesoSancionProgramaCumplimientoDto Add(ProcesoSancionProgramaCumplimientoDto procesoSancionProgramaCumplimientoDto)
        {
            try
            {
                var procesoSancionProgramaCumplimiento = procesoSancionProgramaCumplimientoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionProgramaCumplimiento.Add(procesoSancionProgramaCumplimiento);
                    ctx.SaveChanges();
                }
                return procesoSancionProgramaCumplimiento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionProgramaCumplimientoDto">Objeto ProcesoSancionProgramaCumplimientoDto.</param>
        /// <returns></returns>
        public ProcesoSancionProgramaCumplimientoDto Update(ProcesoSancionProgramaCumplimientoDto procesoSancionProgramaCumplimientoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionProgramaCumplimientoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionProgramaCumplimientoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite obtener un proceso de fiscalización de tipo programa de cumplimiento.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        public SPS_ProgramaCumplimientoByProcesoFiscalizacionId_ResultDto GetProgramaCumplimientoByProcesoFiscalizacionId(int procesoFiscalizacionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_ProgramaCumplimientoByProcesoFiscalizacionId(procesoFiscalizacionId).SingleOrDefault().ToDTO();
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