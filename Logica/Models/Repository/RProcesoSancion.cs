using System;
using DataAccessLayer;
using DataTransferObject.Model;
using Logica.Models.IRepository;
using System.Collections.Generic;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancion.
    /// </summary>
    public class RProcesoSancion : IProcesoSancion
    {
        #region Propiedades
        private ProcesoSancionDal procesoSancionDal = new ProcesoSancionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return procesoSancionDal.Exists(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DatoProcesoSancion Resumen(int id)
        {
            try
            {
                return procesoSancionDal.Resumen(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<DatoProcesoSancion> ListarProcesoSancionBuscadorSafa(IEnumerable<int> unidadFiscalizableId)
        {
            try
            {
                return procesoSancionDal.ListarProcesoSancionBuscadorSafa(unidadFiscalizableId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<DatoProcesoSancion> ListarProcesoSancionBuscadorSafaByProcesoSancionId(IEnumerable<int> procesoSancionId)
        {
            try
            {
                return procesoSancionDal.ListarProcesoSancionBuscadorSafaByProcesoSancionId(procesoSancionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcesoSancionPdC GetProcesoSancionByIdForPdC(int procesoSancionId)
        {
            try
            {
                return procesoSancionDal.GetProcesoSancionByIdForPdC(procesoSancionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<DataTransferObject.Dto.SPS_ProcesoSancionPdCByPersonaId_ResultDto> ProcesoSancionPdCByPersonaId(int? personaId = null)
        {
            try
            {
                return procesoSancionDal.ProcesoSancionPdCByPersonaId(personaId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<DatoProcesoSancion> GetProcesoSancionByUnidadFiscalizable(int unidadFiscalizableId, List<byte> lstEstadosExcluidos)
        {
            try
            {
                return procesoSancionDal.GetProcesoSancionByUnidadFiscalizable(unidadFiscalizableId, lstEstadosExcluidos);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}