using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionUnidadFiscalizable.
    /// </summary>
    public class RProcesoSancionUnidadFiscalizable : IProcesoSancionUnidadFiscalizable
    {
        #region Propiedades
        private ProcesoSancionUnidadFiscalizableDal procesoSancionUnidadFiscalizableDal = new ProcesoSancionUnidadFiscalizableDal();
        #endregion

        #region Métodos
        public ProcesoSancionUnidadFiscalizableDto Add(ProcesoSancionUnidadFiscalizableDto procesoSancionUnidadFiscalizableDto)
        {
            try
            {
                return procesoSancionUnidadFiscalizableDal.Add(procesoSancionUnidadFiscalizableDto);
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