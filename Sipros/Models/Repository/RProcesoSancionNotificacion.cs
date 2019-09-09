using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionNotificacion.
    /// </summary>
    public class RProcesoSancionNotificacion : IProcesoSancionNotificacion
    {
        #region Propiedades
        private ProcesoSancionNotificacionDal procesoSancionNotificacionDal = new ProcesoSancionNotificacionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int procesoSancionId, int procesoSancionEstadoId)
        {
            try
            {
                return procesoSancionNotificacionDal.Exists(procesoSancionId, procesoSancionEstadoId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionNotificacionDto Get(int procesoSancionId, int procesoSancionEstadoId)
        {
            try
            {
                return procesoSancionNotificacionDal.Get(procesoSancionId, procesoSancionEstadoId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionNotificacionDto Add(ProcesoSancionNotificacionDto procesoSancionNotificacionDto)
        {
            try
            {
                return procesoSancionNotificacionDal.Add(procesoSancionNotificacionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionNotificacionDto Update(ProcesoSancionNotificacionDto procesoSancionNotificacionDto)
        {
            try
            {
                return procesoSancionNotificacionDal.Update(procesoSancionNotificacionDto);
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
                procesoSancionNotificacionDal.Delete(procesoSancionId, usuarioId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}