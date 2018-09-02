using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionPropuestaDevolucion.
    /// </summary>
    public class RPreInstruccionPropuestaDevolucion : IPreInstruccionPropuestaDevolucion
    {
        #region Propiedades
        private PreInstruccionPropuestaDevolucionDal preInstruccionPropuestaDevolucionDal = new PreInstruccionPropuestaDevolucionDal();
        #endregion

        #region Métodos
        public PreInstruccionPropuestaDevolucionDto GetByPreInstruccionPropuestaId(int id)
        {
            try
            {
                return preInstruccionPropuestaDevolucionDal.GetByPreInstruccionPropuestaId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionPropuestaDevolucionDto Add(PreInstruccionPropuestaDevolucionDto preInstruccionPropuestaDevolucionDto)
        {
            try
            {
                return preInstruccionPropuestaDevolucionDal.Add(preInstruccionPropuestaDevolucionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}