using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionBitacora.
    /// </summary>
    public class RProcesoSancionBitacora : IProcesoSancionBitacora
    {
        #region Propiedades
        private ProcesoSancionBitacoraDal procesoSancionBitacoraDal = new ProcesoSancionBitacoraDal();
        #endregion

        #region Métodos
        public ProcesoSancionBitacoraDto Add(ProcesoSancionBitacoraDto procesoSancionBitacoraDto)
        {
            try
            {
                return procesoSancionBitacoraDal.Add(procesoSancionBitacoraDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<ProcesoSancionBitacoraDto> FetchAllByHito(int id)
        {
            try
            {
                return procesoSancionBitacoraDal.FetchAllByHito(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionBitacoraDto Get(int procesoSancionId, string titulo)
        {
            try
            {
                return procesoSancionBitacoraDal.Get(procesoSancionId,titulo);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Update(ProcesoSancionBitacoraDto procesoSancionBitacoraDto)
        {
            try
            {
                procesoSancionBitacoraDal.Update(procesoSancionBitacoraDto);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}