using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Logica.Models.Repository;
using Logica.Models.IRepository;
using System.Collections.Generic;

namespace Logica
{
    /// <summary>
    /// Accede a los hechos
    /// </summary>
    public abstract class ProcesoSancionHecho
    {
        #region Métodos

        /// <summary>
        /// Obtiene el hecho por su id 
        /// </summary>
        /// <param name="procesoSancionHechoId"></param>
        /// <returns></returns>
        public static Models.ProcesoSancionHecho GetById(int procesoSancionHechoId)
        {
            try
            {
                // Se obtiene y retorna el hecho.
                IProcesoSancionHecho rProcesoSancionHecho = new RProcesoSancionHecho();
                return ((Models.ProcesoSancionHecho) rProcesoSancionHecho.GetById(procesoSancionHechoId));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        /// <summary>
        /// Obtiene todos los hechos por procesoSancionHechoId
        /// </summary>
        /// <param name="procesoSancionId"></param>
        /// <returns></returns>
        public static IList<Models.ProcesoSancionHecho> FetchAllByProcesoSancionId (int procesoSancionId)
        {
            try
            {
                // Se obtienen los hechos
                IProcesoSancionHecho rProcesoSancionHecho = new RProcesoSancionHecho();
                var hechos = rProcesoSancionHecho.FetchAllByProcesoSancionId(procesoSancionId);

                // Se transoforman los hechos y se retorna el resultado
                IList<Models.ProcesoSancionHecho> procesoSancionHechos = new List<Models.ProcesoSancionHecho>();
                foreach (var hecho in hechos)
                {
                    procesoSancionHechos.Add((Models.ProcesoSancionHecho)hecho);
                }
                return procesoSancionHechos;

            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        #endregion 
    }
}