using System;
using DataAccessLayer;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionInstructorFiscalia.
    /// </summary>
    public class RProcesoSancionInstructorFiscalia : IProcesoSancionInstructorFiscalia
    {
        #region Propiedades
        private ProcesoSancionInstructorFiscaliaDal procesoSancionInstructorFiscaliaDal = new ProcesoSancionInstructorFiscaliaDal();
        #endregion

        #region Métodos
        public void Delete(int procesoSancionId, int usuarioId)
        {
            try
            {
                procesoSancionInstructorFiscaliaDal.Delete(procesoSancionId, usuarioId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}