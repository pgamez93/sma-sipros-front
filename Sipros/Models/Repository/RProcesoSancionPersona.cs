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
    /// Clase que implementa los métodos de la interface IProcesoSancionPersona.
    /// </summary>
    public class RProcesoSancionPersona : IProcesoSancionPersona
    {
        #region Propiedades
        private ProcesoSancionPersonaDal procesoSancionPersonaDal = new ProcesoSancionPersonaDal();
        #endregion

        #region Métodos
        public ProcesoSancionPersonaDto Get(int procesoSancionId, int personaId)
        {
            try
            {
                return procesoSancionPersonaDal.Get(procesoSancionId, personaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }

        }

        public ProcesoSancionPersonaDto Add(ProcesoSancionPersonaDto procesoSancionPersonaDto)
        {
            try
            {
                return procesoSancionPersonaDal.Add(procesoSancionPersonaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionPersonaDto Update(ProcesoSancionPersonaDto procesoSancionPersonaDto)
        {
            try
            {
                return procesoSancionPersonaDal.Update(procesoSancionPersonaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ProcesoSancionPersonaDto> FetchAll(int procesoSancionId)
        {
            try
            {
                return procesoSancionPersonaDal.FetchAll(procesoSancionId);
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
                return procesoSancionPersonaDal.Delete(procesoSancionId, usuarioId);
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