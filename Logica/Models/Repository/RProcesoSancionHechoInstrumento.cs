using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using DataTransferObject.Dto;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Logica.Models.IRepository;
namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase para acceder a los registros ProcesoSancionHechoInstrumento
    /// </summary>
    public class RProcesoSancionHechoInstrumento: IProcesoSancionHechoInstrumento
    {
        // Objeto que accede a los datos.
        private ProcesoSancionHechoInstrumentoDal procesoSancionHechoInstrumentoDal = new ProcesoSancionHechoInstrumentoDal();

        /// <summary>
        /// Obtiene todos los registros asociados al hecho procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        public IList<ProcesoSancionHechoInstrumentoDto> FetchAllByProcesoSancionHechoId(int procesoSancionHechoId)
        {
            try
            {
                return procesoSancionHechoInstrumentoDal.FetchAllByProcesoSancionHechoId(procesoSancionHechoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }    
    }
}
