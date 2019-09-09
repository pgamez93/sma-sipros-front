using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Model;
using Busqueda = LibreriaBaseSma.Servicios.Busqueda;



namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la vistas que se eliminarán al generarse los webservices de los otros sistemas.
    /// </summary>
    public class EliminarDal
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

        public Antecedente GetReporteSeguimientoById(int id)
        {
            try
            {
                //consumir servicio seguimiento
                var ssa = Busqueda.FichaSeguimientoAmbiental(id);

                var respuesta = new Antecedente
                {
                    AntecedenteId = ssa.InformeId,
                    Nombre = ssa.NombreInforme,
                    Tipo = "SSA",
                    Detalle = !String.IsNullOrEmpty(ssa.NombreTipoReporte)? ssa.NombreTipoReporte: string.Empty,
                    Expediente = string.Empty,
                    FechaRegistro = (DateTime) ssa.FechaInforme,
                    Estado = ssa.NombreEstado,
                    Instrumento = ssa.InstrumentoCortoHtml,
                    UnidadFiscalizable = ssa.UnidadFiscalizableHtml
                };
                return respuesta;

            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name,
                    (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName,
                    new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        #endregion
    }
}