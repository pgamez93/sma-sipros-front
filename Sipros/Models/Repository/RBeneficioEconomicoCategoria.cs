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
    /// Clase que implementa los métodos de la interface IBeneficioEconomicoCategoria.
    /// </summary>
    public class RBeneficioEconomicoCategoria : IBeneficioEconomicoCategoria
    {
        #region Propiedades
        private BeneficioEconomicoCategoriaDal beneficioEconomicoCategoriaDal = new BeneficioEconomicoCategoriaDal();
        #endregion

        #region Métodos
        public IList<BeneficioEconomicoCategoriaDto> FetchAll()
        {
            try
            {
                return beneficioEconomicoCategoriaDal.FetchAll();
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