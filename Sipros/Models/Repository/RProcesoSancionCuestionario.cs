using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionCuestionario.
    /// </summary>
    public class RProcesoSancionCuestionario : IProcesoSancionCuestionario
    {
        #region Propiedades
        private ProcesoSancionCuestionarioDal procesoSancionCuestionarioDal = new ProcesoSancionCuestionarioDal();
        #endregion

        #region Métodos
        public ProcesoSancionCuestionarioDto Add(ProcesoSancionCuestionarioDto procesoSancionCuestionarioDto)
        {
            try
            {
                return procesoSancionCuestionarioDal.Add(procesoSancionCuestionarioDto);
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