using System;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionHechoMulta.
    /// </summary>
    public class ProcesoSancionHechoMultaDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHechoMulta.
        /// </summary>
        /// <param name="procesoSancionHechoMultaDto">Objeto ProcesoSancionHechoMultaDto.</param>
        /// <returns></returns>
        public ProcesoSancionHechoMultaDto Add(ProcesoSancionHechoMultaDto procesoSancionHechoMultaDto)
        {
            try
            {
                var procesoSancionHechoMulta = procesoSancionHechoMultaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionHechoMulta.Add(procesoSancionHechoMulta);
                    ctx.SaveChanges();
                }
                return procesoSancionHechoMulta.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionHechoMulta.
        /// </summary>
        /// <param name="procesoSancionHechoMultaDto">Objeto ProcesoSancionHechoMultaDto.</param>
        /// <returns></returns>
        public ProcesoSancionHechoMultaDto Update(ProcesoSancionHechoMultaDto procesoSancionHechoMultaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionHechoMultaDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionHechoMultaDto;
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