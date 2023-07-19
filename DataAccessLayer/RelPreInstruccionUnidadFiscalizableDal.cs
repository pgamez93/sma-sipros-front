using System;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla RelPreInstruccionUnidadFiscalizable.
    /// </summary>
    public class RelPreInstruccionUnidadFiscalizableDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla RelPreInstruccionUnidadFiscalizable.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public Boolean Exists(int preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RelPreInstruccionUnidadFiscalizable.Any(r => r.PreInstruccionId == preInstruccionId && r.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla RelPreInstruccionUnidadFiscalizable.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public IList<RelPreInstruccionUnidadFiscalizableDto> GetByPreInstruccionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return RelPreInstruccionUnidadFiscalizableAssembler.ToDTOs(ctx.RelPreInstruccionUnidadFiscalizable.Where(r => r.PreInstruccionId == id && r.EstadoRegistroId).ToList());
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla RelPreInstruccionUnidadFiscalizable.
        /// </summary>
        /// <param name="id">Listado que contiene identificadores de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public IList<RelPreInstruccionUnidadFiscalizableDto> GetByPreInstruccionId(IEnumerable<Int32> id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return RelPreInstruccionUnidadFiscalizableAssembler.ToDTOs(ctx.RelPreInstruccionUnidadFiscalizable.Where(r => id.Contains(r.PreInstruccionId) && r.EstadoRegistroId).ToList());
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<RelPreInstruccionUnidadFiscalizableDto> GetRelPreInstruccionUFbyAntecedenteId(int antecedenteId)
        {
            using (var ctx = new SiprosEntities())
            {
                return RelPreInstruccionUnidadFiscalizableAssembler.ToDTOs((from rel in ctx.RelPreInstruccionUnidadFiscalizable
                                                                            join pi in ctx.PreInstruccion on rel.PreInstruccionId equals pi.PreInstruccionId
                                                                            join pa in ctx.PreInstruccionAntecedente on pi.PreInstruccionId equals pa.PreInstruccionId
                                                                            where rel.EstadoRegistroId
                                                                                && pi.EstadoRegistroId
                                                                                && pa.EstadoRegistroId
                                                                                && pa.AntecedenteId == antecedenteId
                                                                            select rel).ToList());
            }
        }

        /*/// <summary>
        /// Función que permite agregar un registro en la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="relPreInstruccionAgrupacionDto">Objeto RelPreInstruccionAgrupacionDto.</param>
        /// <returns></returns>
        public RelPreInstruccionAgrupacionDto Add(RelPreInstruccionAgrupacionDto relPreInstruccionAgrupacionDto)
        {
            try
            {
                var relPreInstruccionAgrupacion = RelPreInstruccionAgrupacionAssembler.ToEntity(relPreInstruccionAgrupacionDto);
                using (var ctx = new SiprosEntities())
                {
                    ctx.RelPreInstruccionAgrupacion.Add(relPreInstruccionAgrupacion);
                    ctx.SaveChanges();
                }
                return RelPreInstruccionAgrupacionAssembler.ToDTO(relPreInstruccionAgrupacion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="relPreInstruccionAgrupacionDto">Objeto RelPreInstruccionAgrupacionDto.</param>
        /// <returns></returns>
        public RelPreInstruccionAgrupacionDto Update(RelPreInstruccionAgrupacionDto relPreInstruccionAgrupacionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(RelPreInstruccionAgrupacionAssembler.ToEntity(relPreInstruccionAgrupacionDto)).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return relPreInstruccionAgrupacionDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que elimina un registro de la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        public void DeleteByPreInstruccionId(int id)
        {
            try
            {
                var relPreInstruccionAgrupacionDto = GetByPreInstruccionId(id); // Se obtiene un registro de la tabla RelPreInstruccionAgrupacion.
                relPreInstruccionAgrupacionDto.EstadoRegistroId = false; // Se desactiva el registro de la tabla RelPreInstruccionAgrupacion.
                Update(relPreInstruccionAgrupacionDto); // Se actualiza un registro de la tabla RelPreInstruccionAgrupacion.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }*/
        #endregion
    }
}