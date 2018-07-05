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
    /// Clase que implementa los métodos de la interface IRelPreInstruccionPersona.
    /// </summary>
    public class RRelPreInstruccionPersona : IRelPreInstruccionPersona
    {
        #region Propiedades
        private RelPreInstruccionPersonaDal relPreInstruccionPersonaDal = new RelPreInstruccionPersonaDal();
        #endregion

        #region Métodos
        public Boolean Exists(int preInstruccionid, int personaId)
        {
            try
            {
                return relPreInstruccionPersonaDal.Exists(preInstruccionid, personaId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public RelPreInstruccionPersonaDto Add(RelPreInstruccionPersonaDto relPreInstruccionPersonaDto)
        {
            try
            {
                return relPreInstruccionPersonaDal.Add(relPreInstruccionPersonaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public RelPreInstruccionPersonaDto Update(RelPreInstruccionPersonaDto relPreInstruccionPersonaDto)
        {
            try
            {
                return relPreInstruccionPersonaDal.Update(relPreInstruccionPersonaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public void Delete(int preInstruccionid, IEnumerable<int> personaId, int usuarioId)
        {
            try
            {
                relPreInstruccionPersonaDal.Delete(preInstruccionid, personaId, usuarioId);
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