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
    /// Clase que implementa los métodos de la interface IProcesoSancion.
    /// </summary>
    public class RProcesoSancion: IProcesoSancion
    {
        #region Propiedades
        private ProcesoSancionDal procesoSancionDal = new ProcesoSancionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return procesoSancionDal.Exists(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean ExistsByPreInstruccionId(int id)
        {
            try
            {
                return procesoSancionDal.ExistsByPreInstruccionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean ExistsByExpediente(string expediente)
        {
            try
            {
                return procesoSancionDal.ExistsByExpediente(expediente);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionDto GetById(int id)
        {
            try
            {
                return procesoSancionDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionDto GetByExpediente(string expediente)
        {
            try
            {
                return procesoSancionDal.GetByExpediente(expediente);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionDto Add(ProcesoSancionDto procesoSancionDto)
        {
            try
            {
                return procesoSancionDal.Add(procesoSancionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionDto Update(ProcesoSancionDto procesoSancionDto)
        {
            try
            {
                return procesoSancionDal.Update(procesoSancionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<SPS_PanelControlSancionatorio_ResultDto> FetchAllByUsuarioId(int usuarioId, byte opcion)
        {
            try
            {
                return procesoSancionDal.FetchAllByUsuarioId(usuarioId, opcion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<SPS_PanelControlDilacion_ResultDto> ProcesosSancionatoriosPorDilacion(byte opcion, int? usuarioId)
        {
            return procesoSancionDal.ProcesosSancionatoriosPorDilacion(opcion, usuarioId);
        }

        public DatoProcesoSancion Resumen(int id)
        {
            try
            {
                return procesoSancionDal.Resumen(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public DatoProcesoSancion ResumenCompleto(int id)
        {
            try
            {
                return procesoSancionDal.ResumenCompleto(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<DatoProcesoSancion> BuscarProcesoSancion(int? buscadorUnidadFiscalizableId, string nombre, int[] listadoInstrumento, int[] listadoRegion, int[] listadoComuna, int[] listadoCategoria, int[] listadoEstado, string expedienteFiscalizacion, string expediente)
        {
            try
            {
                return procesoSancionDal.BuscarProcesoSancion(buscadorUnidadFiscalizableId, nombre, (listadoInstrumento != null) ? string.Join(",", listadoInstrumento) : null, (listadoRegion != null) ? string.Join(",", listadoRegion) : null, (listadoComuna != null) ? string.Join(",", listadoComuna) : null, (listadoCategoria != null) ? string.Join(",", listadoCategoria) : null, (listadoEstado != null) ? string.Join(",", listadoEstado) : null, expedienteFiscalizacion, expediente);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Byte ObtenerPenultimoEstado(int id)
        {
            try
            {
                return procesoSancionDal.ObtenerPenultimoEstado(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw ;
            }
        }

        public DataTransferObject.General.Proceso BifurcarProcesoSancionatorio(int procesoSancionId, string expediente, string hechos, int usuarioId)
        {
            try
            {
                return procesoSancionDal.BifurcarProcesoSancionatorio(procesoSancionId, expediente, hechos, usuarioId);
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