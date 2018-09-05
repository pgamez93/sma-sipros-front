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
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionInstructor.
    /// </summary>
    public class PreInstruccionInstructorDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionInstructor.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionInstructor.</param>
        /// <returns></returns>
        public PreInstruccionInstructorDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionInstructor.SingleOrDefault(p => p.PreInstruccionInstructorId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionInstructor.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public PreInstruccionInstructorDto GetByPreInstruccionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionInstructor.SingleOrDefault(p => p.PreInstruccionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionInstructor.
        /// </summary>
        /// <param name="preInstruccionInstructorDto">Objeto PreInstruccionInstructorDto.</param>
        /// <returns></returns>
        public PreInstruccionInstructorDto Add(PreInstruccionInstructorDto preInstruccionInstructorDto)
        {
            try
            {
                var preInstruccionInstructor = preInstruccionInstructorDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionInstructor.Add(preInstruccionInstructor);
                    ctx.SaveChanges();
                }
                return preInstruccionInstructor.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionInstructor.
        /// </summary>
        /// <param name="preInstruccionInstructorDto">Objeto PreInstruccionInstructorDto.</param>
        /// <returns></returns>
        public PreInstruccionInstructorDto Update(PreInstruccionInstructorDto preInstruccionInstructorDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionInstructorDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionInstructorDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si el usuario está asignado como instructor o técnico de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        public Boolean ValidarEncargadoPreInstruccion(int preInstruccionId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.PreInstruccionInstructor.Any(p => p.PreInstruccionId == preInstruccionId && p.EstadoRegistroId && (p.InstructorId == usuarioId || p.InstructorSuplenteId == usuarioId || p.TecnicoId == usuarioId));
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado histórico la asignación de encargados de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        public IList<SPS_PreInstruccionHistorialInstructor_ResultDto> ObtenerListadoHistoricoEncargados(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_PreInstruccionHistorialInstructor(id).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna información básica de instructores asociados a un listado de pre-instrucciones.
        /// </summary>
        /// <param name="preInstruccionId">Identificadores de pre-instrucción.</param>
        /// <returns></returns>
        public IList<SPS_InformacionInstructorByPreInstruccionId_ResultDto> ObtenerInformacionInstructor(string preInstruccionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_InformacionInstructorByPreInstruccionId(preInstruccionId).ToList().ToDTOs();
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