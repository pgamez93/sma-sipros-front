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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionPersonaActividadEconomica.
    /// </summary>
    public class ProcesoSancionPersonaActividadEconomicaDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla a ProcesoSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="procesoSancionPersonaId">Identificador de la tabla ProcesoSancionPersona.</param>
        /// <param name="actividadEconomicaSubCategoriaId">Identificador de la subcategoría de la actividad económica.</param>
        /// <returns></returns>
        public ProcesoSancionPersonaActividadEconomicaDto Get(int procesoSancionPersonaId, int actividadEconomicaSubCategoriaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionPersonaActividadEconomica.SingleOrDefault(p => p.ProcesoSancionPersonaId == procesoSancionPersonaId && p.ActividadEconomicaSubCategoriaId == actividadEconomicaSubCategoriaId && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="procesoSancionPersonaActividadEconomicaDto">Objeto ProcesoSancionPersonaActividadEconomicaDto.</param>
        /// <returns></returns>
        public ProcesoSancionPersonaActividadEconomicaDto Add(ProcesoSancionPersonaActividadEconomicaDto procesoSancionPersonaActividadEconomicaDto)
        {
            try
            {
                var procesoSancionPersonaActividadEconomica = procesoSancionPersonaActividadEconomicaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionPersonaActividadEconomica.Add(procesoSancionPersonaActividadEconomica);
                    ctx.SaveChanges();
                }
                return procesoSancionPersonaActividadEconomica.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="procesoSancionPersonaActividadEconomicaDto">Objeto ProcesoSancionPersonaActividadEconomicaDto.</param>
        /// <returns></returns>
        public ProcesoSancionPersonaActividadEconomicaDto Update(ProcesoSancionPersonaActividadEconomicaDto procesoSancionPersonaActividadEconomicaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionPersonaActividadEconomicaDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionPersonaActividadEconomicaDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de las actividades económicas asociadas a una persona de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionPersonaId">Identificador de la tabla ProcesoSancionPersona.</param>
        /// <returns></returns>
        public IList<ProcesoSancionPersonaActividadEconomicaDto> FetchAll(int procesoSancionPersonaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionPersonaActividadEconomica.Where(p => p.ProcesoSancionPersonaId == procesoSancionPersonaId && p.EstadoRegistroId).ToList().ToDTOs();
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