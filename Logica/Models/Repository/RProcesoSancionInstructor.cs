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
    public class RProcesoSancionInstructor: IProcesoSancionInstructor
    {

        // Objeto para acceder a los datos.
        private ProcesoSancionInstructorDal procesoSancionInstructorDal = new ProcesoSancionInstructorDal();

        /// <summary>
        /// Se obtiene el registro por Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ProcesoSancionInstructorDto GetById(int id)
        {
            try
            {
                return procesoSancionInstructorDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Se obtiene el registro por ProcesoSancionId
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ProcesoSancionInstructorDto GetByProcesoSancionId(int procesoSancionId)
        {
            try
            {
                return procesoSancionInstructorDal.GetByProcesoSancionId(procesoSancionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Retornan los registros de ProcesoSancionInstructor, de acuerdo a los filtros.
        /// </summary>
        /// <param name="instructorId"></param>
        /// <returns></returns>
        public IList<ProcesoSancionInstructorDto> FetchProcesoSancionInstructorByFiltros(int? instructorId = null, int? instructorSuplenteId = null, int? tecnicoId = null)
        { 
            try
            {
                return procesoSancionInstructorDal.FetchProcesoSancionInstructorByFiltros(instructorId, instructorSuplenteId, tecnicoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

    }
}
