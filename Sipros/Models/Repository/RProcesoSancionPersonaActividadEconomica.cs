using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionPersonaActividadEconomica.
    /// </summary>
    public class RProcesoSancionPersonaActividadEconomica : IProcesoSancionPersonaActividadEconomica
    {
        #region Propiedades
        private ProcesoSancionPersonaActividadEconomicaDal procesoSancionPersonaActividadEconomicaDal = new ProcesoSancionPersonaActividadEconomicaDal();
        #endregion

        #region Métodos
        public ProcesoSancionPersonaActividadEconomicaDto Get(int procesoSancionPersonaId, int actividadEconomicaSubCategoriaId)
        {
            try
            {
                return procesoSancionPersonaActividadEconomicaDal.Get(procesoSancionPersonaId, actividadEconomicaSubCategoriaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionPersonaActividadEconomicaDto Add(ProcesoSancionPersonaActividadEconomicaDto procesoSancionPersonaActividadEconomicaDto)
        {
            try
            {
                return procesoSancionPersonaActividadEconomicaDal.Add(procesoSancionPersonaActividadEconomicaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionPersonaActividadEconomicaDto Update(ProcesoSancionPersonaActividadEconomicaDto procesoSancionPersonaActividadEconomicaDto)
        {
            try
            {
                return procesoSancionPersonaActividadEconomicaDal.Update(procesoSancionPersonaActividadEconomicaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ProcesoSancionPersonaActividadEconomicaDto> FetchAll(int procesoSancionPersonaId)
        {
            try
            {
                return procesoSancionPersonaActividadEconomicaDal.FetchAll(procesoSancionPersonaId);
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