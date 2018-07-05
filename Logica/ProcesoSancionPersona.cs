using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Logica.Models.IRepository;
using Logica.Models.Repository;

namespace Logica
{
    public abstract class ProcesoSancionPersona
    {
        /// <summary>
        /// Obtiene los registros por procesoSancionId
        /// </summary>
        /// <param name="procesoSancionId"></param>
        /// <returns></returns>
        public static IList<Logica.Models.ProcesoSancionPersona> FetchAllByProcesoSancionId(int procesoSancionId)
        {
            try
            {
                // Resultado buscado
                IList<Logica.Models.ProcesoSancionPersona> resultado = new List<Logica.Models.ProcesoSancionPersona>();


                // Se obtienen los datos
                IProcesoSancionPersona rProcesoSancionPersona = new RProcesoSancionPersona();
                var procesoSancionPersonas = rProcesoSancionPersona.FetchAllByProcesoSancionId(procesoSancionId);


                // Se transforman
                if (procesoSancionPersonas != null)
                {
                    foreach (var procesoSancionPersona in procesoSancionPersonas)
                    {
                        if (procesoSancionPersona == null)
                        {
                            continue;
                        }
                        resultado.Add((Models.ProcesoSancionPersona)procesoSancionPersona);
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
