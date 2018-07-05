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
    /// Clase que implementa los métodos de la interface IModeloSancionPersonaActividadEconomica.
    /// </summary>
    public class RModeloSancionPersonaActividadEconomica : IModeloSancionPersonaActividadEconomica
    {
        #region Propiedades
        private ModeloSancionPersonaActividadEconomicaDal modeloSancionPersonaActividadEconomicaDal = new ModeloSancionPersonaActividadEconomicaDal();
        #endregion

        #region Métodos
        public ModeloSancionPersonaActividadEconomicaDto Get(int modeloSancionPersonaId, int actividadEconomicaSubCategoriaId)
        {
            try
            {
                return modeloSancionPersonaActividadEconomicaDal.Get(modeloSancionPersonaId, actividadEconomicaSubCategoriaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionPersonaActividadEconomicaDto Add(ModeloSancionPersonaActividadEconomicaDto modeloSancionPersonaActividadEconomicaDto)
        {
            try
            {
                return modeloSancionPersonaActividadEconomicaDal.Add(modeloSancionPersonaActividadEconomicaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionPersonaActividadEconomicaDto Update(ModeloSancionPersonaActividadEconomicaDto modeloSancionPersonaActividadEconomicaDto)
        {
            try
            {
                return modeloSancionPersonaActividadEconomicaDal.Update(modeloSancionPersonaActividadEconomicaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ModeloSancionPersonaActividadEconomicaDto> FetchAll(int modeloSancionPersonaId)
        {
            try
            {
                return modeloSancionPersonaActividadEconomicaDal.FetchAll(modeloSancionPersonaId);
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