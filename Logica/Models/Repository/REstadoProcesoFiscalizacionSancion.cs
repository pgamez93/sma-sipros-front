using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using System.Collections.Generic;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IAntecedenteDenuncia.
    /// </summary>
    public class REstadoProcesoFiscalizacionSancion : IEstadoProcesoFiscalizacionSancion
    {
        #region Propiedades
        private EstadoProcesoFiscalizacionSancionDal estadoProcesoFiscalizacionSancionDal = new EstadoProcesoFiscalizacionSancionDal();
        #endregion

        #region Métodos
        public IList<EstadoProcesoFiscalizacionSancionDto> FetchAll()
        {
            try
            {
                return estadoProcesoFiscalizacionSancionDal.FetchAll();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}