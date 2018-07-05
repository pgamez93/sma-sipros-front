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
    /// Clase que implementa los métodos de la interface IPreInstruccionEstado.
    /// </summary>
    public class RPreInstruccionEstado : IPreInstruccionEstado
    {
        #region Propiedades
        private PreInstruccionEstadoDal preInstruccionEstadoDal = new PreInstruccionEstadoDal();
        #endregion

        #region Métodos
        public PreInstruccionEstadoDto GetById(int id)
        {
            try
            {
                return preInstruccionEstadoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<PreInstruccionEstadoDto> FetchAll()
        {
            try
            {
                return preInstruccionEstadoDal.FetchAll();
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