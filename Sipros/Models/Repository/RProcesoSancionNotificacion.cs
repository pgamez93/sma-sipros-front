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
        public Boolean Exists(int procesoSancionFechaId)
        {
            return procesoSancionNotificacionDal.Exists(procesoSancionFechaId);
        }

        public ProcesoSancionNotificacionDto Get(int procesoSancionFechaId)
        {
            return procesoSancionNotificacionDal.Get(procesoSancionFechaId);
        }

        public ProcesoSancionNotificacionDto Add(ProcesoSancionNotificacionDto procesoSancionNotificacionDto)
        {
            return procesoSancionNotificacionDal.Add(procesoSancionNotificacionDto);
        }

        public ProcesoSancionNotificacionDto Update(ProcesoSancionNotificacionDto procesoSancionNotificacionDto)
        {
            return procesoSancionNotificacionDal.Update(procesoSancionNotificacionDto);
        }

        public void Delete(int procesoSancionId, int usuarioId)
        {
            procesoSancionNotificacionDal.Delete(procesoSancionId, usuarioId);
        }
        #endregion
    }
}