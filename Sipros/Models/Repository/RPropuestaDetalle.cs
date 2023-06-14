using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    public class RPropuestaDetalle : IPropuestaDetalle
    {
        #region Propiedades
        private readonly PropuestaDetalleDal propuestaDetalleDal = new PropuestaDetalleDal();
        #endregion

        #region Métodos
        public PropuestaDetalleDto GetByPropuestaDetalleId(int id)
        {
            return propuestaDetalleDal.GetByPropuestaDetalleId(id);
        }

        public PropuestaDetalleDto GetByPropuestaDetalleByPropuestaId(int id)
        {
            return propuestaDetalleDal.GetByPropuestaDetalleByPropuestaId(id);
        }

        public PropuestaDetalleDto Add(PropuestaDetalleDto propuestaDetalleDto)
        {
            return propuestaDetalleDal.Add(propuestaDetalleDto);
        }
        #endregion
    }
}