using System;
using System.Collections.Generic;
using DataAccessLayer;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccion.
    /// </summary>
    public class RPreInstruccion : IPreInstruccion
    {
        #region Propiedades
        private PreInstruccionDal preInstruccionDal = new PreInstruccionDal();
        #endregion

        #region Métodos
        public PreInstruccionDto GetById(int id)
        {
            try
            {
                return preInstruccionDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionDto Update(PreInstruccionDto preInstruccionDto)
        {
            try
            {
                return preInstruccionDal.Update(preInstruccionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DatoPreInstruccion Resumen(int id)
        {
            try
            {
                return preInstruccionDal.Resumen(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<DatoPreInstruccion> GetPreInstruccionesByUnidadFiscalizable(int unidadFiscalizableId, List<byte> lstEstadosExcluidos)
        {
            try
            {
                return preInstruccionDal.GetPreInstruccionesByUnidadFiscalizable(unidadFiscalizableId, lstEstadosExcluidos);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}