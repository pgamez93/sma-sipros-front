using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionDevolucion.
    /// </summary>
    public class RPreInstruccionDevolucion : IPreInstruccionDevolucion
    {
        #region Propiedades
        private PreInstruccionDevolucionDal preInstruccionDevolucionDal = new PreInstruccionDevolucionDal();
        #endregion

        #region Métodos
        public PreInstruccionDevolucionDto GetByPreInstruccionAccionId(int id)
        {
            try
            {
                return preInstruccionDevolucionDal.GetByPreInstruccionAccionId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionDevolucionDto Add(PreInstruccionDevolucionDto preInstruccionDevolucionDto)
        {
            try
            {
                return preInstruccionDevolucionDal.Add(preInstruccionDevolucionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<DevolucionDefinitiva> FetchAll(int preInstruccionId)
        {
            try
            {
                return preInstruccionDevolucionDal.FetchAll(preInstruccionId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}