using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionAntecedente.
    /// </summary>
    public class ProcesoSancionAntecedenteDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionAntecedente.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoAntecedenteId">Identificador de la tabla ProcesoSancionTipoAntecedente.</param>
        /// <param name="antecedenteId">Identificador del antecedente.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionId, byte procesoSancionTipoAntecedenteId, int antecedenteId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.ProcesoSancionAntecedente.Any(
                            p =>
                                p.ProcesoSancionId == procesoSancionId &&
                                p.ProcesoSancionTipoAntecedenteId == procesoSancionTipoAntecedenteId &&
                                p.AntecedenteId == antecedenteId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionAntecedente.
        /// </summary>
        /// <param name="procesoSancionAntecedenteDto">Objeto ProcesoSancionAntecedenteDto.</param>
        /// <returns></returns>
        public ProcesoSancionAntecedenteDto Add(ProcesoSancionAntecedenteDto procesoSancionAntecedenteDto)
        {
            try
            {
                var procesoSancionAntecedente = procesoSancionAntecedenteDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionAntecedente.Add(procesoSancionAntecedente);
                    ctx.SaveChanges();
                }
                return procesoSancionAntecedente.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna los identificadores de un tipo de antecedente parametrizado asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionTipoAntecedenteId">Identificador de la tabla ProcesoSancionTipoAntecedente.</param>
        /// <returns></returns>
        public IEnumerable<Int32> ObtenerListadoAntecedenteId(int procesoSancionId, byte procesoSancionTipoAntecedenteId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.ProcesoSancionAntecedente.Where(
                            p =>
                                p.ProcesoSancionId == procesoSancionId &&
                                p.ProcesoSancionTipoAntecedenteId == procesoSancionTipoAntecedenteId &&
                                p.EstadoRegistroId).Select(r => r.AntecedenteId).ToList();
                }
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