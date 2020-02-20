using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionHechoMulta.
    /// </summary>
    public class RProcesoSancionHechoMulta : IProcesoSancionHechoMulta
    {
        #region Propiedades
        private ProcesoSancionHechoMultaDal procesoSancionHechoMulta = new ProcesoSancionHechoMultaDal();
        #endregion

        #region Métodos
        public ProcesoSancionHechoMultaDto Add(ProcesoSancionHechoMultaDto procesoSancionHechoMultaDto)
        {
            try
            {
                return procesoSancionHechoMulta.Add(procesoSancionHechoMultaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionHechoMultaDto Update(ProcesoSancionHechoMultaDto procesoSancionHechoMultaDto)
        {
            try
            {
                return procesoSancionHechoMulta.Update(procesoSancionHechoMultaDto);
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