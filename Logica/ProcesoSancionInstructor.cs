using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logica.Models.Repository;
using Logica.Models.IRepository;
using System.Diagnostics;
using LibreriaBaseSma.Base;

namespace Logica
{
    public class ProcesoSancionInstructor
    {
        /// <summary>
        /// Se obtiene el registro por Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static Logica.Models.ProcesoSancionInstructor GetById(int id)
        {
            try
            {
                IProcesoSancionInstructor rProcesoSancionInstructor = new RProcesoSancionInstructor();                
                return ((Logica.Models.ProcesoSancionInstructor)rProcesoSancionInstructor.GetById(id));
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
        public static Logica.Models.ProcesoSancionInstructor GetByProcesoSancionId(int procesoSancionId)
        {
            try
            {
                IProcesoSancionInstructor rProcesoSancionInstructor = new RProcesoSancionInstructor();
                return ((Logica.Models.ProcesoSancionInstructor)rProcesoSancionInstructor.GetByProcesoSancionId(procesoSancionId));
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
        /// <param name="instructorSuplenteId"></param>
        /// <param name="tecnicoId"></param>
        /// <returns></returns>
        public static IList<Logica.Models.ProcesoSancionInstructor> FetchProcesoSancionInstructorByFiltros(int? instructorId = null, int? instructorSuplenteId = null, int? tecnicoId = null)
        {
            try
            {
                // Resultado buscado
                IList<Logica.Models.ProcesoSancionInstructor> resultado = new List<Logica.Models.ProcesoSancionInstructor>();


                // Se obtienen los datos
                IProcesoSancionInstructor rProcesoSancionInstructor = new RProcesoSancionInstructor();
                var procesoSancionInstructores = rProcesoSancionInstructor.FetchProcesoSancionInstructorByFiltros(instructorId, instructorSuplenteId, tecnicoId);


                // Se transforman
                if (procesoSancionInstructores != null)
                {
                    foreach (var procesoSancionInstructor in procesoSancionInstructores)
                    {
                        if (procesoSancionInstructor == null)
                        {
                            continue;
                        }
                        resultado.Add((Models.ProcesoSancionInstructor)procesoSancionInstructor);
                    }
                }

                // Se retornan los datos encontrados.
                return resultado;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
    }
}
