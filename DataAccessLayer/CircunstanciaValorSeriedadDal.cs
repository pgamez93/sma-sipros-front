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
    /// Clase que contiene las funciones de acceso a la tabla CircunstanciaValorSeriedad.
    /// </summary>
    public class CircunstanciaValorSeriedadDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla CircunstanciaValorSeriedad.
        /// </summary>
        /// <param name="id">Identificador de la tabla CircunstanciaValorSeriedad.</param>
        /// <returns></returns>
        public CircunstanciaValorSeriedadDto GetById(byte id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.CircunstanciaValorSeriedad.SingleOrDefault(i => i.CircunstanciaValorSeriedadId == id && i.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de las circunstancias que configuran el valor de seriedad.
        /// </summary>
        /// <returns></returns>
        public IList<CircunstanciaValorSeriedadDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.CircunstanciaValorSeriedad.Where(c => c.EstadoRegistroId).ToList().ToDTOs();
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