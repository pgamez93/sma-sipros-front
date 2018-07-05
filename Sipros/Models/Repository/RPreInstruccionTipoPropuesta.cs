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
    /// Clase que implementa los métodos de la interface IPreInstruccionTipoPropuesta.
    /// </summary>
    public class RPreInstruccionTipoPropuesta : IPreInstruccionTipoPropuesta
    {
        #region Propiedades
        private PreInstruccionTipoPropuestaDal preInstruccionTipoPropuestaDal = new PreInstruccionTipoPropuestaDal();
        #endregion

        #region Métodos
        public PreInstruccionTipoPropuestaDto GetById(byte id)
        {
            try
            {
                return preInstruccionTipoPropuestaDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<PreInstruccionTipoPropuestaDto> FetchAll()
        {
            try
            {
                return preInstruccionTipoPropuestaDal.FetchAll();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }
        #endregion
    }
}