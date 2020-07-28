using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPropuestaAntecedente.
    /// </summary>
    public class RPropuestaAntecedente : IPropuestaAntecedente
    {
        #region Propiedades
        private readonly PropuestaAntecedenteDal propuestaAntecedenteDal = new PropuestaAntecedenteDal();
        #endregion

        #region Métodos
        public PropuestaAntecedenteDto GetByPropuestaId(int id)
        {
            return propuestaAntecedenteDal.GetByPropuestaId(id);
        }

        public PropuestaAntecedenteDto Add(PropuestaAntecedenteDto propuestaAntecedenteDto)
        {
            return propuestaAntecedenteDal.Add(propuestaAntecedenteDto);
        }
        #endregion
    }
}