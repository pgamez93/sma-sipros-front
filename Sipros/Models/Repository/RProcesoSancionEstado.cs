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
    /// Clase que implementa los métodos de la interface IProcesoSancionEstado.
    /// </summary>
    public class RProcesoSancionEstado : IProcesoSancionEstado
    {
        #region Propiedades
        private ProcesoSancionEstadoDal procesoSancionEstadoDal = new ProcesoSancionEstadoDal();
        #endregion

        #region Métodos
        public ProcesoSancionEstadoDto GetById(byte id)
        {
            try
            {
                return procesoSancionEstadoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<ProcesoSancionEstadoDto> FetchAll()
        {
            try
            {
                return procesoSancionEstadoDal.FetchAll();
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