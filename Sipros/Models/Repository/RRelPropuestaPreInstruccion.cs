using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IRelPropuestaPreInstruccion.
    /// </summary>
    public class RRelPropuestaPreInstruccion : IRelPropuestaPreInstruccion
    {
        #region Propiedades
        private RelPropuestaPreInstruccionDal relPropuestaPreInstruccionDal = new RelPropuestaPreInstruccionDal();
        #endregion

        #region Métodos
        public RelPropuestaPreInstruccionDto Add(RelPropuestaPreInstruccionDto relPropuestaPreInstruccionDto)
        {
            try
            {
                return relPropuestaPreInstruccionDal.Add(relPropuestaPreInstruccionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Int32 ObtenerPreInstruccionId(int preInstruccionPropuestaId)
        {
            try
            {
                return relPropuestaPreInstruccionDal.ObtenerPreInstruccionId(preInstruccionPropuestaId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<Int32> ObtenerListadoPreInstruccionId(int preInstruccionPropuestaId)
        {
            try
            {
                return relPropuestaPreInstruccionDal.ObtenerListadoPreInstruccionId(preInstruccionPropuestaId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public RelPropuestaPreInstruccionDto ObtenerRelacionUltimaPropuestaAprobada(int preInstruccionId)
        {
            try
            {
                return relPropuestaPreInstruccionDal.ObtenerRelacionUltimaPropuestaAprobada(preInstruccionId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}