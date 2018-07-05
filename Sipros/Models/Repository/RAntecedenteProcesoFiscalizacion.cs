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
    /// Clase que implementa los métodos de la interface IAntecedenteProcesoFiscalizacion.
    /// </summary>
    public class RAntecedenteProcesoFiscalizacion : IAntecedenteProcesoFiscalizacion
    {
        #region Propiedades
        private AntecedenteProcesoFiscalizacionDal antecedenteProcesoFiscalizacionDal = new AntecedenteProcesoFiscalizacionDal();
        #endregion

        #region Métodos
        public AntecedenteProcesoFiscalizacionDto GetByProcesoFiscalizacionId(int id)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.GetByProcesoFiscalizacionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public AntecedenteProcesoFiscalizacionDto Update(AntecedenteProcesoFiscalizacionDto antecedenteProcesoFiscalizacionDto)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.Update(antecedenteProcesoFiscalizacionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<DatoProcesoFiscalizacion> BuscarProcesoFiscalizacion(string nombreUnidadFiscalizable, int[] listadoRegion, int[] listadoComuna, DateTime? fechaInicio, DateTime? fechaTermino, int[] listadoEstado, string expediente)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.BuscarProcesoFiscalizacion(nombreUnidadFiscalizable, (listadoRegion != null) ? string.Join(",", listadoRegion) : null, (listadoComuna != null) ? string.Join(",", listadoComuna) : null, fechaInicio, fechaTermino, (listadoEstado != null) ? string.Join(",", listadoEstado) : null, expediente);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<SPS_AntecedenteProcesoFiscalizacion_ResultDto> ListarProcesoFiscalizacionDisponible(string textoBuscador)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.ListarProcesoFiscalizacionDisponible(textoBuscador);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<SPS_AntecedenteProcesoFiscalizacionByUnidadFiscalizableId_ResultDto> ListarProcesoFiscalizacionByUnidadFiscalizableId(int id)
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.ListarProcesoFiscalizacionByUnidadFiscalizableId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<SPS_ProcesoFiscalizacionNoAsignado_ResultDto> ListarProcesoFiscalizacionNoAsignado()
        {
            try
            {
                return antecedenteProcesoFiscalizacionDal.ListarProcesoFiscalizacionNoAsignado();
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