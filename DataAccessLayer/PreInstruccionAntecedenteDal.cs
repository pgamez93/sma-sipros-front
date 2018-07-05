using System;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionAntecedente.
    /// </summary>
    public class PreInstruccionAntecedenteDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionAntecedente.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccionAntecedente.</param>
        /// <param name="preInstruccionAntecedenteTipoId">Identificador de la tabla PreInstruccionAntecedenteTipo.</param>
        /// <param name="antecedenteId">Identificador de la tabla de origen.</param>
        /// <returns></returns>
        public Boolean Exists(int preInstruccionId, byte preInstruccionAntecedenteTipoId, int antecedenteId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.PreInstruccionAntecedente.Any(
                            p =>
                                p.PreInstruccionId == preInstruccionId &&
                                p.PreInstruccionAntecedenteTipoId == preInstruccionAntecedenteTipoId &&
                                p.AntecedenteId == antecedenteId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionAntecedente.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccionAntecedente.</param>
        /// <param name="preInstruccionAntecedenteTipoId">Identificador de la tabla PreInstruccionAntecedenteTipo.</param>
        /// <param name="antecedenteId">Identificador de la tabla de origen.</param>
        /// <returns></returns>
        public PreInstruccionAntecedenteDto Get(int preInstruccionId, byte preInstruccionAntecedenteTipoId, int antecedenteId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.PreInstruccionAntecedente.SingleOrDefault(
                            p =>
                                p.PreInstruccionId == preInstruccionId &&
                                p.PreInstruccionAntecedenteTipoId == preInstruccionAntecedenteTipoId &&
                                p.AntecedenteId == antecedenteId && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionAntecedente.
        /// </summary>
        /// <param name="preInstruccionAntecedenteDto">Objeto PreInstruccionAntecedenteDto.</param>
        /// <returns></returns>
        public PreInstruccionAntecedenteDto Add(PreInstruccionAntecedenteDto preInstruccionAntecedenteDto)
        {
            try
            {
                var preInstruccionAntecedente = preInstruccionAntecedenteDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionAntecedente.Add(preInstruccionAntecedente);
                    ctx.SaveChanges();
                }
                return preInstruccionAntecedente.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionAntecedente.
        /// </summary>
        /// <param name="preInstruccionAntecedenteDto">Objeto PreInstruccionAntecedenteDto.</param>
        /// <returns></returns>
        public PreInstruccionAntecedenteDto Update(PreInstruccionAntecedenteDto preInstruccionAntecedenteDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionAntecedenteDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionAntecedenteDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de identificadores de pre-instrucción asociados a un listado de procesos de fiscalización.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Listado de procesos de fiscalización.</param>
        /// <returns></returns>
        public IEnumerable<Int32> GetPreInstruccionIdByProcesoFiscalizacionId(int[] procesoFiscalizacionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.PreInstruccionAntecedente.Where(
                            p =>
                                procesoFiscalizacionId.Contains(p.AntecedenteId) && p.PreInstruccionAntecedenteTipoId == 2 &&
                                p.EstadoRegistroId).Select(p => p.PreInstruccionId).Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna los identificadores de un tipo de antecedente parametrizado asociado a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionAntecedenteTipoId">Identificador de la tabla PreInstruccionAntecedenteTipo.</param>
        /// <returns></returns>
        public IEnumerable<Int32> ObtenerListadoAntecedenteId(int preInstruccionId, byte preInstruccionAntecedenteTipoId)
        {
            try
            {
                PreInstruccionAgrupacionDal preInstruccionAgrupacionDal = new PreInstruccionAgrupacionDal();
                if (preInstruccionAgrupacionDal.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacionId = preInstruccionAgrupacionDal.GetByPreInstruccionId(preInstruccionId).PreInstruccionAgrupacionId; // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    using (var ctx = new SiprosEntities())
                    {
                        return (from rel in ctx.RelPreInstruccionAgrupacion
                            join pia in ctx.PreInstruccionAntecedente on rel.PreInstruccionId equals
                                pia.PreInstruccionId
                            where
                                rel.PreInstruccionAgrupacionId == preInstruccionAgrupacionId && rel.EstadoRegistroId &&
                                pia.PreInstruccionAntecedenteTipoId == preInstruccionAntecedenteTipoId &&
                                pia.EstadoRegistroId
                            select pia.AntecedenteId).ToList();
                    }
                }
                else // Caso contrario.
                {
                    using (var ctx = new SiprosEntities())
                    {
                        return
                            ctx.PreInstruccionAntecedente.Where(
                                p =>
                                    p.PreInstruccionId == preInstruccionId &&
                                    p.PreInstruccionAntecedenteTipoId == preInstruccionAntecedenteTipoId &&
                                    p.EstadoRegistroId).Select(r => r.AntecedenteId).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si un antecedente de cierto tipo se encuentra asociado a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionAntecedenteTipoId">Identificador de la tabla PreInstruccionAntecedenteTipo.</param>
        /// <param name="antecedenteId">Identificador de la tabla de origen.</param>
        /// <returns></returns>
        public Boolean Exists(byte preInstruccionAntecedenteTipoId, int antecedenteId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return (from pa in ctx.PreInstruccionAntecedente
                        join p in ctx.PreInstruccion on pa.PreInstruccionId equals p.PreInstruccionId
                        where pa.PreInstruccionAntecedenteTipoId == preInstruccionAntecedenteTipoId &&
                              pa.AntecedenteId == antecedenteId && pa.EstadoRegistroId && p.EstadoRegistroId
                        select pa.PreInstruccionAntecedenteId).Any();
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