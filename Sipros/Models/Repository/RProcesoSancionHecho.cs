using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionHecho.
    /// </summary>
    public class RProcesoSancionHecho : IProcesoSancionHecho
    {
        #region Propiedades
        private ProcesoSancionHechoDal procesoSancionHechoDal = new ProcesoSancionHechoDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return procesoSancionHechoDal.Exists(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionHechoDto GetById(int id)
        {
            try
            {
                return procesoSancionHechoDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionHechoDto Add(ProcesoSancionHechoDto procesoSancionHechoDto)
        {
            try
            {
                return procesoSancionHechoDal.Add(procesoSancionHechoDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionHechoDto Update(ProcesoSancionHechoDto procesoSancionHechoDto)
        {
            try
            {
                return procesoSancionHechoDal.Update(procesoSancionHechoDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<ProcesoSancionHechoDto> FetchAll(int procesoSancionId)
        {
            try
            {
                return procesoSancionHechoDal.FetchAll(procesoSancionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Delete(int procesoSancionId, int usuarioId)
        {
            try
            {
                procesoSancionHechoDal.Delete(procesoSancionId, usuarioId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Delete(int procesoSancionId, IEnumerable<int> procesoSancionHechoId, int usuarioId)
        {
            try
            {
                procesoSancionHechoDal.Delete(procesoSancionId, procesoSancionHechoId, usuarioId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}