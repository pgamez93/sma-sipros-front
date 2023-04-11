using System;
using DataAccessLayer;
using Sipros.Models.Enum;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IModeloSancion.
    /// </summary>
    public class RModeloSancion : IModeloSancion
    {
        #region Propiedades
        private ModeloSancionDal modeloSancionDal = new ModeloSancionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int procesoSancionId, int procesoSancionVersionId)
        {
            return modeloSancionDal.Exists(procesoSancionId, procesoSancionVersionId);
        }

        public Boolean AvailableForEditing(int procesoSancionId, int procesoSancionVersionId)
        {
            return modeloSancionDal.AvailableForEditing(procesoSancionId, procesoSancionVersionId, (byte)EnumModeloSancionEstado.Edición);
        }

        public ModeloSancionDto Get(int procesoSancionId, int procesoSancionVersionId)
        {
            return modeloSancionDal.Get(procesoSancionId, procesoSancionVersionId);
        }

        public ModeloSancionDto GetAvailableForEditing(int procesoSancionId, int procesoSancionVersionId)
        {
            return modeloSancionDal.GetAvailableForEditing(procesoSancionId, procesoSancionVersionId, (byte)EnumModeloSancionEstado.Edición);
        }
        #endregion
    }
}