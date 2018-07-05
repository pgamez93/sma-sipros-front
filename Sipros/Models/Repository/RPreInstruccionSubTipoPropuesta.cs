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
    /// Clase que implementa los métodos de la interface IPreInstruccionSubTipoPropuesta.
    /// </summary>
    public class RPreInstruccionSubTipoPropuesta : IPreInstruccionSubTipoPropuesta
    {
        #region Propiedades
        private PreInstruccionSubTipoPropuestaDal preInstruccionSubtipoPropuestaDal = new PreInstruccionSubTipoPropuestaDal();
        #endregion

        #region Métodos
        public Boolean ExistByPreInstruccionTipoPropuestaId(int id)
        {
            try
            {
                return preInstruccionSubtipoPropuestaDal.ExistByPreInstruccionTipoPropuestaId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionSubTipoPropuestaDto GetById(byte id)
        {
            try
            {
                return preInstruccionSubtipoPropuestaDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<PreInstruccionSubTipoPropuestaDto> FetchAll(int id)
        {
            try
            {
                return preInstruccionSubtipoPropuestaDal.FetchAll(id);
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