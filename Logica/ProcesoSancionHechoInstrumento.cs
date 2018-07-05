using System;
using System.Collections.Generic;
using Logica.Models.Repository;
using Logica.Models.IRepository;

namespace Logica
{
    public abstract class ProcesoSancionHechoInstrumento
    {
        /// <summary>
        /// Obtiene todos los registros asociados al hecho procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        public static IList<Logica.Models.ProcesoSancionHechoInstrumento> FetchAllByProcesoSancionHechoId(int procesoSancionHechoId)        
        {
            // Resultado buscado
            IList<Logica.Models.ProcesoSancionHechoInstrumento> resultado= new List<Logica.Models.ProcesoSancionHechoInstrumento>();


            // Se obtienen los datos
            IProcesoSancionHechoInstrumento rProcesoSancionHechoInstrumento = new RProcesoSancionHechoInstrumento();
            var procesoSancionHechoInstrumentos= rProcesoSancionHechoInstrumento.FetchAllByProcesoSancionHechoId(procesoSancionHechoId);


            // Se transforman
            if (procesoSancionHechoInstrumentos!=null)
            {
                foreach (var procesoSancionHechoInstrumento in procesoSancionHechoInstrumentos)
                {
                    if (procesoSancionHechoInstrumento == null)
                    {
                        continue;
                    }
                    resultado.Add((Models.ProcesoSancionHechoInstrumento)procesoSancionHechoInstrumento);
                }
            }

            // Se retornan los datos encontrados.
            return resultado;
        }
    }
}
