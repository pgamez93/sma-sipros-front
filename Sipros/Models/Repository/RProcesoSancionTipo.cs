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
    /// Clase que implementa los métodos de la interface IProcesoSancionTipo.
    /// </summary>
    public class RProcesoSancionTipo : IProcesoSancionTipo
    {
        #region Propiedades
        private ProcesoSancionTipoDal procesoSancionTipoDal = new ProcesoSancionTipoDal();
        #endregion

        #region Métodos
        public ProcesoSancionTipoDto GetById(int id)
        {
            try
            {
                return procesoSancionTipoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<ProcesoSancionTipoDto> FetchAll()
        {
            try
            {
                return procesoSancionTipoDal.FetchAll();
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