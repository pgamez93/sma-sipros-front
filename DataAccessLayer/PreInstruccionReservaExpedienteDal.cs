using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using System.Data.Entity;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionReservaExpediente.
    /// </summary>
    public class PreInstruccionReservaExpedienteDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public Boolean ExistsByPreInstruccionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionReservaExpediente.Any(p => p.PreInstruccionId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public PreInstruccionReservaExpedienteDto GetByPreInstruccionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionReservaExpediente.SingleOrDefault(p => p.PreInstruccionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="preInstruccionReservaExpedienteDto">Objeto PreInstruccionReservaExpedienteDto.</param>
        /// <returns></returns>
        public PreInstruccionReservaExpedienteDto Add(PreInstruccionReservaExpedienteDto preInstruccionReservaExpedienteDto)
        {
            try
            {
                var preInstruccionReservaExpediente = preInstruccionReservaExpedienteDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionReservaExpediente.Add(preInstruccionReservaExpediente);
                    ctx.SaveChanges();
                }
                return preInstruccionReservaExpediente.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="preInstruccionReservaExpedienteDto">Objeto PreInstruccionReservaExpedienteDto.</param>
        /// <returns></returns>
        public PreInstruccionReservaExpedienteDto Update(PreInstruccionReservaExpedienteDto preInstruccionReservaExpedienteDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionReservaExpedienteDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionReservaExpedienteDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retorna el próximo número disponible de un expediente de sancionatorio.
        /// </summary>
        /// <param name="tipoSancionId">Identificador del tipo de sancionatorio.</param>
        /// <param name="añoSancionatorio">Año del tipo de sancionatorio.</param>
        /// <returns></returns>
        public Int32 ObtenerProximoExpedienteDisponible(string tipoSancionId, string añoSancionatorio)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.Database.SqlQuery<Int32>("EXEC [dbo].[SPS_NumeroExpediente] @p0, @p1", tipoSancionId, añoSancionatorio).SingleOrDefault();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida que exista un expediente ya reservado a una pre-instrucción.
        /// </summary>
        /// <param name="expediente">Expediente de sancionatorio.</param>
        /// <returns></returns>
        public Boolean ExisteReservaExpediente(string expediente)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionReservaExpediente.Any(p => p.Expediente == expediente && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de la reserva de expedientes de sancionatorios realizados.
        /// </summary>
        /// <returns></returns>
        public IList<VWS_ListadoReservaExpedienteDto> ListadoReservaExpediente()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.VWS_ListadoReservaExpediente.OrderByDescending(v => v.FechaRegistro).ToList().ToDTOs();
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