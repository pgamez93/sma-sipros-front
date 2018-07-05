using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IAntecedenteProcesoFiscalizacion.
    /// </summary>
    public class RAntecedenteProcesoFiscalizacion : IAntecedenteProcesoFiscalizacion
    {
        #region Propiedades
        private AntecedenteProcesoFiscalizacionDal antecedenteProcesoFiscalizacionDal = new AntecedenteProcesoFiscalizacionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.Exists(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public AntecedenteProcesoFiscalizacionDto GetById(int id)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public AntecedenteProcesoFiscalizacionDto GetByProcesoFiscalizacionId(int id)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.GetByProcesoFiscalizacionId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public AntecedenteProcesoFiscalizacionDto Add(AntecedenteProcesoFiscalizacionDto antecedenteProcesoFiscalizacionDto)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.Add(antecedenteProcesoFiscalizacionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public AntecedenteProcesoFiscalizacionDto Update(AntecedenteProcesoFiscalizacionDto antecedenteProcesoFiscalizacionDto)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.Update(antecedenteProcesoFiscalizacionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}