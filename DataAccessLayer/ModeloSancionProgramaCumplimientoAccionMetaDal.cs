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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionProgramaCumplimientoAccionMeta.
    /// </summary>
    public class ModeloSancionProgramaCumplimientoAccionMetaDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionProgramaCumplimientoAccionMeta.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoAccionMetaDto">Objeto ModeloSancionProgramaCumplimientoAccionMetaDto.</param>
        /// <returns></returns>
        public ModeloSancionProgramaCumplimientoAccionMetaDto Add(ModeloSancionProgramaCumplimientoAccionMetaDto modeloSancionProgramaCumplimientoAccionMetaDto)
        {
            try
            {
                var modeloSancionProgramaCumplimientoAccionMeta = modeloSancionProgramaCumplimientoAccionMetaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionProgramaCumplimientoAccionMeta.Add(modeloSancionProgramaCumplimientoAccionMeta);
                    ctx.SaveChanges();
                }
                return modeloSancionProgramaCumplimientoAccionMeta.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionProgramaCumplimientoAccionMeta.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoAccionMetaDto">Objeto ModeloSancionProgramaCumplimientoAccionMetaDto.</param>
        /// <returns></returns>
        public ModeloSancionProgramaCumplimientoAccionMetaDto Update(ModeloSancionProgramaCumplimientoAccionMetaDto modeloSancionProgramaCumplimientoAccionMetaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionProgramaCumplimientoAccionMetaDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionProgramaCumplimientoAccionMetaDto;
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