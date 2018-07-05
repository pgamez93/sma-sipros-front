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
    /// Clase que implementa los métodos de la interface IModeloSancionPersona.
    /// </summary>
    public class RModeloSancionPersona : IModeloSancionPersona
    {
        #region Propiedades
        private ModeloSancionPersonaDal modeloSancionPersonaDal = new ModeloSancionPersonaDal();
        #endregion

        #region Métodos
        public ModeloSancionPersonaDto Get(int modeloSancionId, int personaId)
        {
            try
            {
                return modeloSancionPersonaDal.Get(modeloSancionId, personaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }

        }

        public ModeloSancionPersonaDto Add(ModeloSancionPersonaDto modeloSancionPersonaDto)
        {
            try
            {
                return modeloSancionPersonaDal.Add(modeloSancionPersonaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionPersonaDto Update(ModeloSancionPersonaDto modeloSancionPersonaDto)
        {
            try
            {
                return modeloSancionPersonaDal.Update(modeloSancionPersonaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ModeloSancionPersonaDto> FetchAll(int modeloSancionId)
        {
            try
            {
                return modeloSancionPersonaDal.FetchAll(modeloSancionId);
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