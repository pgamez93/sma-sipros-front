using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionAntecedente.
    /// </summary>
    public class RProcesoSancionAntecedente : IProcesoSancionAntecedente
    {
        #region Propiedades
        private ProcesoSancionAntecedenteDal procesoSancionAntecedenteDal = new ProcesoSancionAntecedenteDal();
        #endregion

        #region Métodos
        public Boolean Exists(int procesoSancionId, byte procesoSancionTipoAntecedenteId, int antecedenteId)
        {
            try
            {
                return procesoSancionAntecedenteDal.Exists(procesoSancionId, procesoSancionTipoAntecedenteId, antecedenteId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionAntecedenteDto Add(ProcesoSancionAntecedenteDto procesoSancionAntecedenteDto)
        {
            try
            {
                return procesoSancionAntecedenteDal.Add(procesoSancionAntecedenteDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Int32> ObtenerListadoAntecedenteId(int procesoSancionId, byte procesoSancionTipoAntecedenteId)
        {
            try
            {
                return procesoSancionAntecedenteDal.ObtenerListadoAntecedenteId(procesoSancionId, procesoSancionTipoAntecedenteId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}