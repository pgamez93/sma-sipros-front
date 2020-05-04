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
            return preInstruccionDevolucionDal.GetByPreInstruccionAccionId(id);
        }

        public PreInstruccionDevolucionDto Add(PreInstruccionDevolucionDto preInstruccionDevolucionDto)
        {
            return preInstruccionDevolucionDal.Add(preInstruccionDevolucionDto);
        }

        public IList<DevolucionDefinitiva> FetchAll(int preInstruccionId, byte preInstruccionTipoAccionId)
        {
            return preInstruccionDevolucionDal.FetchAll(preInstruccionId, preInstruccionTipoAccionId);
        }
        #endregion
    }
}