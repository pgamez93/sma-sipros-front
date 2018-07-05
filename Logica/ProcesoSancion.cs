using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Logica.Models.Repository;
using Logica.Models.IRepository;
using System.Collections.Generic;

namespace Logica
{
    /// <summary>
    /// Clase que contiene todas las funcionalidades de un Proceso de Sanción.
    /// </summary>
    public class ProcesoSancion
    {
        #region Métodos
        /*
        public static IList<ProcesoSancionInstructorDto> FetchProcesoSancionInstructorByFiltros(int? instructorId = null)
        {
            try
            {
                IProcesoSancionInstructor procesoSancionInstructorRepository = new RProcesoSancionInstructor(); // Se crea una instancia al repositorio de la tabla ProcesoSancionInstructor.
                return procesoSancionInstructorRepository.FetchProcesoSancionInstructorByFiltros(instructorId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }
        */

        /// <summary>
        /// Función que retorna un objeto ProcesosSancion, adecuado para ser utilizado por el sistema PdC.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public static Models.ProcesoSancion GetProcesoSancionByIdForPdC(int procesoSancionId)
        {
            try
            {
                IProcesoSancion procesoSancionRepository = new RProcesoSancion(); // Se crea una instancia al repositorio de la tabla ProcesoSancion.
                var procesoSancionPdc = procesoSancionRepository.GetProcesoSancionByIdForPdC(procesoSancionId); // Se obtiene un registro de un procedimiento sancionatorio adaptado al sistema PDC.
                if (procesoSancionPdc != null) // Existe el registro.
                    return ((Models.ProcesoSancion)procesoSancionPdc); // Se realiza un Cast al objeto ProcesoSancion.
                else // Caso contrario.
                    return null;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public static IList<SPS_ProcesoSancionPdCByPersonaId_ResultDto> ProcesoSancionPdCByPersonaId(int? personaId = null)
        {
            try
            {
                IProcesoSancion procesoSancionRepository = new RProcesoSancion(); // Se crea una instancia al repositorio de la tabla ProcesoSancion.
                return procesoSancionRepository.ProcesoSancionPdCByPersonaId(personaId);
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