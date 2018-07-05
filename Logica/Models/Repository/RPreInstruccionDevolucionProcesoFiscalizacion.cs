using System;
using System.Collections.Generic;
using DataAccessLayer;
using DataTransferObject.Dto;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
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

        public PreInstruccionDevolucionProcesoFiscalizacionDto Update(PreInstruccionDevolucionProcesoFiscalizacionDto preInstruccionDevolucionProcesoFiscalizacionDto)
        {
            try
            {
                return preInstruccionDevolucionProcesoFiscalizacionDal.Update(preInstruccionDevolucionProcesoFiscalizacionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<PreInstruccionDevolucionProcesoFiscalizacionDto> FetchAll(int preInstruccionDevolucionId)
        {
            try
            {
                return preInstruccionDevolucionProcesoFiscalizacionDal.FetchAll(preInstruccionDevolucionId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}