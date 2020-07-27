using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPropuestaMotivo.
    /// </summary>
    public class RPropuestaMotivo : IPropuestaMotivo
    {
        #region Propiedades
        private readonly PropuestaMotivoDal propuestaMotivoDal = new PropuestaMotivoDal();
        #endregion

        #region Métodos
        public PropuestaMotivoDto GetByPropuestaId(int id)
        {
            return propuestaMotivoDal.GetByPropuestaId(id);
        }

        public PropuestaMotivoDto Add(PropuestaMotivoDto propuestaMotivoDto)
        {
            return propuestaMotivoDal.Add(propuestaMotivoDto);
        }
        #endregion
    }
}