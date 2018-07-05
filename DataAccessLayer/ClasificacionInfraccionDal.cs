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
    /// Clase que contiene las funciones de acceso a la tabla ClasificacionInfraccion.
    /// </summary>
    public class ClasificacionInfraccionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ClasificacionInfraccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ClasificacionInfraccion.</param>
        /// <returns></returns>
        public ClasificacionInfraccionDto GetById(byte id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ClasificacionInfraccion.SingleOrDefault(i => i.ClasificacionInfraccionId == id && i.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de las clasificaciones de las infracciones.
        /// </summary>
        /// <returns></returns>
        public IList<ClasificacionInfraccionDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ClasificacionInfraccion.Where(c => c.EstadoRegistroId).ToList().ToDTOs();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de las clasificaciones de las infracciones de una categoría determinada.
        /// </summary>
        /// <returns></returns>
        public IList<ClasificacionInfraccionDto> FetchAllByCategoriaClasificacionInfraccionId(byte id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ClasificacionInfraccion.Where(c => c.CategoriaClasificacionInfraccionId == id && c.EstadoRegistroId).ToList().ToDTOs();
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