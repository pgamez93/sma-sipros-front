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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionInstructor.
    /// </summary>
    public class ProcesoSancionInstructorDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionInstructor.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionInstructor.</param>
        /// <returns></returns>
        public ProcesoSancionInstructorDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionInstructor.SingleOrDefault(p => p.ProcesoSancionInstructorId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionInstructor.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public ProcesoSancionInstructorDto GetByProcesoSancionId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionInstructor.SingleOrDefault(p => p.ProcesoSancionId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionInstructor.
        /// </summary>
        /// <param name="procesoSancionInstructorDto">Objeto ProcesoSancionInstructorDto.</param>
        /// <returns></returns>
        public ProcesoSancionInstructorDto Add(ProcesoSancionInstructorDto procesoSancionInstructorDto)
        {
            try
            {
                var procesoSancionInstructor = procesoSancionInstructorDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionInstructor.Add(procesoSancionInstructor);
                    ctx.SaveChanges();
                }
                return procesoSancionInstructor.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionInstructor.
        /// </summary>
        /// <param name="procesoSancionInstructorDto">Objeto ProcesoSancionInstructorDto.</param>
        /// <returns></returns>
        public ProcesoSancionInstructorDto Update(ProcesoSancionInstructorDto procesoSancionInstructorDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionInstructorDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionInstructorDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que valida si el usuario está asignado como instructor o técnico de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        public Boolean ValidarEncargadoProcesoSancion(int procesoSancionId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionInstructor.Any(p => p.ProcesoSancionId == procesoSancionId && p.EstadoRegistroId && (p.InstructorId == usuarioId || p.InstructorSuplenteId == usuarioId || p.TecnicoId == usuarioId));
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Retornan los registros de ProcesoSancionInstructor, de acuerdo a los filtros.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <param name="instructorSuplenteId"></param>
        /// <param name="tecnicoId"></param>
        /// <returns></returns>
        public IList<ProcesoSancionInstructorDto> FetchProcesoSancionInstructorByFiltros(int? instructorId=null, int? instructorSuplenteId=null, int? tecnicoId=null)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionInstructor.Where(psi => psi.EstadoRegistroId && (instructorId == null || psi.InstructorId == instructorId) && (instructorSuplenteId == null || psi.InstructorSuplenteId == instructorSuplenteId) && (tecnicoId == null || psi.TecnicoId == tecnicoId)).ToList().ToDTOs();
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