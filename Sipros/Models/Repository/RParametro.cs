using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IParametro.
    /// </summary>
    public class RParametro : IParametro
    {
        #region Propiedades
        private ParametroDal parametroDal = new ParametroDal();
        #endregion

        #region Métodos
        public ParametroDto Get(string nombreParametro)
        {
            try
            {
                return parametroDal.Get(nombreParametro);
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