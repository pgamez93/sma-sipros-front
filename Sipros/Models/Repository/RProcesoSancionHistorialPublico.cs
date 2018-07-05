using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionHistorialPublico.
    /// </summary>
    public class RProcesoSancionHistorialPublico : IProcesoSancionHistorialPublico
    {
        #region Propiedades
        private ProcesoSancionHistorialPublicoDal procesoSancionHistorialPublicoDal = new ProcesoSancionHistorialPublicoDal();
        #endregion

        #region Métodos
        public void Add(ProcesoSancionHistorialPublicoDto procesoSancionHistorialPublicoDto)
        {
            try
            {
                procesoSancionHistorialPublicoDal.Add(procesoSancionHistorialPublicoDto);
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