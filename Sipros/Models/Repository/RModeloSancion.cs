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
            try
            {
                return modeloSancionDal.Exists(procesoSancionId, procesoSancionVersionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ModeloSancionDto Get(int procesoSancionId, int procesoSancionVersionId)
        {
            try
            {
                return modeloSancionDal.Get(procesoSancionId, procesoSancionVersionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ModeloSancionDto Add(ModeloSancionDto modeloSancionDto)
        {
            try
            {
                return modeloSancionDal.Add(modeloSancionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ModeloSancionDto Update(ModeloSancionDto modeloSancionDto)
        {
            try
            {
                return modeloSancionDal.Update(modeloSancionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DataTransferObject.Model.ModeloSancion Resumen(int procesoSancionId)
        {
            try
            {
                return modeloSancionDal.Resumen(procesoSancionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DataTransferObject.Model.ModeloSancion ResumenCompleto(int procesoSancionId, int procesoSancionVersionId)
        {
            try
            {
                return modeloSancionDal.ResumenCompleto(procesoSancionId, procesoSancionVersionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DesactivarModeloSancion(int procesoSancionId, int procesoSancionVersionId, int usuarioId)
        {
            try
            {
                modeloSancionDal.DesactivarModeloSancion(procesoSancionId, procesoSancionVersionId, usuarioId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}