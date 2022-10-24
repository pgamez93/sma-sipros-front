using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{

    interface IPreInstruccionNotificacionTipo
    {

        PreInstruccionNotificacionTipoDto GetById(int id);

        IList<PreInstruccionNotificacionTipoDto> GetAll();
    }
}