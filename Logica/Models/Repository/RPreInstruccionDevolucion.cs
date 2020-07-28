using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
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
        public PreInstruccionDevolucionDto GetById(int id)
        {
            try
            {
                return preInstruccionDevolucionDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Int32 GetPreInstruccionIdByPreInstruccionDevolucionId(int preInstruccionDevolucionId)
        {
            try
            {
                return preInstruccionDevolucionDal.GetPreInstruccionIdByPreInstruccionDevolucionId(preInstruccionDevolucionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Int32 ObtenerTipoDevolucionMotivoId(int preInstruccionDevolucionId)
        {
            var preInstruccionDevolucionMotivoDal = new PreInstruccionDevolucionMotivoDal();
            return preInstruccionDevolucionMotivoDal.ObtenerTipoDevolucionMotivoId(preInstruccionDevolucionId);
        }
        #endregion
    }
}