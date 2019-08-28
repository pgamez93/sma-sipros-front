using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{

    interface IProcesoSancionTipoNotificacion
    {
    
        ProcesoSancionTipoNotificacionDto GetById(int id);

        IList<ProcesoSancionTipoNotificacionDto> GetAllActive();
    }
}