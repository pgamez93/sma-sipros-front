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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionTipoIncumplimientoPdc.
    /// </summary>
    public class ModeloSancionTipoIncumplimientoPdcDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionTipoIncumplimientoPdc.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionTipoIncumplimientoPdc.</param>
        /// <returns></returns>
        public ModeloSancionTipoIncumplimientoPdcDto GetById(byte id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionTipoIncumplimientoPdc.SingleOrDefault(p => p.ModeloSancionTipoIncumplimientoPdcId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los tipos de incumplimiento de programa de cumplimiento del modelo sancionatorio.
        /// </summary>
        /// <returns></returns>
        public IList<ModeloSancionTipoIncumplimientoPdcDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionTipoIncumplimientoPdc.Where(m => m.EstadoRegistro).ToList().ToDTOs();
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