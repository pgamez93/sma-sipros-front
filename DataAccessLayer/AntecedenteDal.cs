using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;
using DataTransferObject.Assembler;
using Busqueda = LibreriaBaseSma.Servicios.Busqueda;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a los antecedentes derivados a DSC.
    /// </summary>
    public class AntecedenteDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla Denuncia.
        /// </summary>
        /// <param name="id">Identificador de la tabla Denuncia.</param>
        /// <returns></returns>
        public Antecedente GetDenunciaById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.Eliminar_Denuncia.Where(i => i.DenunciaId == id).Select(d => new Antecedente
                    {
                        AntecedenteId = d.DenunciaId,
                        Tipo = "DEN",
                        Expediente = d.Expediente,
                        Detalle = string.Empty,
                        Nombre = d.Nombre,
                        FechaRegistro = d.FechaIngreso,
                        Estado = d.Estado
                    }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoFiscalizacion.</param>
        /// <returns></returns>
        public Antecedente GetProcesoFiscalizacionById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.Eliminar_ProcesoFiscalizacion.Where(i => i.ProcesoFiscalizacionId == id).Select(d => new Antecedente
                    {
                        AntecedenteId = d.ProcesoFiscalizacionId,
                        Tipo = "DFZ",
                        Expediente = d.Expediente,
                        Detalle = string.Empty,
                        FechaRegistro = d.FechaIngreso,
                        EstadoId = d.EstadoId,
                        Estado = d.Estado
                    }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla MedidaProvisional.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        public Antecedente GetMedidaProvisionalById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.Eliminar_MedidaProvisional.Where(i => i.MedidaProvisionalId == id).Select(d => new Antecedente
                    {
                        AntecedenteId = d.MedidaProvisionalId,
                        Tipo = "MP",
                        Expediente = d.Expediente,
                        Detalle = string.Empty,
                        FechaRegistro = (DateTime)d.FechaIngreso,
                        Estado = d.Estado
                    }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retorna uno o más antecedentes (denuncias, medidas provisionales, procesos de fiscalización, reportes de seguimiento) asociadas a una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="id">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        public IList<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto> GetAntecedenteByUnidadFiscalizableId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                    return ctx.SPS_BuscarAntecedenteByUnidadFiscalizableId(id).ToList().ToDTOs();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el objeto Antecedente con información de un reporte de seguimiento ambiental.
        /// </summary>
        /// <param name="id">Identificador del reporte de seguimiento.</param>
        /// <returns></returns>
        public Antecedente GetReporteSeguimientoById(int id)
        {
            try
            {
                var ssa = Busqueda.FichaSeguimientoAmbiental(id);
                var respuesta = new Antecedente
                {
                    AntecedenteId = ssa.InformeId,
                    Nombre = ssa.NombreInforme,
                    Tipo = "SSA",
                    Detalle = !String.IsNullOrEmpty(ssa.NombreTipoReporte) ? ssa.NombreTipoReporte : string.Empty,
                    Expediente = string.Empty,
                    FechaRegistro = (DateTime)ssa.FechaInforme,
                    Estado = ssa.NombreEstado,
                    Instrumento = ssa.InstrumentoCortoHtml,
                    UnidadFiscalizable = ssa.UnidadFiscalizableHtml
                };
                return respuesta;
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