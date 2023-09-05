using DataTransferObject.Dto;
using System;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a las apmpliaciones de plazo de un proceso sancionatorio.
    /// </summary>
    public interface IProcesoSancionAmpliacionPlazo
    {
        /// <summary>
        /// Función que valida la existencia de un registro de la tabla ProcesoSancionAmpliacionPlazo mediante identificador de ProcesoSancion y ProcesoSancionAmpliacionPlazoTipo.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de ProcesoSancion</param>
        /// <param name="procesoSancionAmpliacionPlazoTipoId">Identificador de ProcesoSancionAmpliacionPlazoTipo</param>
        /// <returns></returns>
        Boolean Exists(int procesoSancionId, int procesoSancionAmpliacionPlazoTipoId);

        /// <summary>
        /// Función que obtiene un registro de la tabla ProcesoSancionAmpliacionPlazo mediante identificador de ProcesoSancion y ProcesoSancionAmpliacionPlazoTipo.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de ProcesoSancion</param>
        /// <param name="procesoSancionAmpliacionPlazoTipoId">Identificador de ProcesoSancionAmpliacionPlazoTipo</param>
        /// <returns></returns>
        ProcesoSancionAmpliacionPlazoDto Get(int procesoSancionId, int procesoSancionAmpliacionPlazoTipoId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionAmpliacionPlazo.
        /// </summary>
        /// <param name="procesoSancionAmpliacionPlazoDto">Objeto procesoSancionAmpliacionPlazoDto</param>
        /// <returns></returns>
        ProcesoSancionAmpliacionPlazoDto Add(ProcesoSancionAmpliacionPlazoDto procesoSancionAmpliacionPlazoDto);
    }
}