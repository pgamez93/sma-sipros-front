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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionPersona.
    /// </summary>
    public class ProcesoSancionPersonaDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionPersona.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="personaId">Identificador de la persona.</param>
        /// <returns></returns>
        public ProcesoSancionPersonaDto Get(int procesoSancionId, int personaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.ProcesoSancionPersona.SingleOrDefault(p => p.ProcesoSancionId == procesoSancionId && p.PersonaId == personaId && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionPersona.
        /// </summary>
        /// <param name="procesoSancionPersonaDto">Objeto ProcesoSancionPersonaDto.</param>
        /// <returns></returns>
        public ProcesoSancionPersonaDto Add(ProcesoSancionPersonaDto procesoSancionPersonaDto)
        {
            try
            {
                var procesoSancionPersona = procesoSancionPersonaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionPersona.Add(procesoSancionPersona);
                    ctx.SaveChanges();
                }
                return procesoSancionPersona.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionPersona.
        /// </summary>
        /// <param name="procesoSancionPersonaDto">Objeto ProcesoSancionPersonaDto.</param>
        /// <returns></returns>
        public ProcesoSancionPersonaDto Update(ProcesoSancionPersonaDto procesoSancionPersonaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionPersonaDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionPersonaDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                Debug.WriteLine(ex);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado personas asociadas a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public IList<ProcesoSancionPersonaDto> FetchAll(int procesoSancionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionPersona.Where(p => p.ProcesoSancionId == procesoSancionId && p.EstadoRegistroId).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean Delete(int procesoSancionId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.ProcesoSancionPersona.Where(r => r.ProcesoSancionId == procesoSancionId && r.EstadoRegistroId).ToList();
                    if (listado.Count > 0) // Existen registros.
                    {
                        foreach (var item in listado) // Se recorre el listado.
                        {
                            item.FechaRegistro = DateTime.Now;
                            item.EstadoRegistroId = false;
                            item.UsuarioId = usuarioId;
                            ctx.Entry(item).State = EntityState.Modified;
                            ctx.SaveChanges();
                        }
                    }
                }

                return true;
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