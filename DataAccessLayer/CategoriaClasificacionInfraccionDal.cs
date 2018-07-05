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
    /// Clase que contiene las funciones de acceso a la tabla CategoriaClasificacionInfraccion.
    /// </summary>
    public class CategoriaClasificacionInfraccionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla CategoriaClasificacionInfraccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla CategoriaClasificacionInfraccion.</param>
        /// <returns></returns>
        public CategoriaClasificacionInfraccionDto GetById(byte id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.CategoriaClasificacionInfraccion.SingleOrDefault(i => i.CategoriaClasificacionInfraccionId == id && i.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de las categorías de las clasificaciones de las infracciones.
        /// </summary>
        /// <returns></returns>
        public IList<CategoriaClasificacionInfraccionDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.CategoriaClasificacionInfraccion.Where(c => c.EstadoRegistroId).ToList().ToDTOs();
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