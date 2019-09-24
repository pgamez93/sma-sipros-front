using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IAntecedente.
    /// </summary>
    public class RAntecedente : IAntecedente
    {
        #region Propiedades
        private AntecedenteDal antecedenteDal = new AntecedenteDal();
        #endregion

        #region Métodos
        public IList<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto> GetAntecedenteByUnidadFiscalizableId(int id)
        {
            try
            {
                return antecedenteDal.GetAntecedenteByUnidadFiscalizableId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Antecedente GetReporteSeguimientoById(int id)
        {
            try
            {
                return antecedenteDal.GetReporteSeguimientoById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}