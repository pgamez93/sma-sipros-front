using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Logica.Models.Repository;
using Logica.Models.IRepository;
using System.Collections.Generic;

namespace Logica
{
    /// <summary>
    /// Clase que contiene todas las funcionalidades de un SAFA.
    /// </summary>
    public class Safa
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un listado de procesos sancionatorios asociados a un listado de unidades fiscalizables para desplegarlos en el buscador de SAFA.
        /// </summary>
        /// <param name="unidadFiscalizableId">Listado de unidades fiscalizables.</param>
        /// <returns></returns>
        public static IList<Models.ProcesoSancion> ListarProcesoSancionBuscadorSafa(IEnumerable<int> unidadFiscalizableId)
        {
            var listadoProcesoSancion = new List<Models.ProcesoSancion>();
            try
            {
                IProcesoSancion procesoSancionRepository = new RProcesoSancion(); // Se crea una instancia al repositorio de la tabla ProcesoSancion.
                var listadoProcesoSancionSafa = procesoSancionRepository.ListarProcesoSancionBuscadorSafa(unidadFiscalizableId); // Se obtiene el listado de procesos sancionatorio filtrados por unidad fiscalizable.
                if (listadoProcesoSancionSafa != null) // Existe el registro.
                    foreach (var procesoSancion in listadoProcesoSancionSafa) // Se recorre el listado.
                        listadoProcesoSancion.Add((Models.ProcesoSancion)procesoSancion); // Se hace un Cast al objeto ProcesoSancion.
                else // Caso contrario.
                    listadoProcesoSancion = null;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                listadoProcesoSancion = null;
            }
            return listadoProcesoSancion;
        }

        /// <summary>
        /// Función que retorna un listado de procesos sancionatorios para desplegarlos en el buscador de SAFA.
        /// </summary>
        /// <param name="procesoSancionId">Listado de procesos sancionatorios.</param>
        /// <returns></returns>
        public static IList<Models.ProcesoSancion> ListarProcesoSancionBuscadorSafaByProcesoSancionId(IEnumerable<int> procesoSancionId)
        {
            var listadoProcesoSancion = new List<Models.ProcesoSancion>();
            try
            {
                IProcesoSancion procesoSancionRepository = new RProcesoSancion(); // Se crea una instancia al repositorio de la tabla ProcesoSancion.
                var listadoProcesoSancionSafa = procesoSancionRepository.ListarProcesoSancionBuscadorSafaByProcesoSancionId(procesoSancionId); // Se obtiene el listado de procesos sancionatorio filtrados por un listado de identificadores.
                if (listadoProcesoSancionSafa != null) // Existe el registro.
                    foreach (var procesoSancion in listadoProcesoSancionSafa) // Se recorre el listado.
                        listadoProcesoSancion.Add((Models.ProcesoSancion)procesoSancion); // Se hace un Cast al objeto ProcesoSancion.
                else // Caso contrario.
                    listadoProcesoSancion = null;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                listadoProcesoSancion = null;
            }
            return listadoProcesoSancion;
        }
        #endregion
    }
}