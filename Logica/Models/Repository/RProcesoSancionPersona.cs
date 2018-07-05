using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Logica.Models.IRepository;
using DataAccessLayer;

namespace Logica.Models.Repository
{
    public class RProcesoSancionPersona: IProcesoSancionPersona
    {
        /// <summary>
        ///  Objeto para acceder a los datos.
        /// </summary>
        private ProcesoSancionPersonaDal procesoSancionPersonaDal = new ProcesoSancionPersonaDal();

        /// <summary>
        /// Obtiene los registros por procesoSancionId
        /// </summary>
        /// <param name="procesoSancionId"></param>
        /// <returns></returns>
        public IList<ProcesoSancionPersonaDto> FetchAllByProcesoSancionId(int procesoSancionId)
        {
            try
            {
                return procesoSancionPersonaDal.FetchAll(procesoSancionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

    }
}
