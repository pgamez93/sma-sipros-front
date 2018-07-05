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
    /// Clase que contiene las funciones de acceso a la tabla RelPreInstruccionPersona.
    /// </summary>
    public class RelPreInstruccionPersonaDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla RelPreInstruccionPersona.
        /// </summary>
        /// <param name="preInstruccionid">Identificador de la tabla PreInstruccion.</param>
        /// <param name="personaId">Identificador de la tabla Persona.</param>
        /// <returns></returns>
        public Boolean Exists(int preInstruccionid, int personaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.RelPreInstruccionPersona.Any(r => r.PreInstruccionId == preInstruccionid && r.PersonaId == personaId && r.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla RelPreInstruccionPersona.
        /// </summary>
        /// <param name="relPreInstruccionPersonaDto">Objeto RelPreInstruccionPersonaDto.</param>
        /// <returns></returns>
        public RelPreInstruccionPersonaDto Add(RelPreInstruccionPersonaDto relPreInstruccionPersonaDto)
        {
            try
            {
                var relPreInstruccionPersona = RelPreInstruccionPersonaAssembler.ToEntity(relPreInstruccionPersonaDto);
                using (var ctx = new SiprosEntities())
                {
                    ctx.RelPreInstruccionPersona.Add(relPreInstruccionPersona);
                    ctx.SaveChanges();
                }
                return RelPreInstruccionPersonaAssembler.ToDTO(relPreInstruccionPersona);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla RelPreInstruccionPersona.
        /// </summary>
        /// <param name="relPreInstruccionPersonaDto">Objeto RelPreInstruccionPersonaDto.</param>
        /// <returns></returns>
        public RelPreInstruccionPersonaDto Update(RelPreInstruccionPersonaDto relPreInstruccionPersonaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(relPreInstruccionPersonaDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return relPreInstruccionPersonaDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla RelPreInstruccionPersona.
        /// </summary>
        /// <param name="preInstruccionid">Identificador de la pre-instrucción.</param>
        /// <param name="personaId">Listado de personas que no se eliminaran.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int preInstruccionid, IEnumerable<int> personaId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.RelPreInstruccionPersona.Where(r => r.PreInstruccionId == preInstruccionid && !personaId.Contains(r.PersonaId) && r.EstadoRegistroId).ToList();
                    if (listado.Count > 0) // Existen registros.
                    {
                        foreach (var item in listado) // Se recorre el listado.
                        {
                            item.EstadoRegistroId = false;
                            item.UsuarioId = usuarioId;
                            ctx.Entry(item).State = EntityState.Modified;
                            ctx.SaveChanges();
                        }
                    }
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