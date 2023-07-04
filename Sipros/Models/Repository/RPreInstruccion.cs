using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccion.
    /// </summary>
    public class RPreInstruccion : IPreInstruccion
    {
        #region Propiedades
        private PreInstruccionDal preInstruccionDal = new PreInstruccionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return preInstruccionDal.Exists(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionDto GetById(int id)
        {
            try
            {
                return preInstruccionDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionDto Add(PreInstruccionDto preInstruccionDto)
        {
            try
            {
                return preInstruccionDal.Add(preInstruccionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionDto Update(PreInstruccionDto preInstruccionDto)
        {
            try
            {
                return preInstruccionDal.Update(preInstruccionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public DataTransferObject.General.Proceso CrearPreInstruccion(int? instructorId, int? suplenteId, int? tecnicoId, int[] denuncia, int[] procesoFiscalizacion, int[] medidaProvisional, int[] requerimientoIngreso, int[] reporteSeguimiento, int usuarioId)
        {
            try
            {
                return preInstruccionDal.CrearPreInstruccion(instructorId, suplenteId, tecnicoId, (denuncia != null) ? string.Join(",", denuncia) : null, (procesoFiscalizacion != null) ? string.Join(",", procesoFiscalizacion) : null, (medidaProvisional != null) ? string.Join(",", medidaProvisional) : null, (requerimientoIngreso != null) ? string.Join(",", requerimientoIngreso) : null, (reporteSeguimiento != null) ? string.Join(",", reporteSeguimiento) : null, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public DataTransferObject.General.Proceso GenerarPreInstruccionMasivo(int? instructorId, int? suplenteId, int? tecnicoId, int[] procesoFiscalizacion, int usuarioId)
        {
            try
            {
                return preInstruccionDal.GenerarPreInstruccionMasivo(instructorId, suplenteId, tecnicoId, string.Join(",", procesoFiscalizacion), usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public DatoPreInstruccion Resumen(int id)
        {
            try
            {
                return preInstruccionDal.Resumen(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<DatoPreInstruccion> Resumen(IEnumerable<int> preInstruccionId)
        {
            var listadoPreInstruccion = new List<DatoPreInstruccion>();
            try
            {
                foreach (var item in preInstruccionId)
                    listadoPreInstruccion.Add(Resumen(item));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                listadoPreInstruccion = null;
            }
            return listadoPreInstruccion;
        }

        public DatoPreInstruccion ResumenCompleto(int id)
        {
            try
            {
                return preInstruccionDal.ResumenCompleto(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<DatoPreInstruccion> BuscarPreInstruccion(int? preInstruccionId, int? unidadFiscalizableId, string nombreUnidadFiscalizable, int[] listadoRegion, int[] listadoComuna, int[] listadoEstado, int[] listadoInstrumento, string expediente)
        {
            try
            {
                return preInstruccionDal.BuscarPreInstruccion(preInstruccionId, unidadFiscalizableId, nombreUnidadFiscalizable, (listadoRegion != null) ? string.Join(",", listadoRegion) : null, (listadoComuna != null) ? string.Join(",", listadoComuna) : null, (listadoEstado != null) ? string.Join(",", listadoEstado) : null, (listadoInstrumento != null) ? string.Join(",", listadoInstrumento) : null, expediente);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<SPS_PreInstruccionHistorialEstado_ResultDto> ListadoHistoricoEstado(int id)
        {
            try
            {
                return preInstruccionDal.ListadoHistoricoEstado(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<DatoPreInstruccion> ListadoBuscadorAgrupacion(string textoBuscador, string preinstruccionId)
        {
            try
            {
                return preInstruccionDal.ListadoBuscadorAgrupacion(textoBuscador, preinstruccionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<DatoPreInstruccion> ListadoBuscadorPropuestaMasiva(bool busquedaPorId, string textoBuscador, string preinstruccionId)
        {
            try
            {
                return preInstruccionDal.ListadoBuscadorPropuestaMasiva(busquedaPorId, textoBuscador, preinstruccionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<SPS_PreInstruccionAsignado_ResultDto> ListadoPreInstruccionAsignado(int usuarioId)
        {
            try
            {
                return preInstruccionDal.ListadoPreInstruccionAsignado(usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<SPS_PreInstruccionDevolucion_ResultDto> ListadoDevolucionProcesoFiscalizacion(int preInstruccionId)
        {
            try
            {
                return preInstruccionDal.ListadoDevolucionProcesoFiscalizacion(preInstruccionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<SPS_ProcesoFiscalizacionUnidadFiscalizable_ResultDto> ListadoProcesoFiscalizacionUnidadFiscalizable(IEnumerable<int> preInstruccionId)
        {
            try
            {
                return preInstruccionDal.ListadoProcesoFiscalizacionUnidadFiscalizable(string.Join(",", preInstruccionId));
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