using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionAmpliacionPlazo.
    /// </summary>
    public class ProcesoSancionAmpliacionPlazoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida la existencia de un registro de la tabla ProcesoSancionAmpliacionPlazo mediante identificador de ProcesoSancion y ProcesoSancionAmpliacionPlazoTipo.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de ProcesoSancion</param>
        /// <param name="procesoSancionAmpliacionPlazoTipoId">Identificador de ProcesoSancionAmpliacionPlazoTipo</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionId, int procesoSancionAmpliacionPlazoTipoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionAmpliacionPlazo.Any(p => p.ProcesoSancionId == procesoSancionId 
                                                                            && p.ProcesoSancionAmpliacionPlazoTipoId == procesoSancionAmpliacionPlazoTipoId
                                                                            && p.EstadoRegistro);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que obtiene un registro de la tabla ProcesoSancionAmpliacionPlazo mediante identificador de ProcesoSancion y ProcesoSancionAmpliacionPlazoTipo.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de ProcesoSancion</param>
        /// <param name="procesoSancionAmpliacionPlazoTipoId">Identificador de ProcesoSancionAmpliacionPlazoTipo</param>
        /// <returns></returns>
        public ProcesoSancionAmpliacionPlazoDto Get(int procesoSancionId, int procesoSancionAmpliacionPlazoTipoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionAmpliacionPlazo.SingleOrDefault(p => p.ProcesoSancionId == procesoSancionId
                                                                            && p.ProcesoSancionAmpliacionPlazoTipoId == procesoSancionAmpliacionPlazoTipoId
                                                                            && p.EstadoRegistro).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionAmpliacionPlazo.
        /// </summary>
        /// <param name="procesoSancionAmpliacionPlazoDto">Objeto procesoSancionAmpliacionPlazoDto</param>
        /// <returns></returns>
        public ProcesoSancionAmpliacionPlazoDto Add(ProcesoSancionAmpliacionPlazoDto procesoSancionAmpliacionPlazoDto)
        {
            try
            {
                var procesoSancionAmpliacionPlazo = procesoSancionAmpliacionPlazoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionAmpliacionPlazo.Add(procesoSancionAmpliacionPlazo);
                    ctx.SaveChanges();
                }
                return procesoSancionAmpliacionPlazo.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        #endregion
    }
}