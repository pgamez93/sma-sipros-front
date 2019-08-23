using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{

    interface IProcesoSancionNotificacion
    {
    
        ProcesoSancionNotificacionDto GetById(int id);
    }
}