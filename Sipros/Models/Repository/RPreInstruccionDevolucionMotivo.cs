using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    public class RPreInstruccionDevolucionMotivo : IPreInstruccionDevolucionMotivo
    {
        #region Propiedades
        private PreInstruccionDevolucionMotivoDal preInstruccionDevolucionMotivoDal = new PreInstruccionDevolucionMotivoDal();
        #endregion

        #region Métodos
        public PreInstruccionDevolucionMotivoDto Add(PreInstruccionDevolucionMotivoDto preInstruccionDevolucionMotivoDto)
        {
            return preInstruccionDevolucionMotivoDal.Add(preInstruccionDevolucionMotivoDto);
        }
        #endregion
    }
}