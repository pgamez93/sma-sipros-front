using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionDevolucionProcesoFiscalizacion.
    /// </summary>
    public class RPreInstruccionDevolucionProcesoFiscalizacion : IPreInstruccionDevolucionProcesoFiscalizacion
    {
        #region Propiedades
        private PreInstruccionDevolucionProcesoFiscalizacionDal preInstruccionDevolucionProcesoFiscalizacionDal = new PreInstruccionDevolucionProcesoFiscalizacionDal();
        #endregion

        #region Métodos
        public PreInstruccionDevolucionProcesoFiscalizacionDto Get(int preInstruccionDevolucionId, int procesoFiscalizacionId)
        {
            try
            {
                return preInstruccionDevolucionProcesoFiscalizacionDal.Get(preInstruccionDevolucionId, procesoFiscalizacionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionDevolucionProcesoFiscalizacionDto Add(PreInstruccionDevolucionProcesoFiscalizacionDto preInstruccionDevolucionProcesoFiscalizacionDto)
        {
            try
            {
                return preInstruccionDevolucionProcesoFiscalizacionDal.Add(preInstruccionDevolucionProcesoFiscalizacionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionDevolucionProcesoFiscalizacionDto Update(PreInstruccionDevolucionProcesoFiscalizacionDto preInstruccionDevolucionProcesoFiscalizacionDto)
        {
            try
            {
                return preInstruccionDevolucionProcesoFiscalizacionDal.Add(preInstruccionDevolucionProcesoFiscalizacionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}