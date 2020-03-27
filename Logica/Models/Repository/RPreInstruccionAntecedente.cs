using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Logica.Models.IRepository;
using System.Collections.Generic;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionAntecedente.
    /// </summary>
    public class RPreInstruccionAntecedente : IPreInstruccionAntecedente
    {
        #region Propiedades
        private PreInstruccionAntecedenteDal preInstruccionAntecedenteDal = new PreInstruccionAntecedenteDal();
        #endregion

        #region Métodos
        public Boolean Exists(byte preInstruccionAntecedenteTipoId, int antecedenteId)
        {
            try
            {
                return preInstruccionAntecedenteDal.Exists(preInstruccionAntecedenteTipoId, antecedenteId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Int32> GetPreInstruccionIdByProcesoFiscalizacionId(int[] procesoFiscalizacionId)
        {
            try
            {
                return preInstruccionAntecedenteDal.GetPreInstruccionIdByProcesoFiscalizacionId(procesoFiscalizacionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Int32> ObtenerListadoAntecedenteId(int preInstruccionId, byte preInstruccionAntecedenteTipoId)
        {
            try
            {
                return preInstruccionAntecedenteDal.ObtenerListadoAntecedenteId(preInstruccionId, preInstruccionAntecedenteTipoId);            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}