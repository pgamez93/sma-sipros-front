using System;
using DataAccessLayer;
using DataTransferObject.Model;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoFiscalizacion.
    /// </summary>
    public class RProcesoFiscalizacion : IProcesoFiscalizacion
    {
        #region Propiedades
        private EliminarDal eliminarDal = new EliminarDal();
        #endregion

        #region Métodos
        public Antecedente GetById(int id)
        {
            try
            {
                return eliminarDal.GetProcesoFiscalizacionById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}