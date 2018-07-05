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
    /// Clase que contiene las funciones de acceso a la tabla RelPreInstruccionAgrupacion.
    /// </summary>
    public class RelPreInstruccionAgrupacionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public Boolean Exists(int preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RelPreInstruccionAgrupacion.Any(r => r.PreInstruccionId == preInstruccionId && r.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public RelPreInstruccionAgrupacionDto GetByPreInstruccionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return RelPreInstruccionAgrupacionAssembler.ToDTO(ctx.RelPreInstruccionAgrupacion.SingleOrDefault(r => r.PreInstruccionId == id && r.EstadoRegistroId));
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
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
        /// Función que retorna un listado de objetos activos de la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAgrupacion.</param>
        /// <returns></returns>
        public IList<RelPreInstruccionAgrupacionDto> FetchAllByPreInstruccionAgrupacionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RelPreInstruccionAgrupacion.Where(r => r.PreInstruccionAgrupacionId == id && r.EstadoRegistroId).ToList().ToDTOs();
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