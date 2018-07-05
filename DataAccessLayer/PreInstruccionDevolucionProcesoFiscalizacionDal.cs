using System;
using System.Collections.Generic;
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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionDevolucionProcesoFiscalizacion.
    /// </summary>
    public class PreInstruccionDevolucionProcesoFiscalizacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        public PreInstruccionDevolucionProcesoFiscalizacionDto Get(int preInstruccionDevolucionId, int procesoFiscalizacionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionDevolucionProcesoFiscalizacion.SingleOrDefault(p => p.PreInstruccionDevolucionId == preInstruccionDevolucionId && p.ProcesoFiscalizacionId == procesoFiscalizacionId && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionProcesoFiscalizacionDto">Objeto PreInstruccionDevolucionProcesoFiscalizacion.</param>
        /// <returns></returns>
        public PreInstruccionDevolucionProcesoFiscalizacionDto Add(PreInstruccionDevolucionProcesoFiscalizacionDto preInstruccionDevolucionProcesoFiscalizacionDto)
        {
            try
            {
                var preInstruccionDevolucionProcesoFiscalizacion = preInstruccionDevolucionProcesoFiscalizacionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionDevolucionProcesoFiscalizacion.Add(preInstruccionDevolucionProcesoFiscalizacion);
                    ctx.SaveChanges();
                }
                return preInstruccionDevolucionProcesoFiscalizacion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionProcesoFiscalizacionDto">Objeto PreInstruccionDevolucionProcesoFiscalizacionDto.</param>
        /// <returns></returns>
        public PreInstruccionDevolucionProcesoFiscalizacionDto Update(PreInstruccionDevolucionProcesoFiscalizacionDto preInstruccionDevolucionProcesoFiscalizacionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionDevolucionProcesoFiscalizacionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionDevolucionProcesoFiscalizacionDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de registros de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <returns></returns>
        public IList<PreInstruccionDevolucionProcesoFiscalizacionDto> FetchAll(int preInstruccionDevolucionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionDevolucionProcesoFiscalizacion.Where(p => p.PreInstruccionDevolucionId == preInstruccionDevolucionId && p.EstadoRegistroId).ToList().ToDTOs();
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