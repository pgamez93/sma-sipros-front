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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionPersonaActividadEconomica.
    /// </summary>
    public class ModeloSancionPersonaActividadEconomicaDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla a ModeloSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="modeloSancionPersonaId">Identificador de la tabla ModeloSancionPersona.</param>
        /// <param name="actividadEconomicaSubCategoriaId">Identificador de la subcategoría de la actividad económica.</param>
        /// <returns></returns>
        public ModeloSancionPersonaActividadEconomicaDto Get(int modeloSancionPersonaId, int actividadEconomicaSubCategoriaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionPersonaActividadEconomica.SingleOrDefault(p => p.ModeloSancionPersonaId == modeloSancionPersonaId && p.ActividadEconomicaSubCategoriaId == actividadEconomicaSubCategoriaId && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="modeloSancionPersonaActividadEconomicaDto">Objeto ModeloSancionPersonaActividadEconomicaDto.</param>
        /// <returns></returns>
        public ModeloSancionPersonaActividadEconomicaDto Add(ModeloSancionPersonaActividadEconomicaDto modeloSancionPersonaActividadEconomicaDto)
        {
            try
            {
                var modeloSancionPersonaActividadEconomica = modeloSancionPersonaActividadEconomicaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionPersonaActividadEconomica.Add(modeloSancionPersonaActividadEconomica);
                    ctx.SaveChanges();
                }
                return modeloSancionPersonaActividadEconomica.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="modeloSancionPersonaActividadEconomicaDto">Objeto ModeloSancionPersonaActividadEconomicaDto.</param>
        /// <returns></returns>
        public ModeloSancionPersonaActividadEconomicaDto Update(ModeloSancionPersonaActividadEconomicaDto modeloSancionPersonaActividadEconomicaDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionPersonaActividadEconomicaDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionPersonaActividadEconomicaDto;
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
        /// <param name="modeloSancionPersonaId">Identificador de la tabla ModeloSancionPersona.</param>
        /// <returns></returns>
        public IList<ModeloSancionPersonaActividadEconomicaDto> FetchAll(int modeloSancionPersonaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionPersonaActividadEconomica.Where(p => p.ModeloSancionPersonaId == modeloSancionPersonaId && p.EstadoRegistroId).ToList().ToDTOs();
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