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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionVersion.
    /// </summary>
    public class ProcesoSancionVersionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionVersion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public ProcesoSancionVersionDto GetByProcesoSancionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionVersion.SingleOrDefault(v => v.ProcesoSancionId == id && v.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionVersion.
        /// </summary>
        /// <param name="procesoSancionVersionDto">Objeto ProcesoSancionVersionDto.</param>
        /// <returns></returns>
        public ProcesoSancionVersionDto Add(ProcesoSancionVersionDto procesoSancionVersionDto)
        {
            try
            {
                var procesoSancionVersion = procesoSancionVersionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionVersion.Add(procesoSancionVersion);
                    ctx.SaveChanges();
                }
                return procesoSancionVersion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionVersionDto.
        /// </summary>
        /// <param name="procesoSancionVersionDto">Objeto ProcesoSancionVersionDto.</param>
        /// <returns></returns>
        public ProcesoSancionVersionDto Update(ProcesoSancionVersionDto procesoSancionVersionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionVersionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionVersionDto;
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