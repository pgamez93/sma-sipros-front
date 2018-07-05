using System;
using DataAccessLayer;
using LibreriaBaseSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionHechoMateriaReceptor.
    /// </summary>
    public class RProcesoSancionHechoMateriaReceptor : IProcesoSancionHechoMateriaReceptor
    {
        #region Propiedades
        private ProcesoSancionHechoMateriaReceptorDal procesoSancionHechoMateriaReceptorDal = new ProcesoSancionHechoMateriaReceptorDal();
        #endregion

        #region Métodos
        public Boolean Exists(int procesoSancionHechoId, byte cuerpoReceptorId)
        {
            try
            {
                return procesoSancionHechoMateriaReceptorDal.Exists(procesoSancionHechoId, cuerpoReceptorId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionHechoMateriaReceptorDto Add(ProcesoSancionHechoMateriaReceptorDto procesoSancionHechoMateriaReceptorDto)
        {
            try
            {
                return procesoSancionHechoMateriaReceptorDal.Add(procesoSancionHechoMateriaReceptorDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Delete(int procesoSancionHechoId, IEnumerable<byte> cuerpoReceptorId, int usuarioId)
        {
            try
            {
                procesoSancionHechoMateriaReceptorDal.Delete(procesoSancionHechoId, cuerpoReceptorId, usuarioId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<ProcesoSancionHechoMateriaReceptorDto> FetchAll(int procesoSancionHechoId)
        {
            try
            {
                return procesoSancionHechoMateriaReceptorDal.FetchAll(procesoSancionHechoId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}