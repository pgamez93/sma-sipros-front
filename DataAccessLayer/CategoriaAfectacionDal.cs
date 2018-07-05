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
    /// Clase que contiene las funciones de acceso a la tabla CategoriaAfectacion.
    /// </summary>
    public class CategoriaAfectacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla CategoriaAfectacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla CategoriaAfectacion.</param>
        /// <returns></returns>
        public CategoriaAfectacionDto GetById(byte id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.CategoriaAfectacion.SingleOrDefault(s => s.CategoriaAfectacionId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de las categorías de afectación.
        /// </summary>
        /// <returns></returns>
        public IList<CategoriaAfectacionDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.CategoriaAfectacion.Where(s => s.EstadoRegistroId).ToList().ToDTOs();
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