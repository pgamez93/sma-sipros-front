using System;
using DataAccessLayer;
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

        public ModeloSancionDto Get(int procesoSancionId, int procesoSancionVersionId)
        {
            return modeloSancionDal.Get(procesoSancionId, procesoSancionVersionId);
        }

        public ModeloSancionDto Update(ModeloSancionDto modeloSancionDto)
        {
            return modeloSancionDal.Update(modeloSancionDto);
        }

        public DataTransferObject.Model.ModeloSancion ResumenCompleto(int procesoSancionId, int procesoSancionVersionId)
        {
            return modeloSancionDal.ResumenCompleto(procesoSancionId, procesoSancionVersionId);
        }

        public void DesactivarModeloSancion(int procesoSancionId, int procesoSancionVersionId, int usuarioId)
        {
            modeloSancionDal.DesactivarModeloSancion(procesoSancionId, procesoSancionVersionId, usuarioId);
        }
        #endregion
    }
}