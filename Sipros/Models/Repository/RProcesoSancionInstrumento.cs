using System;
using DataAccessLayer;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionInstrumento.
    /// </summary>
    public class RProcesoSancionInstrumento : IProcesoSancionInstrumento
    {
        #region Propiedades
        private ProcesoSancionInstrumentoDal procesoSancionInstrumentoDal = new ProcesoSancionInstrumentoDal();
        #endregion

        #region Métodos
        public void Save(int procesoSancionId, int instrumentoSmaId, int usuarioId)
        {
            try
            {
                procesoSancionInstrumentoDal.Save(procesoSancionId, instrumentoSmaId, usuarioId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Delete(int procesoSancionId, IEnumerable<int> instrumentoSmaId, int usuarioId)
        {
            try
            {
                procesoSancionInstrumentoDal.Delete(procesoSancionId, instrumentoSmaId, usuarioId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}