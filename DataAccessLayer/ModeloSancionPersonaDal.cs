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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionPersona.
    /// </summary>
    public class ModeloSancionPersonaDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionPersona.
        /// </summary>
        /// <param name="modeloSancionId">Identificador de la tabla ModeloSancionPersona.</param>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <returns></returns>
        public ModeloSancionPersonaDto Get(int modeloSancionId, int personaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionPersona.SingleOrDefault(m => m.ModeloSancionId == modeloSancionId && m.PersonaId == personaId && m.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionPersona.
        /// </summary>
        /// <param name="modeloSancionPersonaDto">Objeto ModeloSancionPersonaDto.</param>
        /// <returns></returns>
        public ModeloSancionPersonaDto Add(ModeloSancionPersonaDto modeloSancionPersonaDto)
        {
            try
            {
                var modeloSancionPersona = modeloSancionPersonaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionPersona.Add(modeloSancionPersona);
                    ctx.SaveChanges();
                }
                return modeloSancionPersona.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionPersona.
        /// </summary>
        /// <param name="modeloSancionPersonaDto">Objeto ModeloSancionPersonaDto.</param>
        /// <returns></returns>
        public ModeloSancionPersonaDto Update(ModeloSancionPersonaDto modeloSancionPersonaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionPersonaDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionPersonaDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de las personas asociadas a un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador de la tabla ModeloSancion.</param>
        /// <returns></returns>
        public IList<ModeloSancionPersonaDto> FetchAll(int modeloSancionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionPersona.Where(m => m.ModeloSancionId == modeloSancionId && m.EstadoRegistroId).ToList().ToDTOs();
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