using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataTransferObject.Dto;
using LibreriaBaseSma.Base;
using System.Diagnostics;
using DataAccessLayer;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que accede a los hechos.
    /// </summary>
    public class RProcesoSancionHecho: IProcesoSancionHecho
    {
        // Objeto que accede a los datos.
        private ProcesoSancionHechoDal procesoSancionHechoDal = new ProcesoSancionHechoDal();

        /// <summary>
        /// Obtiene el hecho por id
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        public ProcesoSancionHechoDto GetById(int procesoSancionHechoId)
        {
            try
            {
                return procesoSancionHechoDal.GetById(procesoSancionHechoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Obtiene todos los hechos por procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        public IList<ProcesoSancionHechoDto> FetchAllByProcesoSancionId(int procesoSancionHechoId)
        {
            try
            {
                return procesoSancionHechoDal.FetchAll(procesoSancionHechoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        

    }
}
