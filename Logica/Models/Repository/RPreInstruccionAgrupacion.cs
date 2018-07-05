using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Logica.Models.IRepository;
using System.Collections.Generic;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionAgrupacion.
    /// </summary>
    public class RPreInstruccionAgrupacion : IPreInstruccionAgrupacion
    {
        #region Propiedades
        private PreInstruccionAgrupacionDal preInstruccionAgrupacionDal = new PreInstruccionAgrupacionDal();
        #endregion

        #region Métodos
        public Boolean ExistsByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionAgrupacionDal.ExistsByPreInstruccionId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionAgrupacionDto GetByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionAgrupacionDal.GetByPreInstruccionId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<PreInstruccionDto> FetchAllById(int id)
        {
            try
            {
                return preInstruccionAgrupacionDal.FetchAllById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}