using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IRelPropuestaPreInstruccionTipo.
    /// </summary>
    public class RRelPropuestaPreInstruccionTipo : IRelPropuestaPreInstruccionTipo
    {
        #region Propiedades
        private RelPropuestaPreInstruccionTipoDal relPropuestaPreInstruccionTipoDal = new RelPropuestaPreInstruccionTipoDal();
        #endregion

        #region Métodos
        public IList<RelPropuestaPreInstruccionTipoDto> GetByPropuestaId(int id)
        {
            return relPropuestaPreInstruccionTipoDal.GetByPropuestaId(id);
        }

        public RelPropuestaPreInstruccionTipoDto Add(RelPropuestaPreInstruccionTipoDto relPropuestaPreInstruccionTipoDto)
        {
            return relPropuestaPreInstruccionTipoDal.Add(relPropuestaPreInstruccionTipoDto);
        }
        #endregion
    }
}