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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionProgramaCumplimiento.
    /// </summary>
    public class ModeloSancionProgramaCumplimientoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        public Boolean ExistsByModeloSancionHechoId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionProgramaCumplimiento.Any(m => m.ModeloSancionHechoId == id && m.EstadoRegistro);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        public ModeloSancionProgramaCumplimientoDto GetByModeloSancionHechoId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionProgramaCumplimiento.SingleOrDefault(m => m.ModeloSancionHechoId == id && m.EstadoRegistro).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoDto">Objeto ModeloSancionProgramaCumplimientoDto.</param>
        /// <returns></returns>
        public ModeloSancionProgramaCumplimientoDto Add(ModeloSancionProgramaCumplimientoDto modeloSancionProgramaCumplimientoDto)
        {
            try
            {
                var modeloSancionProgramaCumplimiento = modeloSancionProgramaCumplimientoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionProgramaCumplimiento.Add(modeloSancionProgramaCumplimiento);
                    ctx.SaveChanges();
                }
                return modeloSancionProgramaCumplimiento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoDto">Objeto ModeloSancionProgramaCumplimientoDto.</param>
        /// <returns></returns>
        public ModeloSancionProgramaCumplimientoDto Update(ModeloSancionProgramaCumplimientoDto modeloSancionProgramaCumplimientoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionProgramaCumplimientoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionProgramaCumplimientoDto;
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