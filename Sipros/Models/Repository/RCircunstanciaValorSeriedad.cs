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
    /// Clase que implementa los métodos de la interface ICircunstanciaValorSeriedad.
    /// </summary>
    public class RCircunstanciaValorSeriedad : ICircunstanciaValorSeriedad
    {
        #region Propiedades
        private CircunstanciaValorSeriedadDal circunstanciaValorSeriedadDal = new CircunstanciaValorSeriedadDal();
        #endregion

        #region Métodos
        public IList<CircunstanciaValorSeriedadDto> FetchAll()
        {
            try
            {
                return circunstanciaValorSeriedadDal.FetchAll();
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