using System;
using DataAccessLayer;
using Logica.Models.IRepository;
using DataTransferObject.General;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IAntecedenteDenuncia.
    /// </summary>
    public class RAntecedenteDenuncia : IAntecedenteDenuncia
    {
        #region Propiedades
        private AntecedenteDenunciaDal antecedenteDenunciaDal = new AntecedenteDenunciaDal();
        #endregion

        #region Métodos
        public Boolean ValidarExistenciaDenuncia(int id)
        {
            try
            {
                return antecedenteDenunciaDal.ValidarExistenciaDenuncia(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Proceso RegistrarAntecedenteDenuncia(int denunciaPropuestaId)
        {
            try
            {
                return antecedenteDenunciaDal.RegistrarAntecedenteDenuncia(denunciaPropuestaId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}