using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPropuestaDerivacion.
    /// </summary>
    public class RPropuestaDerivacion : IPropuestaDerivacion
    {
        #region Propiedades
        private readonly PropuestaDerivacionDal propuestaDerivacionDal = new PropuestaDerivacionDal();
        #endregion

        #region Métodos
        public PropuestaDerivacionDto GetByPropuestaId(int id)
        {
            return propuestaDerivacionDal.GetByPropuestaId(id);
        }

        public PropuestaDerivacionDto Add(PropuestaDerivacionDto propuestaDerivacionDto)
        {
            return propuestaDerivacionDal.Add(propuestaDerivacionDto);
        }
        #endregion
    }
}